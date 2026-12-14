using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace уп.New
{
    internal class InactivityManager
    {

        private static Timer _timer;
        private static InactivityManager _instance;
        private static bool _isEnabled = false;

        public static void Start()
        {
            if (_instance == null)
            {
                _instance = new InactivityManager();
                Application.AddMessageFilter(_instance);
            }

            if (_timer == null)
            {
                _timer = new Timer();
                _timer.Tick += Timer_Tick;
            }

            _timer.Interval = GetTimeoutSeconds() * 1000;
            _isEnabled = true;
            _timer.Stop();
            _timer.Start();
        }

        public static void Stop()
        {
            _isEnabled = false;
            _timer?.Stop();
        }

        public static int GetTimeoutSeconds()
        {
            string val = ConfigurationManager.AppSettings["InactivityTimeoutSeconds"];
            if (int.TryParse(val, out int seconds) && seconds > 0)
            {
                return seconds;
            }
            return 30;
        }

        public static void SetTimeoutSeconds(int seconds)
        {
            if (seconds <= 0) return;

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (config.AppSettings.Settings["InactivityTimeoutSeconds"] != null)
            {
                config.AppSettings.Settings["InactivityTimeoutSeconds"].Value = seconds.ToString();
            }
            else
            {
                config.AppSettings.Settings.Add("InactivityTimeoutSeconds", seconds.ToString());
            }

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");

            if (_timer != null && _isEnabled)
            {
                _timer.Interval = seconds * 1000;
                _timer.Stop();
                _timer.Start();
            }
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (!_isEnabled) return false;

            if (m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0100 || m.Msg == 0x020A)
            {
                _timer.Stop();
                _timer.Start();
            }

            return false;
        }

        private static void Timer_Tick(object sender, EventArgs e)
        {
            Stop();

            Form loginForm = null;
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form form = Application.OpenForms[i];
                if (form is Form1) 
                {
                    loginForm = form;
                }
                else
                {
                    form.Close();
                }
            }

            MessageBox.Show("Сеанс заблокирован из-за длительного бездействия.", "Блокировка системы", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            if (loginForm != null)
            {
                loginForm.Show();
            }
            else
            {
                new Form1().Show();
            }
        }
    }
}
