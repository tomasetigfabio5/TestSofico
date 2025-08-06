using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SoficoGestionDesEngagements
{
    /// <summary>
    /// Classe pour géré les saisies dans les écrans
    /// </summary>
    public static class D4L_XamlTools
    {

        public static void DecimalTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // CHANGE DECIMAL SEPARATOR IF NECESSARY
            char decimalSeparator = Convert.ToChar(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

            if (e.Text[0] == '.' || e.Text[0] == ',')
            {
                e.Handled = true;

                var textBox = (TextBox)sender;
                if (textBox.Text.IndexOf(decimalSeparator) < 0)
                {
                    int caretIndex = textBox.CaretIndex;

                    textBox.Text = textBox.Text.Insert(caretIndex, decimalSeparator.ToString());
                    textBox.CaretIndex = caretIndex + 1;
                }
            }
        }


        public static void DecimalTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // CHECK DECIMAL SEPARATOR
            if (e.Key == Key.OemComma || e.Key == Key.OemPeriod || e.Key == Key.Decimal)
            {
                e.Handled = false;
            }
            else
            {
                // CHECK NUMBER KEY'S AND SPECIAL KEY'S
                if ((e.Key >= Key.D0 && e.Key <= Key.D9) || (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9))
                {
                    e.Handled = false;
                }
                else
                {
                    if (e.Key == Key.Escape || e.Key == Key.Tab || e.Key == Key.CapsLock || e.Key == Key.LeftShift || e.Key == Key.LeftCtrl ||
                        e.Key == Key.LWin || e.Key == Key.LeftAlt || e.Key == Key.RightAlt || e.Key == Key.RightCtrl || e.Key == Key.RightShift ||
                        e.Key == Key.Left || e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Right || e.Key == Key.Return || e.Key == Key.Delete ||
                        e.Key == Key.System || e.Key == Key.Back)
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
            }
        }


        public static void DatePicker_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string dateInputBuffer = "";
            var dp = sender as DatePicker;

            if (e.Text[0] >= '0' && e.Text[0] <= '9')
            {
                dateInputBuffer = ((System.Windows.Controls.DatePicker)sender).Text + e.Text;

                // IF 8 DIGIT CONVERT TO DATE
                if (dateInputBuffer.Length == 8)
                {
                    if (DateTime.TryParseExact(dateInputBuffer, "ddMMyyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime parsedDate))
                    {
                        dp.SelectedDate = parsedDate;
                        dp.Text = parsedDate.ToString("d");
                    }
                    else
                    {
                        MessageBox.Show("Invalid date format invalide. DDMMYYYY.");
                        dp.SelectedDate = null;
                    }

                    // REINITIALISE BUFFER
                    dateInputBuffer = "";
                    e.Handled = true;
                }
                else if (dateInputBuffer.Length > 8)
                {
                    dateInputBuffer = "";
                }
            }
            else
            {
                e.Handled = true;
            }

        }


    }
}
