using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HiveDI_WPF
{
    /// <summary>
    /// CWindowPopUp.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class CWindowPopUp : Window
    {
        public CWindowPopUp()
        {
            InitializeComponent();
            this.Topmost = true;
        }

        public void SetPopUp(CDefine.enumDialog title, string main, int option = 0)
        {
            if (CDefine.enumDialog.QUESTION == title)
            {
                lblTitle.Text = "QUESTION";
                lblTitle.Foreground = System.Windows.Media.Brushes.White;
            }
            else if (CDefine.enumDialog.WARNING == title)
            {
                lblTitle.Text = "WARNING";
                lblTitle.Foreground = System.Windows.Media.Brushes.DarkRed;
            }
            else if (CDefine.enumDialog.ERROR == title)
            {
                lblTitle.Text = "ERROR";
                lblTitle.Foreground = System.Windows.Media.Brushes.DarkRed;
            }

            lblText.Text = main;

            if (0 == option)
            {
                button_Ok.Visibility = System.Windows.Visibility.Hidden;
                button_Cancel.Content = "OK";
            }
            else
            {
                button_Ok.Visibility = System.Windows.Visibility.Visible;
                button_Cancel.Content = "CANCEL";
            }
        }

        private void button_Ok_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            if ("CANCEL" == this.Content.ToString())
                this.DialogResult = false;
            else
                this.DialogResult = true;

            this.Close();
        }
    }
}
