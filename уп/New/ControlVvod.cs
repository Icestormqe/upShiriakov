using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace уп.New
{
    class ControlVvod
    {
        public static void ControlVvodRus(object sender, KeyPressEventArgs e)
        {
            Regex regexCir = new Regex(@"[^а-яА-Я\s]");
            if (e.KeyChar == '\'' ||
                e.KeyChar == '\"' ||
                e.KeyChar == '-' ||
                e.KeyChar == '.' ||
                e.KeyChar == ',' ||
                e.KeyChar == '(' ||
                e.KeyChar == ')' ||
                char.IsControl(e.KeyChar))
            {
                return;
            }

            if (regexCir.IsMatch(e.KeyChar.ToString()))
            {
                e.Handled = true;
            }

        }
        public static void ControlVvodEng(object sender, KeyPressEventArgs e)
        {
            Regex regexCir = new Regex(@"[^a-zA-Z\s]");
            if (e.KeyChar == '\'' ||
                e.KeyChar == '\"' ||
                e.KeyChar == '-' ||
                e.KeyChar == '.' ||
                e.KeyChar == ',' ||
                char.IsControl(e.KeyChar))
            {
                return;
            }

            if (regexCir.IsMatch(e.KeyChar.ToString()))
            {
                e.Handled = true;
            }

        }
        public static void ControlVvodLet(object sender, KeyPressEventArgs e)
        {
            Regex regexCir = new Regex(@"[^а-яА-Яa-zA-Z\s]");
            if (e.KeyChar == '\'' ||
                e.KeyChar == '\"' ||
                e.KeyChar == '-' ||
                e.KeyChar == '.' ||
                e.KeyChar == ',' ||
                char.IsControl(e.KeyChar))
            {
                return;
            }

            if (regexCir.IsMatch(e.KeyChar.ToString()))
            {
                e.Handled = true;
            }

        }
        public static void ControlVvodNum(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back &&
                e.KeyChar != (char)Keys.Delete &&
                e.KeyChar != (char)Keys.Space &&
                e.KeyChar != '.' &&
                e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        static public string Esc(string s)
        {
            return s.Replace("\\", "\\\\").Replace("'", "''");
        }
    }
}
