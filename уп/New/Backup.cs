using FormsTZ;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace уп.New
{
    public static class Backup
    {
        private static string RunTool(string exePath, string password, string arguments, string inputFile)
        {
            ProcessStartInfo info = new ProcessStartInfo(exePath, arguments);

            info.UseShellExecute = false;
            info.CreateNoWindow = true;
            info.RedirectStandardOutput = true;
            info.RedirectStandardError = true;
            info.RedirectStandardInput = inputFile != null;

            info.EnvironmentVariables["MYSQL_PWD"] = password;

            using (Process process = Process.Start(info))
            {
                var output = process.StandardOutput.ReadToEndAsync();
                var error = process.StandardError.ReadToEndAsync();

                if (inputFile != null)
                {
                    using (FileStream file = File.OpenRead(inputFile))
                        file.CopyTo(process.StandardInput.BaseStream);

                    process.StandardInput.Close();
                }

                process.WaitForExit();

                if (process.ExitCode != 0)
                    throw new Exception(error.Result);

                return output.Result;
            }
        }
        public static void FullBackup(string savePath)
        {
            string mysqldump = Path.Combine(AppContext.BaseDirectory, "UtilsForBackup", "mysqldump.exe");

            string host = UserConfigs.Get("host");
            string database = UserConfigs.Get("database");
            string user = UserConfigs.Get("uid");
            string password = UserConfigs.Get("pwd");

            string arguments = $"-h \"{host}\" -P 3306 -u \"{user}\" " +
                $"--routines --events --triggers --result-file=\"{savePath}\" --databases \"{database}\"";

            try
            {
                RunTool(mysqldump, password, arguments, null);
                MessageBox.Show("Резервная копия успешно создана!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        public static void RestoreBackup(string backupFilePath)
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "UtilsForBackup");

            string mysql = Path.Combine(dir, "mysql.exe");
            string mysqldump = Path.Combine(dir, "mysqldump.exe");

            string host = UserConfigs.Get("host");
            string oldDatabase = UserConfigs.Get("database");
            string user = UserConfigs.Get("uid");
            string password = UserConfigs.Get("pwd");

            string newDatabase = GetDatabaseName(backupFilePath);

            string common = $"-h \"{host}\" -P 3306 -u \"{user}\"";

            string oldBackup = null;
            string preparedBackup = null;
            string preparedOldBackup = null;

            bool oldDatabaseDropped = false;
            bool newDatabaseCreated = false;

            try
            {
                string exists = RunTool(mysql, password,
                    $"{common} -N -B -e \"SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME='{oldDatabase}'\"", null);

                if (exists.Trim() != "1")
                    throw new Exception("Текущая база данных не найдена!");

                if (!oldDatabase.Equals(newDatabase, StringComparison.OrdinalIgnoreCase))
                {
                    string newExists = RunTool(mysql, password,
                        $"{common} -N -B -e \"SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME='{newDatabase}'\"", null);

                    if (newExists.Trim() == "1")
                        throw new Exception($"База данных {newDatabase} уже существует!");
                }

                string backupDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "VinylStore", "Backups");

                Directory.CreateDirectory(backupDir);

                oldBackup = Path.Combine(backupDir,
                    $"{oldDatabase}_{DateTime.Now:yyyyMMdd_HHmmss}.sql");

                RunTool(mysqldump, password,
                    $"{common} --routines --events --triggers --single-transaction --result-file=\"{oldBackup}\" {oldDatabase}", null);

                preparedBackup = PrepareBackup(backupFilePath);
                RunTool(mysql, password,
                    $"{common} -e \"DROP DATABASE IF EXISTS `{oldDatabase}`;\"", null);

                oldDatabaseDropped = true;


                RunTool(mysql, password,
                    $"{common} -e \"CREATE DATABASE `{newDatabase}` CHARACTER SET utf8mb4;\"", null);

                newDatabaseCreated = true;


                RunTool(mysql, password,
                    $"{common} --default-character-set=utf8mb4 --init-command=\"SET FOREIGN_KEY_CHECKS=0\" --database=\"{newDatabase}\"",
                    preparedBackup);


                string tables = RunTool(mysql, password,
                    $"{common} -N -B -e \"SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA='{newDatabase}'\"", null);

                if (!int.TryParse(tables.Trim(), out int tableCount) || tableCount == 0)
                    throw new Exception("В новой базе данных отсутствуют таблицы!");


                UpdateDatabaseConfig(newDatabase);

                MessageBox.Show(
                    $"Резервная копия успешно восстановлена!\n\n" +
                    $"Старая база: {oldDatabase}\n" +
                    $"Новая база: {newDatabase}\n" +
                    $"Количество таблиц: {tableCount}",
                    "Восстановление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                if (oldDatabaseDropped && oldBackup != null)
                {
                    try
                    {
                        if (newDatabaseCreated)
                        {
                            RunTool(mysql, password,
                                $"{common} -e \"DROP DATABASE IF EXISTS `{newDatabase}`;\"", null);
                        }

                        RunTool(mysql, password,
                            $"{common} -e \"CREATE DATABASE `{oldDatabase}` CHARACTER SET utf8mb4;\"", null);

                        preparedOldBackup = PrepareBackup(oldBackup);

                        RunTool(mysql, password,
                            $"{common} --default-character-set=utf8mb4 --database=\"{oldDatabase}\"",
                            preparedOldBackup);

                        MessageBox.Show(
                            "Ошибка восстановления: " + ex.Message +
                            "\n\nСтарая база успешно возвращена.",
                            "Восстановление",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    catch (Exception restoreEx)
                    {
                        MessageBox.Show(
                            "Ошибка восстановления: " + ex.Message +
                            "\n\nНе удалось вернуть старую базу: " + restoreEx.Message +
                            "\n\nРезервная копия сохранена:\n" + oldBackup,
                            "Критическая ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Ошибка: " + ex.Message,
                        "Восстановление", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (preparedBackup != null && File.Exists(preparedBackup))
                    File.Delete(preparedBackup);

                if (preparedOldBackup != null && File.Exists(preparedOldBackup))
                    File.Delete(preparedOldBackup);
            }
        }
        private static string PrepareBackup(string backupFilePath)
        {
            string content = File.ReadAllText(backupFilePath);

            content = Regex.Replace(content,
                @"(?ims)^\s*CREATE\s+DATABASE\b.*?;\s*", "");

            content = Regex.Replace(content,
                @"(?im)^\s*USE\s+(?:`[^`]+`|[^\s;]+)\s*;\s*", "");

            string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".sql");

            File.WriteAllText(tempFile, content, new UTF8Encoding(false));

            return tempFile;
        }

        private static string GetDatabaseName(string backupFilePath)
        {
            string content = File.ReadAllText(backupFilePath);

            Match match = Regex.Match(content,
                @"(?im)^\s*CREATE\s+DATABASE\b.*?`([^`]+)`");

            if (!match.Success)
                throw new Exception("Не удалось определить имя базы данных из SQL-файла.");

            string database = match.Groups[1].Value;

            if (!Regex.IsMatch(database, @"^[a-zA-Z0-9_]+$"))
                throw new Exception("Недопустимое имя базы данных: " + database);

            return database;
        }
        private static void UpdateDatabaseConfig(string newDatabase)
        {
            UserConfigs.Set(
                UserConfigs.Get("host"),
                newDatabase,
                UserConfigs.Get("uid"),
                UserConfigs.Get("pwd"));
        }
        public static bool OfferRestoreMissingDatabase()
        {
            string database = UserConfigs.Get("database");

            MessageBox.Show(
                "Указанной базы данных " + database + " не существует",
                "ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Error);


            string host = UserConfigs.Get("host");
            database = UserConfigs.Get("database");

            string user = UserConfigs.Get("uid");
            string password = UserConfigs.Get("pwd");

            if (MessageBox.Show("Восстановить БД из файла?",
                "ОШИБКА", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return false;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "SQL файлы|*.sql|Все файлы|*.*";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return false;

                if (!File.Exists(dialog.FileName))
                {
                    MessageBox.Show("Файл резервной копии не найден.");
                    return false;
                }

                if (string.IsNullOrEmpty(database) ||
                    !Regex.IsMatch(database, @"^[A-Za-z0-9_$]+$"))
                {
                    MessageBox.Show("Недопустимое имя базы данных.");
                    return false;
                }

                string mysql = Path.Combine(AppContext.BaseDirectory, "UtilsForBackup", "mysql.exe");
                string common = $"-h \"{host}\" -P 3306 -u \"{user}\"";

                string tempFile = null;
                bool databaseCreated = false;

                try
                {
                    tempFile = PrepareBackup(dialog.FileName);

                    RunTool(mysql, password,
                        $"{common} -e \"CREATE DATABASE `{database}` CHARACTER SET utf8mb4;\"", null);

                    databaseCreated = true;

                    RunTool(mysql, password,
                        $"{common} --default-character-set=utf8mb4 --database=\"{database}\"",
                        tempFile);

                    string answer = RunTool(mysql, password,
                        $"{common} -N -B -e \"SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA='{database}'\"", null);

                    if (!int.TryParse(answer.Trim(), out int tableCount) || tableCount == 0)
                        throw new Exception("В восстановленной базе данных нет таблиц!");

                    UserConfigs.Set(host, database, user, password);

                    MessageBox.Show(
                        $"База данных успешно восстановлена!\nКоличество таблиц: {tableCount}",
                        "Восстановление",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return true;
                }
                catch (Exception ex)
                {
                    if (databaseCreated)
                    {
                        try
                        {
                            RunTool(mysql, password,
                                $"{common} -e \"DROP DATABASE IF EXISTS `{database}`;\"", null);
                        }
                        catch { }
                    }

                    MessageBox.Show(
                        "Ошибка при восстановлении данных:\n\n" + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return false;
                }
                finally
                {
                    if (tempFile != null && File.Exists(tempFile))
                        File.Delete(tempFile);
                }
            }
        }
    }
}
