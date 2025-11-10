using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace HiveDI_WPF
{
    public partial class CWindowLoading : Window
    {
        delegate void StringParameterDelegate(string text);
        delegate void StringParameterWithStatusDelegate(string Text, TypeOfMessage tom);
        delegate void SplashShowCloseDelegate();

        bool CloseSplashScreenFlag = false;
        public CWindowLoading(string strTitle)
        {
            InitializeComponent();
            Initialize(strTitle);
        }

        public bool Initialize(string strTitle)
        {
            bool bReturn = false;

            do
            {
                ProgressPanel.Width = 0;

                lblTitle.Text = strTitle;

                lblStatus.Text = "Wait";
                lblStatus.Foreground = System.Windows.Media.Brushes.Green;

                bReturn = true;
            } while (false);

            return bReturn;
        }

        public void ShowSplashScreen()
        {
            Dispatcher.Invoke(() =>
            {
                this.ShowDialog();
            });
        }

        public void CloseSplashScreen()
        {
            Dispatcher.Invoke(() =>
            {
                CloseSplashScreenFlag = true;
                this.Close();
            });            
        }

        public void UpdateStatusText(string Text)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(() => UpdateStatusText(Text)));
                return;
            }

            lblStatus.Foreground = System.Windows.Media.Brushes.Green;
            lblStatus.Text = Text;
        }


        public void UpdateStatusTextWithStatus(string Text, TypeOfMessage tom)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(() => UpdateStatusTextWithStatus(Text, tom)));
                return;
            }

            switch (tom)
            {
                case TypeOfMessage.Error:
                    lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                    break;
                case TypeOfMessage.Warning:
                    lblStatus.Foreground = System.Windows.Media.Brushes.Yellow;
                    break;
                case TypeOfMessage.Success:
                    lblStatus.Foreground = System.Windows.Media.Brushes.Green;
                    break;
            }

            lblStatus.Text = Text;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (CloseSplashScreenFlag == false)
            {
                e.Cancel = true;
            }
        }

        public void Set_Value(int nValue)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(() => Set_Value(nValue)));
                return;
            }


            ProgressPanel.Width += nValue;

            if (ProgressPanel.Width > 512)
            {
                label3.Visibility = Visibility.Collapsed;
                LoadingScreen.CloseSplashScreen();
            }

            int ProgressRate = (int)(((double)ProgressPanel.Width / 512) * 100);
            label3.Text = $"{ProgressRate}%";
            Console.WriteLine(ProgressRate);
        }
    }
}
