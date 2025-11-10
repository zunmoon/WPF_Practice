using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HiveDI_WPF.CDeviceCameraAbstract;

namespace HiveDI_WPF
{
    public class CDeviceCamera
    {
        private CDeviceCameraAbstract m_objCamera;

        public CDeviceCamera(CDeviceCameraAbstract objDeviceCameraAbstract)
        {
            m_objCamera = objDeviceCameraAbstract;
        }

        public bool InitializeCam()
        {
            return m_objCamera.InitializeCam();
        }

        public void DeinitializeCam()
        {
            m_objCamera.DeinitializeCam();
        }
        public bool StartGrab()
        {
            return m_objCamera.StartGrab();
        }

        public void StopGrab()
        {
            m_objCamera.StopGrab();
        }

        public bool SnapShotCam(int camNum, string strBarcode)
        {
            return m_objCamera.SnapShotCam(camNum, strBarcode);
        }

        public void SetGrabCallBackFunc(CallBackFunctionGrabImage callBackFunctionGrabImage)
        {
            m_objCamera.SetGrabCallBackFunc(callBackFunctionGrabImage);
        }

        public void SetProcessCallBackFunc()
        {
            m_objCamera.SetProcessCallBackFunc();
        }

        public CDeviceCameraAbstract GetDevice()
        {
            return m_objCamera;
        }

        public void SetGain(double dGain)
        {
            m_objCamera.SetGain(dGain);
        }

        public void SetExposure(double dExposure)
        {
            m_objCamera.SetExposure(dExposure);
        }

        public void SetFrameRate(double dFrameRate)
        {
            m_objCamera.SetFrameRate(dFrameRate);
        }
        public bool IsConnect()
        {
            return m_objCamera.IsConnect();
        }

        public bool Setmode(CDefine.enumMode mode)
        {
            return m_objCamera.SetMode(mode);
        }

        public void SWTrigger()
        {
            m_objCamera.SWTrigger();
        }
    }
}
