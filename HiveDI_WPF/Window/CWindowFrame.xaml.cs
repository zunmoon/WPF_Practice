using System;
using System.Windows;
using System.Windows.Threading;


namespace HiveDI_WPF
{
    /// <summary>
    /// CWindowFrame.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class CWindowFrame : Window
    {
        CWindowMain m_objWindowMain;
        CWindowSetting m_objWindowSetting;

        public delegate void DelegateWaitMessage(bool bShow, string message);

        DispatcherTimer timer;

        public CWindowFrame()
        {
            InitializeComponent();
            Initialize();
        }

        public bool Initialize()
        {
            bool bReturn = false;
            var pDocument = CDocument.getDocument;

            do
            {
                if (false == pDocument.Initialize())
                    break;

                lblDay.Text = DateTime.Now.ToString("yyyy-MM-dd");

                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += timer_tick;
                timer.Start();

                LoadingScreen.UpdateStatusTextWithStatus("MainWindow Initialize Start", TypeOfMessage.Warning);
                m_objWindowMain = new CWindowMain();
                m_objWindowMain.SetVisible(true);
                PanelMain.Content = m_objWindowMain;
                LoadingScreen.SetValue(100);
                LoadingScreen.UpdateStatusTextWithStatus("MainWindow Initialize Success", TypeOfMessage.Success);

                LoadingScreen.UpdateStatusTextWithStatus("SettingWindow Initialize Start", TypeOfMessage.Warning);
                m_objWindowSetting = new CWindowSetting();
                m_objWindowSetting.SetVisible(false);
                LoadingScreen.SetValue(100);
                LoadingScreen.UpdateStatusTextWithStatus("SettingWindow Initialize Start", TypeOfMessage.Success);

                pDocument.SetFocusType(CDefine.enumFocusType.FOCUS_A);
                bReturn = true;
            } while (false);

            LoadingScreen.CloseSplashScreen();
            //this.Topmost = true;

            return bReturn;
        }

        private void WaitMessage(bool bShow, string strMessage = "")
        {
            var objMMData = ENC.MemoryMap.Manager.CMMFManagerVisionData.Instance;
            objMMData[0].bWaitShow = bShow;
            objMMData[0].strWaitMessage = strMessage;

            var pDocument = CDocument.getDocument;

        }

        public void ShowWaitMessage(bool bShow, string strMessage = "")
        {
            this.Dispatcher.Invoke(new DelegateWaitMessage(WaitMessage), new object[] { bShow, strMessage });
        }

        private void btnMain_Click(object sender, RoutedEventArgs e)
        {
            if (PanelMain.Content != m_objWindowMain)
                PanelMain.Content = m_objWindowMain;

            m_objWindowSetting.SetVisible(false);
            m_objWindowMain.SetVisible(true);
        }

        private void btnSetting_Click(object sender, RoutedEventArgs e)
        {
            if (PanelMain.Content != m_objWindowSetting)
                PanelMain.Content = m_objWindowSetting;

            m_objWindowMain.SetVisible(false);
            m_objWindowSetting.SetVisible(true);
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;

            if (CDefine.enumCamMode.LIVE_MODE_ON == pDocument.GetCameMode())
            {
                var objPopUp = new CWindowPopUp();
                objPopUp.SetPopUp(CDefine.enumDialog.WARNING, "Live Mode 실행중입니다.");
                objPopUp.ShowDialog();

                return;
            }

            pDocument.m_objProcessMain.Deinitialize();
            this.Close();
        }

        private void timer_tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
