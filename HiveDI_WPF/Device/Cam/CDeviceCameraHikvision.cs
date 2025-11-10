using MvCameraControl;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HiveDI_WPF.CAM
{
    public class CDeviceCameraHikvision : CDeviceCameraAbstract
    {
        private IDeviceInfo m_objDeviceInfo;
        private IDevice device = null;
        private CallBackFunctionGrabImage m_objCallback;
        private int m_iCameraIndex = 0;
        private IFrameOut frameForSave;

        public CDeviceCameraHikvision(IDeviceInfo deviceInfo, int cameraIndex)
        {
            m_objDeviceInfo = deviceInfo;
            m_iCameraIndex = cameraIndex;
        }
        public override bool InitializeCam()
        {
            bool bReturn = false;
            do
            {
                try
                {
                    device = DeviceFactory.CreateDevice(m_objDeviceInfo);
                }
                catch (Exception ex)
                {

                }

                int result = device.Open();
                if (result != MvError.MV_OK)
                {

                }

                //무조건 트리거 모드 소프트웨어 트리거로?
                device.Parameters.SetEnumValueByString("TriggerSource", "Software");

                if (device is IGigEDevice)
                {
                    IGigEDevice gigEDevice = device as IGigEDevice;

                    int optionPacketSize;
                    result = gigEDevice.GetOptimalPacketSize(out optionPacketSize);
                    if (result != MvError.MV_OK)
                    {

                    }
                    else
                    {
                        result = device.Parameters.SetIntValue("GevSCPSPacketSize", (long)optionPacketSize);
                        if (result != MvError.MV_OK)
                        {

                        }
                    }
                }

                device.StreamGrabber.FrameGrabedEvent += OnImageGrabbed;
            } while (false);
            return bReturn;
        }

        public override void DeinitializeCam()
        {
            if (device != null)
            {
                device.Close();
                device.Dispose();
            }
        }

        public override bool StartGrab()
        {
            bool bReturn = false;
            var pDocument = CDocument.getDocument;
            do
            {
                IStreamGrabber grabber = device.StreamGrabber;
                int nRet = grabber.StartGrabbing();
                if (0 != nRet)
                {
                    //Console.WriteLine("START ERROR");
                    break;
                }

                bReturn = true;

            } while (false);

            return bReturn;
        }

        public override void StopGrab()
        {
            do
            {
                IStreamGrabber grabber = device.StreamGrabber;
                grabber.StopGrabbing();
            } while (false);
        }

        public override bool SnapShotCam(int camNum, string strBarcode)
        {
            bool bReturn = false;
            var pFormSetting = CWindowSetting.GetInstance();
            var pDocument = CDocument.getDocument;

            do
            {
                try
                {
                    if (null == frameForSave)
                        break;

                    ImageFormatInfo imageFormatInfo = new ImageFormatInfo();
                    imageFormatInfo.FormatType = ImageFormatType.Png;

                    string camPosition = "";
                    switch (camNum)
                    {
                        case 0: camPosition = "L"; break;
                        case 1: camPosition = "T"; break;
                        case 2: camPosition = "R"; break;
                    }

                    string imagePath = Path.Combine(pDocument.m_objConfig.GetSystemParameter().strImagePath, DateTime.Now.ToString("yyyy-MM-dd"), strBarcode.Trim());

                    if (!Directory.Exists(imagePath))
                        Directory.CreateDirectory(imagePath);

                    string imageName = Path.Combine(imagePath, $"{strBarcode.Trim()}_{DateTime.Now.ToString("hh-mm-ss-fff")}_{camPosition}" + "." + imageFormatInfo.FormatType.ToString());

                    Task.Run(() =>
                    {
                        device.ImageSaver.SaveImageToFile(imageName, frameForSave.Image, imageFormatInfo, CFAMethod.Equilibrated);

                    });

                    bReturn = true;
                }
                catch
                {

                }
            }
            while (false);

            return bReturn;
        }

        public override void SetGrabCallBackFunc(CallBackFunctionGrabImage callBackFunctionGrabImage)
        {
            m_objCallback = callBackFunctionGrabImage;
        }

        public override void SetGain(double dGain)
        {
            device.Parameters.SetFloatValue("Gain", float.Parse(dGain.ToString()));
        }

        public override void SetExposure(double dExposure)
        {
            int result = device.Parameters.SetFloatValue("ExposureTime", float.Parse(dExposure.ToString()));
        }

        public override void SetFrameRate(double dFrameRate)
        {
            device.Parameters.SetFloatValue("AcquisitionFrameRate", float.Parse(dFrameRate.ToString()));
        }

        public override bool IsConnect()
        {
            return device.IsConnected;
        }

        /*private void OnImageGrabbed(object sender, FrameGrabbedEventArgs e)
        {
            var pDocument = CDocument.getDocument;

            IFrameOut frameOut = e.FrameOut;
            IImage image = frameOut.Image;

            using (Bitmap bmp = image.ToBitmap())
            {
                if (null == bmp)
                {
                    return;
                }

                BitmapImage clone = (BitmapImage)bmp.Clone();
                m_objCallback(m_iCameraIndex, clone);
                frameForSave = frameOut.Clone() as IFrameOut;
            }

            //Thread.Sleep(1000);
        }*/
        private WriteableBitmap wpfBitmap;

        private void OnImageGrabbed(object sender, FrameGrabbedEventArgs e)
        {
            var frameOut = e.FrameOut;
            var image = frameOut.Image;

            // IImage -> System.Drawing.Bitmap
            using (Bitmap bmp = image.ToBitmap())
            {
                if (bmp == null) return;

                // 처음만 WriteableBitmap 생성
                if (wpfBitmap == null)
                {
                    wpfBitmap = new WriteableBitmap(
                        bmp.Width, bmp.Height, 96, 96, PixelFormats.Bgr24, null);
                }

                // Bitmap 데이터를 WriteableBitmap으로 복사
                var rect = new Int32Rect(0, 0, bmp.Width, bmp.Height);
                var bmpData = bmp.LockBits(
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    System.Drawing.Imaging.ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format24bppRgb);

                wpfBitmap.WritePixels(
                    rect,
                    bmpData.Scan0,
                    bmpData.Stride * bmp.Height,
                    bmpData.Stride);

                bmp.UnlockBits(bmpData);

                // 콜백 호출
                m_objCallback(m_iCameraIndex, wpfBitmap);
            }

            frameForSave = frameOut.Clone() as IFrameOut;
        }

        public override bool SetMode(CDefine.enumMode mode)
        {
            bool bReturn = false;

            do
            {
                if (CDefine.enumMode.LIVE == mode)
                {
                    device.Parameters.SetEnumValueByString("TriggerMode", "Off");
                }
                else if (CDefine.enumMode.TRIGGER == mode)
                {
                    int nRet = device.Parameters.SetEnumValueByString("TriggerMode", "On");
                    device.Parameters.SetEnumValueByString("TriggerSource", "Software");
                }

                bReturn = true;
            } while (false);

            return bReturn;

        }

        public override void SWTrigger()
        {
            int nRet = device.Parameters.SetCommandValue("TriggerSoftware");
            if (0 != nRet)
                Console.WriteLine("SW TRIGGER ERROR");
        }
    }
}
