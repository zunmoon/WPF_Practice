using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using USBLensCtrlLibrary;
using static HiveDI_WPF.CDefine;

namespace HiveDI_WPF
{
    class CDocument
    {
        private static CDocument m_objDocument = null;
        private CWindowFrame m_objWindowFrame = null;
        public CConfig m_objConfig;
        public CProcessMain m_objProcessMain;
        private CDefine.enumCamMode eCamMode = enumCamMode.LIVE_MODE_OFF;
        private CDefine.enumFocusType eFocusType = enumFocusType.FOCUS_FINAL;
        public List<IDeviceInfo> m_objDeviceInfoList = new List<IDeviceInfo>();
        public List<string> m_objLensSerial = new List<string>();
        public USBLensCtrl lensCtrl = new USBLensCtrl();

        public Thread m_ThreadSplashWindow;

        public static CDocument getDocument
        {
            get
            {
                if (null == m_objDocument)
                {
                    m_objDocument = new CDocument();
                }
                return m_objDocument;
            }
        }

        public bool Initialize()
        {
            bool bReturn = false;
            do
            {
                m_ThreadSplashWindow = new Thread(() =>
                {
                    LoadingScreen.ShowSplashScreen();
                });
                m_ThreadSplashWindow.SetApartmentState(ApartmentState.STA);
                m_ThreadSplashWindow.IsBackground = true;
                m_ThreadSplashWindow.Start();

                LoadingScreen.UpdateStatusTextWithStatus("Initialize Config", TypeOfMessage.Warning);
                //Config 생성
                m_objConfig = new CConfig();
                if (false == m_objConfig.Initialize())
                {
                    LoadingScreen.UpdateStatusTextWithStatus("Initialize Config Faile", TypeOfMessage.Warning);
                    break;
                }
                LoadingScreen.SetValue(100);
                LoadingScreen.UpdateStatusTextWithStatus("Initialize Config Success", TypeOfMessage.Success);

                LoadingScreen.UpdateStatusTextWithStatus("Scan Camera", TypeOfMessage.Warning);
                int nRet = DeviceEnumerator.EnumDevices(m_objConfig.enumTLayerType, out m_objDeviceInfoList);
                lensCtrl.Scan(out m_objLensSerial, out string msg);
                LoadingScreen.SetValue(100);
                LoadingScreen.UpdateStatusTextWithStatus("Scan Camera Success", TypeOfMessage.Success);

                LoadingScreen.UpdateStatusTextWithStatus("Initialize Process", TypeOfMessage.Warning);
                m_objProcessMain = new CProcessMain();
                if (false == m_objProcessMain.Initialize())
                {
                    LoadingScreen.UpdateStatusTextWithStatus("Initialize Process Fail", TypeOfMessage.Error);
                    break;
                }

                LoadingScreen.SetValue(100);
                LoadingScreen.UpdateStatusTextWithStatus("Initialize Process Success", TypeOfMessage.Success);

                bReturn = true;

            } while (false);

            return bReturn;
        }

        public CDefine.enumCamMode GetCameMode()
        {
            return eCamMode;
        }

        public void SetCamMode(CDefine.enumCamMode mode)
        {
            eCamMode = mode;
        }

        private CDefine.enumSave eSave = enumSave.FALSE;
        public void SetSave(CDefine.enumSave bSave)
        {
            eSave = bSave;
        }

        public CDefine.enumSave GetSave()
        {
            return eSave;
        }
        public CDefine.enumFocusType GetFocusType()
        {
            return eFocusType;
        }

        public void SetFocusType(CDefine.enumFocusType type)
        {
            eFocusType = type;
        }

        public void UpdateDisplayImageMain(int iCameraIndex, WriteableBitmap bmp)
        {

            do
            {
                CWindowMain obj = CWindowMain.GetInstance();

                if (obj.Dispatcher.CheckAccess())
                {
                    obj.m_delegateUpdateDisplayImage(iCameraIndex, bmp);
                }
                else
                {
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        obj.UpdateDisplayImage(iCameraIndex, bmp);
                    });

                }

            } while (false);
        }

        public void UpdateDisplayImageSetting(int iCameraIndex, WriteableBitmap bmp)
        {
            do
            {
                CWindowSetting obj = CWindowSetting.GetInstance();

                if (obj.Dispatcher.CheckAccess())
                {
                    obj.m_delegateUpdateDisplayImage(iCameraIndex, bmp);
                }
                else
                {
                    ThreadPool.QueueUserWorkItem(_ =>
                    {
                        obj.UpdateDisplay(iCameraIndex, bmp);
                    });

                }


            } while (false);
        }

        public CWindowFrame GetWindowFrame()
        {
            do
            {
                // 메인 프레임 주소 있는지 확인
                if (null != m_objWindowFrame)
                    break;

                try
                {
                    CWindowFrame objMain = null;

                    // 없으면 폼 컬랙션에서 찾음 --> 애플리케이션에서 현재 열려 있는 폼을 가져옴.
                    foreach (Window win in Application.Current.Windows)
                    {
                        objMain = win as CWindowFrame;
                        if (objMain != null)
                            break;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            while (false);

            return m_objWindowFrame;
        }
    }
}
