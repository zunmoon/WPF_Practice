using Microsoft.WindowsAPICodePack.Dialogs;
using MvCameraControl;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static HiveDI_WPF.CConfig;

namespace HiveDI_WPF
{
    public partial class CWindowSetting : UserControl
    {
        readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice
                                                   | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice
                                                   | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;

        private CSystemParameter m_objSystemParameter;
        private static CWindowSetting _instance;

        public delegate void DelegateUpdateDisplayImage(int iCameraIndex, WriteableBitmap bmp);
        public DelegateUpdateDisplayImage m_delegateUpdateDisplayImage;

        private int _selectedCamIndex = 0;

        public CWindowSetting()
        {
            InitializeComponent();
            _instance = this;

            m_delegateUpdateDisplayImage = new DelegateUpdateDisplayImage(UpdateDisplayImage);
            Initialize();
        }

        public bool Initialize()
        {
            bool bReturn = false;
            var pColor = new CDefineColor();

            do
            {
                // BtnFreeGrab 색상 초기화
                BtnFreeGrab.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(00, 00, 00)
                );
            } while (false);

            return bReturn;
        }

        public static CWindowSetting GetInstance()
        {
            return _instance;
        }

        public bool SetVisible(bool bVisible)
        {
            bool bReturn = false;
            var pDocument = CDocument.getDocument;

            do
            {
                this.Visibility = bVisible ? Visibility.Visible : Visibility.Collapsed;

                if (bVisible)
                {
                    LoadCameraList();
                    LoadLensList();

                    m_objSystemParameter = pDocument.m_objConfig.GetSystemParameter();

                    CbCam1.SelectedItem = m_objSystemParameter.strDeviceSerialCam1;
                    CbCam2.SelectedItem = m_objSystemParameter.strDeviceSerialCam2;
                    CbCam3.SelectedItem = m_objSystemParameter.strDeviceSerialCam3;

                    tbExposureTimeCam1.Text = m_objSystemParameter.dExposureTimeCam1.ToString();
                    tbGainCam1.Text = m_objSystemParameter.dGainCam1.ToString();
                    tbFrameRateCam1.Text = m_objSystemParameter.dFrameRateCam1.ToString();

                    tbExposureTimeCam2.Text = m_objSystemParameter.dExposureTimeCam2.ToString();
                    tbGainCam2.Text = m_objSystemParameter.dGainCam2.ToString();
                    tbFrameRateCam2.Text = m_objSystemParameter.dFrameRateCam2.ToString();

                    tbExposureTimeCam3.Text = m_objSystemParameter.dExposureTimeCam3.ToString();
                    tbGainCam3.Text = m_objSystemParameter.dGainCam3.ToString();
                    tbFrameRateCam3.Text = m_objSystemParameter.dFrameRateCam3.ToString();

                    cbLensA.SelectedItem = m_objSystemParameter.strLensA;
                    cbLensB.SelectedItem = m_objSystemParameter.strLensB;
                    cbLensC.SelectedItem = m_objSystemParameter.strLensC;

                    tbFocusALensA.Text = m_objSystemParameter.dFocusALensA.ToString();
                    tbFocusBLensA.Text = m_objSystemParameter.dFocusBLensA.ToString();
                    tbFocusCLensA.Text = m_objSystemParameter.dFocusCLensA.ToString();

                    tbFocusALensB.Text = m_objSystemParameter.dFocusALensB.ToString();
                    tbFocusBLensB.Text = m_objSystemParameter.dFocusBLensB.ToString();
                    tbFocusCLensB.Text = m_objSystemParameter.dFocusCLensB.ToString();

                    tbFocusALensC.Text = m_objSystemParameter.dFocusALensC.ToString();
                    tbFocusBLensC.Text = m_objSystemParameter.dFocusBLensC.ToString();
                    tbFocusCLensC.Text = m_objSystemParameter.dFocusCLensC.ToString();

                    cbPort.SelectedItem = m_objSystemParameter.strSerialPortName;
                    cbBaudRate.SelectedItem = m_objSystemParameter.iSerialPortBaudRate.ToString();

                    tbPath.Text = m_objSystemParameter.strImagePath;
                }

                bReturn = true;
            } while (false);

            return bReturn;
        }

        private void LoadCameraList()
        {
            var pDocument = CDocument.getDocument;
            CbCam1.Items.Clear();
            CbCam2.Items.Clear();
            CbCam3.Items.Clear();

            for (int i = 0; i < pDocument.m_objDeviceInfoList.Count; i++)
            {
                IDeviceInfo deviceInfo = pDocument.m_objDeviceInfoList[i];
                CbCam1.Items.Add(deviceInfo.SerialNumber);
                CbCam2.Items.Add(deviceInfo.SerialNumber);
                CbCam3.Items.Add(deviceInfo.SerialNumber);
            }
        }

        private void LoadLensList()
        {
            var pDocument = CDocument.getDocument;

            cbLensA.Items.Clear();
            cbLensB.Items.Clear();
            cbLensC.Items.Clear();

            for (int iSerialNumCount = 0; iSerialNumCount < pDocument.m_objLensSerial.Count; iSerialNumCount++)
            {
                cbLensA.Items.Add(pDocument.m_objLensSerial[iSerialNumCount].ToString());
                cbLensB.Items.Add(pDocument.m_objLensSerial[iSerialNumCount].ToString());
                cbLensC.Items.Add(pDocument.m_objLensSerial[iSerialNumCount].ToString());
            }
        }

        private void tbExposure_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            this.SetVisible(true);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;

            m_objSystemParameter.strDeviceSerialCam1 = CbCam1.SelectedItem?.ToString() ?? "";
            m_objSystemParameter.strDeviceSerialCam2 = CbCam2.SelectedItem?.ToString() ?? "";
            m_objSystemParameter.strDeviceSerialCam3 = CbCam3.SelectedItem?.ToString() ?? "";

            if (!double.TryParse(tbExposureTimeCam1.Text, out m_objSystemParameter.dExposureTimeCam1))
                m_objSystemParameter.dExposureTimeCam1 = 0;
            if (!double.TryParse(tbExposureTimeCam2.Text, out m_objSystemParameter.dExposureTimeCam2))
                m_objSystemParameter.dExposureTimeCam2 = 0;
            if (!double.TryParse(tbExposureTimeCam3.Text, out m_objSystemParameter.dExposureTimeCam3))
                m_objSystemParameter.dExposureTimeCam3 = 0;

            if (!double.TryParse(tbGainCam1.Text, out m_objSystemParameter.dGainCam1))
                m_objSystemParameter.dGainCam1 = 0;
            if (!double.TryParse(tbGainCam2.Text, out m_objSystemParameter.dGainCam2))
                m_objSystemParameter.dGainCam2 = 0;
            if (!double.TryParse(tbGainCam3.Text, out m_objSystemParameter.dGainCam3))
                m_objSystemParameter.dGainCam3 = 0;

            if (!double.TryParse(tbFrameRateCam1.Text, out m_objSystemParameter.dFrameRateCam1))
                m_objSystemParameter.dFrameRateCam1 = 0;
            if (!double.TryParse(tbFrameRateCam2.Text, out m_objSystemParameter.dFrameRateCam2))
                m_objSystemParameter.dFrameRateCam2 = 0;
            if (!double.TryParse(tbFrameRateCam3.Text, out m_objSystemParameter.dFrameRateCam3))
                m_objSystemParameter.dFrameRateCam3 = 0;

            m_objSystemParameter.strLensA = cbLensA.SelectedItem?.ToString() ?? "";
            m_objSystemParameter.strLensB = cbLensB.SelectedItem?.ToString() ?? "";
            m_objSystemParameter.strLensC = cbLensC.SelectedItem?.ToString() ?? "";

            if (!double.TryParse(tbFocusALensA.Text, out m_objSystemParameter.dFocusALensA))
                m_objSystemParameter.dFocusALensA = 0;
            if (!double.TryParse(tbFocusBLensA.Text, out m_objSystemParameter.dFocusBLensA))
                m_objSystemParameter.dFocusBLensA = 0;
            if (!double.TryParse(tbFocusCLensA.Text, out m_objSystemParameter.dFocusCLensA))
                m_objSystemParameter.dFocusCLensA = 0;

            if (!double.TryParse(tbFocusALensB.Text, out m_objSystemParameter.dFocusALensB))
                m_objSystemParameter.dFocusALensB = 0;
            if (!double.TryParse(tbFocusBLensB.Text, out m_objSystemParameter.dFocusBLensB))
                m_objSystemParameter.dFocusBLensB = 0;
            if (!double.TryParse(tbFocusCLensB.Text, out m_objSystemParameter.dFocusCLensB))
                m_objSystemParameter.dFocusCLensB = 0;

            if (!double.TryParse(tbFocusALensC.Text, out m_objSystemParameter.dFocusALensC))
                m_objSystemParameter.dFocusALensC = 0;
            if (!double.TryParse(tbFocusBLensC.Text, out m_objSystemParameter.dFocusBLensC))
                m_objSystemParameter.dFocusBLensC = 0;
            if (!double.TryParse(tbFocusCLensC.Text, out m_objSystemParameter.dFocusCLensC))
                m_objSystemParameter.dFocusCLensC = 0;

            m_objSystemParameter.strSerialPortName = cbPort.SelectedItem?.ToString() ?? "";
            if (!int.TryParse(cbBaudRate.SelectedItem?.ToString(), out m_objSystemParameter.iSerialPortBaudRate))
                m_objSystemParameter.iSerialPortBaudRate = 0;

            m_objSystemParameter.strImagePath = tbPath.Text ?? "";

            var objPopUp = new CWindowPopUp();
            objPopUp.SetPopUp(CDefine.enumDialog.QUESTION, "시스템 파라미터를 저장하시겠습니까?", 1);
            if(true == objPopUp.ShowDialog())
            {
                pDocument.m_objConfig.SaveSystemParameter(m_objSystemParameter);
            }
        }

        private void btnSetPath_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new CommonOpenFileDialog();
            dlg.IsFolderPicker = true;
            if (dlg.ShowDialog() == CommonFileDialogResult.Ok)
            {
                string selectedPath = dlg.FileName;
                string fullPath = Path.Combine(selectedPath, "HiveLensCtrl");
                tbPath.Text = fullPath;
            }
        }

        private void rbCam_CheckedChanged(object sender, RoutedEventArgs e)
        {
            RadioButton checkedRb = (RadioButton)sender;

            switch (checkedRb.Name)
            {
                case "rbCam1": imageBox1.Source = null; _selectedCamIndex = 0; break;
                case "rbCam2": imageBox1.Source = null; _selectedCamIndex = 1; break;
                case "rbCam3": imageBox1.Source = null; _selectedCamIndex = 2; break;
            }
        }

        public void UpdateDisplayImage(int iCameraIndex, WriteableBitmap bmp)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(() => UpdateDisplay(iCameraIndex, bmp)));
            }
            else
            {
                UpdateDisplay(iCameraIndex, bmp);
            }
        }

        public void UpdateDisplay(int iCameraIndex, WriteableBitmap bmp)
        {
            if (iCameraIndex != _selectedCamIndex) return;
            imageBox1.Source = bmp;
        }

        private void BtnFreeGrab_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            var pColor = new CDefineColor();

            var brush = (BtnFreeGrab.Background as System.Windows.Media.SolidColorBrush);
            var currentColor = brush.Color;

            if (currentColor == System.Windows.Media.Color.FromRgb(00, 00 ,00))
            {
                pDocument.SetCamMode(CDefine.enumCamMode.LIVE_MODE_ON);
                BtnFreeGrab.Background = Brushes.Lime;
            }
            else
            {
                pDocument.SetCamMode(CDefine.enumCamMode.LIVE_MODE_OFF);
                BtnFreeGrab.Background = Brushes.Black;
            }
        }

        private void BtnFocusMoveLensA_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            pDocument.m_objProcessMain._lensManager.m_objLens[0].m_objLensCtrl.SetFocusPosition(ushort.Parse(tbLensA.Text));
        }
        private void BtnFocusMoveLensB_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            pDocument.m_objProcessMain._lensManager.m_objLens[1].m_objLensCtrl.SetFocusPosition(ushort.Parse(tbLensB.Text));
        }
        private void BtnFocusMoveLensC_Click(object sender, RoutedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            pDocument.m_objProcessMain._lensManager.m_objLens[2].m_objLensCtrl.SetFocusPosition(ushort.Parse(tbLensC.Text));
        }

        private void imageBox1_DoubleClick(object sender, RoutedEventArgs e)
        {
            ZoomtoFit(imageBox1);
        }

        private void ZoomtoFit(Image img)
        {
            if (img.RenderTransform is ScaleTransform st)
            {
                st.ScaleX = 1.0;
                st.ScaleY = 1.0;
            }
        }
    }
}