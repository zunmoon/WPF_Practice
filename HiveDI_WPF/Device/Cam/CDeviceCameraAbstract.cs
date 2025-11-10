using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace HiveDI_WPF
{
    public abstract class CDeviceCameraAbstract
    {
        public delegate void CallBackFunctionGrabImage(int iCameraIndex, WriteableBitmap bmp);

        public abstract bool InitializeCam();
        public abstract void DeinitializeCam();
        public abstract bool StartGrab();
        public abstract void StopGrab();
        public abstract bool SnapShotCam(int camNum, string strBarcode);

        public abstract void SetGain(double dGain);

        public abstract void SetExposure(double dExposure);

        public virtual void SetFrameRate(double dFrameRate)
        {
        }

        public virtual void SetGrabCallBackFunc(CallBackFunctionGrabImage callBackFunctionGrab)
        {
        }

        public virtual void SetProcessCallBackFunc()
        {
        }

        public virtual bool IsConnect()
        {
            return false;
        }

        public virtual bool SetMode(CDefine.enumMode mode)
        {
            return false;
        }

        public virtual void SWTrigger()
        {

        }

    }
}
