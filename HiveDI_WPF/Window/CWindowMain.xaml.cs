using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace HiveDI_WPF
{
    public partial class CWindowMain : UserControl
    {
        private static CWindowMain _instance;
        public static CWindowMain GetInstance() => _instance;

        public delegate void DelegateUpdateDisplayImage(int iCameraIndex, WriteableBitmap bmp);
        public DelegateUpdateDisplayImage m_delegateUpdateDisplayImage;

        private bool wasDevicePopupShown = false;

        private bool bImageL = false;
        private bool bImageT = false;
        private bool bImageR = false;

        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private DispatcherTimer _timerFocus;

        // 색상(WinForms Color → WPF Brush 대체)
        private static readonly Brush COLOR_ACTIVATE = Brushes.Lime;
        private static readonly Brush COLOR_UNACTIVATE = Brushes.DimGray;
        private static readonly Brush COLOR_ALERT = Brushes.Maroon;
        private static readonly Brush COLOR_WHITE = Brushes.White;


        public CWindowMain()
        {
            InitializeComponent();
            _instance = this;

            // 핸들러 위임자
            m_delegateUpdateDisplayImage = UpdateDisplayImage;

            // 공용 타이머
            _timer.Interval = TimeSpan.FromMilliseconds(200);
            _timer.Tick += timer_Tick;
            _timer.Start();

            // 바코드 포커스 타이머
            _timerFocus = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timerFocus.Tick += TimerFocus_Tick;

            Initialize();
        }

        // ===== Initialize() 유지 (WPF 버전) =====
        private bool Initialize()
        {
            bool bReturn = false;

            do
            {
                // 초기 버튼/상태 컬러
                SetControlColor(BtnTrigger, COLOR_WHITE, COLOR_UNACTIVATE);
                SetControlColor(BtnLive, COLOR_WHITE, COLOR_UNACTIVATE);

                SetControlColor(BtnStart, COLOR_WHITE, COLOR_UNACTIVATE);
                SetControlColor(BtnStop, COLOR_WHITE, COLOR_UNACTIVATE);

                SetControlColor(BtnShot, COLOR_WHITE, COLOR_UNACTIVATE);

                SetControlColor(BtnFocusA, COLOR_WHITE, COLOR_ACTIVATE);
                SetControlColor(BtnFocusB, COLOR_WHITE, COLOR_UNACTIVATE);
                SetControlColor(BtnFocusC, COLOR_WHITE, COLOR_UNACTIVATE);

                labelDataL = new Label();
                labelDataT = new Label();
                labelDataR = new Label();

                // 기본 모드 = Trigger
                BtnMode_Click(BtnTrigger, null);

                bReturn = true;
            } while (false);

            return bReturn;
        }

        // 상단 컨트롤 초기화 이후 Loaded에서 한 번 더 Fit
        private void CWindowMain_Loaded(object sender, RoutedEventArgs e)
        {
            ZoomToFit(imageBox1);
            ZoomToFit(imageBox2);
            ZoomToFit(imageBox3);
        }

        // ====== 보조: 버튼 색 설정 ======
        private void SetControlColor(Button btn, Brush fore, Brush back)
        {
            btn.Foreground = fore;
            btn.Background = back;
        }

        // ====== 모드 스위치 ======
        private void BtnMode_Click(object sender, RoutedEventArgs e)
        {
            var ctr = (Button)sender;

            switch (ctr.Name)
            {
                case "BtnTrigger":
                    BtnTrigger.Background = COLOR_ACTIVATE;
                    BtnLive.Background = COLOR_UNACTIVATE;
                    BtnShot.IsEnabled = true;

                    BtnStart.IsEnabled = false;
                    BtnStop.IsEnabled = false;

                    BtnStart.Background = COLOR_UNACTIVATE;
                    BtnStop.Background = COLOR_UNACTIVATE;

                    // pDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_ON);
                    CDocument.getDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_ON);
                    break;

                case "BtnLive":
                    BtnTrigger.Background = COLOR_UNACTIVATE;
                    BtnLive.Background = COLOR_ACTIVATE;
                    BtnShot.IsEnabled = false;
                    BtnShot.Background = COLOR_UNACTIVATE;

                    BtnStart.IsEnabled = true;
                    BtnStop.IsEnabled = true;

                    BtnStart.Background = COLOR_UNACTIVATE;
                    BtnStop.Background = COLOR_ACTIVATE;

                    CDocument.getDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_OFF);
                    break;
            }
        }

        // ====== 가시성 제어 (WinForms Visible → WPF Visibility) ======
        public bool SetVisible(bool bVisible)
        {
            if (bVisible)
            {
                _timer.Start();
                _timerFocus.Start();
                this.Visibility = Visibility.Visible;
            }
            else
            {
                _timer.Stop();
                _timerFocus.Stop();
                this.Visibility = Visibility.Collapsed;
            }
            return true;
        }

        // ====== 주기 점검 타이머 (장치 상태, Shot 버튼 상태 등) ======
        private void timer_Tick(object sender, EventArgs e)
        {
            var pDocument = CDocument.getDocument;

            // 상태 수집
            var disconnected = new System.Collections.Generic.HashSet<string>();

            //bool camOk =
            //    pDocument.m_objProcessMain._cameraManager.GetCamera(0)?.IsConnect() == true &&
            //    pDocument.m_objProcessMain._cameraManager.GetCamera(1)?.IsConnect() == true &&
            //    pDocument.m_objProcessMain._cameraManager.GetCamera(2)?.IsConnect() == true;
            //if (!camOk) disconnected.Add("카메라");

            if (pDocument.m_objProcessMain._cameraManager.m_objCameras[0] == null ||
                pDocument.m_objProcessMain._cameraManager.m_objCameras[1] == null ||
                pDocument.m_objProcessMain._cameraManager.m_objCameras[2] == null)
                    disconnected.Add("카메라");

            //bool lensOk =
            //    pDocument.m_objProcessMain._lensManager.m_objLens[0]?.IsConnect() == true &&
            //    pDocument.m_objProcessMain._lensManager.m_objLens[1]?.IsConnect() == true &&
            //    pDocument.m_objProcessMain._lensManager.m_objLens[2]?.IsConnect() == true;
            //if (!lensOk) disconnected.Add("렌즈");

            if (pDocument.m_objProcessMain._lensManager.m_objLens[0] == null ||
                pDocument.m_objProcessMain._lensManager.m_objLens[1] == null ||
                pDocument.m_objProcessMain._lensManager.m_objLens[2] == null)
                   disconnected.Add("렌즈");


            //bool serialOk = pDocument.m_objProcessMain._serialPort?.IsConnect() == true;
            //if (!serialOk) disconnected.Add("Serial Port");
            if (pDocument.m_objProcessMain._serialPort.m_objSerialPort == null)
                disconnected.Add("Serial Port");

            bool anyDisconnected = disconnected.Count > 0;
            if (anyDisconnected && !wasDevicePopupShown)
            {
                wasDevicePopupShown = true;

                string message = string.Join(", ", disconnected);
                var objPopUp = new CWindowPopUp(); // WPF Window 가정
                objPopUp.SetPopUp(CDefine.enumDialog.WARNING, $"{message} 연결이 끊어졌습니다. 확인 후 재시도해주세요.");
                objPopUp.Owner = Window.GetWindow(this);
                objPopUp.ShowDialog();
            }
            else if (!anyDisconnected)
            {
                wasDevicePopupShown = false;
            }

            // 인디케이터 색상
            BtnCam1.Background = (pDocument.m_objProcessMain._cameraManager.m_objCameras[0] != null &&
                                  pDocument.m_objProcessMain._cameraManager.GetCamera(0).IsConnect())
                                  ? COLOR_ACTIVATE : COLOR_ALERT;

            BtnCam2.Background = (pDocument.m_objProcessMain._cameraManager.m_objCameras[1] != null &&
                                  pDocument.m_objProcessMain._cameraManager.GetCamera(1).IsConnect())
                                  ? COLOR_ACTIVATE : COLOR_ALERT;

            BtnCam3.Background = (pDocument.m_objProcessMain._cameraManager.m_objCameras[2] != null &&
                                  pDocument.m_objProcessMain._cameraManager.GetCamera(2).IsConnect())
                                  ? COLOR_ACTIVATE : COLOR_ALERT;

            BtnSerialPort.Background = (pDocument.m_objProcessMain._serialPort?.IsConnect() == true)
                                       ? COLOR_ACTIVATE : COLOR_ALERT;

            BtnLensA.Background = (pDocument.m_objProcessMain._lensManager.m_objLens[0] != null &&
                                   pDocument.m_objProcessMain._lensManager.m_objLens[0].IsConnect())
                                  ? COLOR_ACTIVATE : COLOR_ALERT;

            BtnLensB.Background = (pDocument.m_objProcessMain._lensManager.m_objLens[1] != null &&
                                   pDocument.m_objProcessMain._lensManager.m_objLens[1].IsConnect())
                                  ? COLOR_ACTIVATE : COLOR_ALERT;

            BtnLensC.Background = (pDocument.m_objProcessMain._lensManager.m_objLens[2] != null &&
                                   pDocument.m_objProcessMain._lensManager.m_objLens[2].IsConnect())
                                  ? COLOR_ACTIVATE : COLOR_ALERT;

            // Shot 버튼 색상
            if (CDefine.enumCamMode.TRIGGER_MODE_ON == pDocument.GetCameMode() && BtnShot.IsEnabled)
                BtnShot.Background = COLOR_ACTIVATE;
            else
                BtnShot.Background = COLOR_UNACTIVATE;
        }

        // ====== 바코드 포커스 유지 ======
        private void TimerFocus_Tick(object sender, EventArgs e)
        {
            if (tbBarcode.Text?.Length == 13)
                tbBarcode.SelectAll();
            tbBarcode.Focus();
        }

        private void BtnStartStop_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            var ctr = (Button)sender;

            switch (ctr.Name)
            {
                case "BtnStart":
                    if (BtnLive.Background == COLOR_ACTIVATE)
                        pDocument.SetCamMode(CDefine.enumCamMode.LIVE_MODE_ON);
                    else
                        pDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_READY);

                    BtnStart.Background = COLOR_ACTIVATE;
                    BtnStop.Background = COLOR_UNACTIVATE;
                    BtnShot.IsEnabled = true;
                    BtnShot.Background = COLOR_ACTIVATE;
                    break;

                case "BtnStop":
                    if (BtnLive.Background == COLOR_ACTIVATE)
                        pDocument.SetCamMode(CDefine.enumCamMode.LIVE_MODE_OFF);

                    BtnStart.Background = COLOR_UNACTIVATE;
                    BtnStop.Background = COLOR_ACTIVATE;
                    BtnShot.IsEnabled = false;
                    BtnShot.Background = COLOR_UNACTIVATE;
                    break;
            }
        }

        // ====== 영상 업데이트 (WPF Dispatcher) ======
        public void UpdateDisplayImage(int iCameraIndex, WriteableBitmap bmp)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(m_delegateUpdateDisplayImage, iCameraIndex, bmp);
                return;
            }

            switch (iCameraIndex)
            {
                case 0:
                    imageBox1.Source = bmp;
                    if (!bImageL) { ZoomToFit(imageBox1); bImageL = true; }
                    break;
                case 1:
                    imageBox2.Source = bmp;
                    if (!bImageT) { ZoomToFit(imageBox2); bImageT = true; }
                    break;
                case 2:
                    imageBox3.Source = bmp;
                    if (!bImageR) { ZoomToFit(imageBox3); bImageR = true; }
                    break;
            }
        }

        // ====== 샷 ======
        private void BtnShot_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;

            if (string.IsNullOrWhiteSpace(tbBarcode.Text))
            {
                var objPopUp = new CWindowPopUp();
                objPopUp.SetPopUp(CDefine.enumDialog.WARNING, "바코드를 찍어주세요.");
                objPopUp.Owner = Window.GetWindow(this);
                objPopUp.ShowDialog();
                return;
            }

            string strBarcode = tbBarcode.Text;

            pDocument.m_objProcessMain._cameraManager.SetAllGain();
            pDocument.m_objProcessMain._cameraManager.SetAllExposureTime();
            pDocument.m_objProcessMain._cameraManager.SetAllFrameRate();

            pDocument.m_objProcessMain._cameraManager.StartAllGrab();
            Thread.Sleep(500);
            pDocument.m_objProcessMain._cameraManager.SWTrigger();
            Thread.Sleep(500);

            pDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_OFF);
            pDocument.m_objProcessMain._cameraManager.StopAllGrab();

            pDocument.m_objProcessMain._cameraManager.SnapShotAllCam(strBarcode);
            tbBarcode.Focus();
        }

        // ====== 포커스 타입 ======
        private void BtnFocusA_Click(object sender, RoutedEventArgs e)
        {
            CDocument.getDocument.SetFocusType(CDefine.enumFocusType.FOCUS_A);
            BtnFocusA.Background = COLOR_ACTIVATE;
            BtnFocusB.Background = COLOR_UNACTIVATE;
            BtnFocusC.Background = COLOR_UNACTIVATE;
        }
        private void BtnFocusB_Click(object sender, RoutedEventArgs e)
        {
            CDocument.getDocument.SetFocusType(CDefine.enumFocusType.FOCUS_B);
            BtnFocusA.Background = COLOR_UNACTIVATE;
            BtnFocusB.Background = COLOR_ACTIVATE;
            BtnFocusC.Background = COLOR_UNACTIVATE;
        }
        private void BtnFocusC_Click(object sender, RoutedEventArgs e)
        {
            CDocument.getDocument.SetFocusType(CDefine.enumFocusType.FOCUS_C);
            BtnFocusA.Background = COLOR_UNACTIVATE;
            BtnFocusB.Background = COLOR_UNACTIVATE;
            BtnFocusC.Background = COLOR_ACTIVATE;
        }

        // ====== 줌/핏 ======
        private void BtnZoomFit_Click(object sender, RoutedEventArgs e)
        {
            var ctr = (Button)sender;

            switch (ctr.Name)
            {
                case "BtnZoomFitPanelA": ZoomToFit(imageBox1); break;
                case "BtnZoomFitPanelB": ZoomToFit(imageBox2); break;
                case "BtnZoomFitPanelC": ZoomToFit(imageBox3); break;
            }
        }
        private void BtnZoomIn_Click(object sender, RoutedEventArgs e)
        {
            var ctr = (Button)sender;

            switch (ctr.Name)
            {
                case "BtnZoomInPanelA": Zoom(imageBox1, +0.1); break;
                case "BtnZoomInPanelB": Zoom(imageBox2, +0.1); break;
                case "BtnZoomInPanelC": Zoom(imageBox3, +0.1); break;
            }
        }
        private void BtnZoomOut_Click(object sender, RoutedEventArgs e)
        {
            var ctr = (Button)sender;

            switch (ctr.Name)
            {
                case "BtnZoomOutPanelA": Zoom(imageBox1, -0.1); break;
                case "BtnZoomOutPanelB": Zoom(imageBox2, -0.1); break;
                case "BtnZoomOutPanelC": Zoom(imageBox3, -0.1); break;
            }
        }

        private void imageBox_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (sender == imageBox1) ZoomToFit(imageBox1);
                else if (sender == imageBox2) ZoomToFit(imageBox2);
                else if (sender == imageBox3) ZoomToFit(imageBox3);
            }
        }

        private static void ZoomToFit(Image img)
        {
            if (img.RenderTransform is ScaleTransform st)
            {
                st.ScaleX = 1.0;
                st.ScaleY = 1.0;
            }
            // Stretch=Uniform 이므로 컨테이너에 맞게 자동 Fit
        }

        private static void Zoom(Image img, double delta)
        {
            if (!(img.RenderTransform is ScaleTransform st))
            {
                st = new ScaleTransform(1, 1);
                img.RenderTransform = st;
            }
            double nx = Math.Max(0.1, st.ScaleX + delta);
            double ny = Math.Max(0.1, st.ScaleY + delta);
            st.ScaleX = nx;
            st.ScaleY = ny;
        }

        // ====== 바코드 변경/클릭 ======
        private void tbBarcode_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbBarcode.Text?.Length == 13)
                tbBarcode.SelectAll();

            labelDataL.Content = "";
            labelDataT.Content = "";
            labelDataR.Content = "";
        }

        private void tbBarcode_Click(object sender, MouseButtonEventArgs e)
        {
            if ((tbBarcode.Text?.Length ?? 0) <= 13)
                tbBarcode.SelectAll();
        }

        // ====== 경로 열기 ======
        private void btnPath_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            string saveImagePath = pDocument.m_objConfig.GetSystemParameter().strImagePath;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = saveImagePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                var objPopUp = new CWindowPopUp();
                objPopUp.SetPopUp(CDefine.enumDialog.WARNING, $"경로를 열 수 없습니다.\n{ex.Message}");
                objPopUp.Owner = Window.GetWindow(this);
                objPopUp.ShowDialog();
            }
        }
    }
}