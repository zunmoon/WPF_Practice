using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Media.Imaging;

namespace HiveDI_WPF
{
    public class CDeviceCameraManager
    {
        public CDeviceCamera[] m_objCameras = new CDeviceCamera[3];

        private Dictionary<string, int> barcodeCounts = new Dictionary<string, int>();
        private Dictionary<int, int> cameraCounts = new Dictionary<int, int>();
        private string iniPath = "SaveImage.ini";
        private string iniTotalPath = "SaveTotal.ini";
        private bool bFirst = true;
        private bool bFirstCount = true;


        private int firstCountL = 0;
        private int firstCountT = 0;
        private int firstCountR = 0;
        private int firstCountTotal = 0;
        private string lastBarcode = "";
        public CDeviceCameraManager()
        {

        }

        public bool Initialize()
        {
            var pDocument = CDocument.getDocument;
            bool bReturn = false;
            var pFormAuto = CWindowMain.GetInstance();

            //XLWorkbook workbook;
            //IXLWorksheet sheet;

            do
            {
                //무조건 카메라 1, 2, 3 순서대로 들어가게끔
                for (int iDeviceInfoCount = 0; iDeviceInfoCount < pDocument.m_objDeviceInfoList.Count; iDeviceInfoCount++)
                {
                    if (pDocument.m_objConfig.GetSystemParameter().strDeviceSerialCam1 == pDocument.m_objDeviceInfoList[iDeviceInfoCount].SerialNumber)
                    {
                        var camera = new CDeviceCamera(new CAM.CDeviceCameraHikvision(pDocument.m_objDeviceInfoList[iDeviceInfoCount], 0));
                        camera.InitializeCam();
                        camera.SetGrabCallBackFunc(grabCallback);
                        m_objCameras[0] = camera;
                    }
                    else if (pDocument.m_objConfig.GetSystemParameter().strDeviceSerialCam2 == pDocument.m_objDeviceInfoList[iDeviceInfoCount].SerialNumber)
                    {
                        var camera = new CDeviceCamera(new CAM.CDeviceCameraHikvision(pDocument.m_objDeviceInfoList[iDeviceInfoCount], 1));
                        camera.InitializeCam();
                        camera.SetGrabCallBackFunc(grabCallback);
                        m_objCameras[1] = camera;
                    }
                    else if (pDocument.m_objConfig.GetSystemParameter().strDeviceSerialCam3 == pDocument.m_objDeviceInfoList[iDeviceInfoCount].SerialNumber)
                    {
                        var camera = new CDeviceCamera(new CAM.CDeviceCameraHikvision(pDocument.m_objDeviceInfoList[iDeviceInfoCount], 2));
                        camera.InitializeCam();
                        camera.SetGrabCallBackFunc(grabCallback);
                        m_objCameras[2] = camera;
                    }
                }

                bReturn = true;
                //LoadFromIni();

            } while (false);

            //pFormAuto.imageBox1.ZoomToFit();
            //pFormAuto.imageBox2.ZoomToFit();
            //pFormAuto.imageBox3.ZoomToFit();
            return bReturn;
        }

        public void Deinitialize()
        {
            foreach (var cam in m_objCameras)
            {
                if (null != cam)
                {
                    cam.DeinitializeCam();
                }
            }
        }

        public void StartAllGrab()
        {
            foreach (var cam in m_objCameras)
                if (null != cam)
                    cam.StartGrab();
        }

        public void StopAllGrab()
        {
            foreach (var cam in m_objCameras)
                if (null != cam)
                    cam.StopGrab();
        }

        public void SnapShotAllCam(string strBarcode)
        {
            var pDocument = CDocument.getDocument;

            bool bTotalResult = false;
            int camNum = 0;

            pDocument.SetSave(CDefine.enumSave.TRUE);
            foreach (var cam in m_objCameras)
            {
                if (null == cam)
                    break;

                bool bSnapShotResult = cam.SnapShotCam(camNum, strBarcode);
                bTotalResult |= bSnapShotResult;

                if (bSnapShotResult)
                {
                    if (lastBarcode == "")
                        lastBarcode = strBarcode;

                    if (lastBarcode != strBarcode)
                    {
                        lastBarcode = strBarcode;
                        LoadFromIni(lastBarcode);

                    }
                    // 카메라별 카운트 증가
                    if (!cameraCounts.ContainsKey(camNum))
                        cameraCounts[camNum] = 0;
                    cameraCounts[camNum]++;

                    SaveToIni(strBarcode, camNum, cameraCounts);
                }

                camNum++;
            }
            pDocument.SetSave(CDefine.enumSave.FALSE);

            // 하나라도 저장 성공하면 전체 카운트 증가
            if (bTotalResult)
            {
                // 바코드별 카운트 증가
                if (!barcodeCounts.ContainsKey(strBarcode))
                    barcodeCounts[strBarcode] = 0;
                barcodeCounts[strBarcode]++;

                // 오늘 전체 카운트 증가
                //todayTotalCount++;

                //using (var objPopUpSuccess = new CFormPopUpSuccess())
                //{
                //    objPopUpSuccess.SetPopupSuccess(CDefine.enumDialog.SUCCESS, "이미지 저장이 완료되었습니다.");
                //    objPopUpSuccess.ShowDialog();
                //}
                //strBarcode = strBarcode.Trim();
                SaveToIni(strBarcode, barcodeCounts);
                LoadFromIni(strBarcode);
            }
        }

        private bool SaveToIni(string strBarcode, Dictionary<string, int> barcodeCounts)
        {
            bool bReturn = false;

            var pDocument = CDocument.getDocument;

            var today = DateTime.Now.ToString("yyyy-MM-dd");

            do
            {
                string strPath = string.Format(@"{0}\{1}", pDocument.m_objConfig.GetCurrentPath(), CDefine.DEF_IMAGE_INI);
                ClassINI objINI = new ClassINI(strPath);

                string strSection = "IMAGE";
                objINI.WriteValue(strSection, "Date", today);
                //objINI.WriteValue(strSection, $"Total_Today_{today}", todayTotalCount);
                //objINI.WriteValue(strSection, "Barcode", strBarcode);
                if (objINI.GetInt32(strSection, $"{today}_{strBarcode.Trim()}_Count", 0) == 0)
                {
                    objINI.WriteValue(strSection, $"{today}_{strBarcode.Trim()}_Count", barcodeCounts[strBarcode]);
                }
                else
                {
                    if (bFirstCount)
                    {
                        objINI.WriteValue(strSection, $"{today}_{strBarcode.Trim()}_Count", objINI.GetInt32(strSection, $"{today}_{strBarcode.Trim()}_Count", 0) + barcodeCounts[strBarcode]);
                        firstCountTotal = objINI.GetInt32(strSection, $"{today}_{strBarcode.Trim()}_Count", 0);
                        bFirstCount = false;
                    }
                    else
                    {
                        objINI.WriteValue(strSection, $"{today}_{strBarcode.Trim()}_Count", firstCountTotal + barcodeCounts[strBarcode]);
                    }

                }

                bReturn = true;
            } while (false);

            return bReturn;
        }

        private bool SaveToIni(string strBarcode, int camIndex, Dictionary<int, int> cameraCounts)
        {
            bool bReturn = false;

            var pDocument = CDocument.getDocument;

            var today = DateTime.Now.ToString("yyyy-MM-dd");

            do
            {
                string strPath = string.Format(@"{0}\{1}", pDocument.m_objConfig.GetCurrentPath(), CDefine.DEF_IMAGE_INI);
                ClassINI objINI = new ClassINI(strPath);

                string strSection = "IMAGE";

                switch (camIndex)
                {
                    case 0: objINI.WriteValue(strSection, $"{strBarcode.Trim()}_LEFT", objINI.GetInt32(strSection, $"{strBarcode.Trim()}_LEFT", 0) + 1); break;
                    case 1: objINI.WriteValue(strSection, $"{strBarcode.Trim()}_TOP", objINI.GetInt32(strSection, $"{strBarcode.Trim()}_TOP", 0) + 1); break;
                    case 2: objINI.WriteValue(strSection, $"{strBarcode.Trim()}_RIGHT", objINI.GetInt32(strSection, $"{strBarcode.Trim()}_RIGHT", 0) + 1); break;
                }

                bReturn = true;
            } while (false);

            return bReturn;
        }

        //public bool LoadFromIni()
        //{
        //    bool bReturn = false;

        //    var pDocument = CDocument.getDocument;

        //    var today = DateTime.Now.ToString("yyyy-MM-dd");
        //    do
        //    {
        //        string strPath = string.Format(@"{0}\{1}", pDocument.m_objConfig.GetCurrentPath(), CDefine.DEF_IMAGE_INI);
        //        ClassINI objINI = new ClassINI(strPath);

        //        string strSection = "IMAGE";

        //        bReturn = true;

        //    } while (false);

        //    return bReturn;
        //}

        public bool LoadFromIni(string strBarcode)
        {
            bool bReturn = false;

            var pDocument = CDocument.getDocument;
            var pWindowMain = CWindowMain.GetInstance();

            var today = DateTime.Now.ToString("yyyy-MM-dd");
            do
            {
                string strPath = string.Format(@"{0}\{1}", pDocument.m_objConfig.GetCurrentPath(), CDefine.DEF_IMAGE_INI);
                ClassINI objINI = new ClassINI(strPath);

                string strSection = "IMAGE";
                pWindowMain.labelDataL.Content = objINI.GetInt32(strSection, $"{strBarcode.Trim()}_LEFT", 0).ToString();
                cameraCounts[0] = objINI.GetInt32(strSection, $"{strBarcode.Trim()}_LEFT", 0);
                pWindowMain.labelDataT.Content = objINI.GetInt32(strSection, $"{strBarcode.Trim()}_TOP", 0).ToString();
                cameraCounts[1] = objINI.GetInt32(strSection, $"{strBarcode.Trim()}_TOP", 0);
                pWindowMain.labelDataR.Content = objINI.GetInt32(strSection, $"{strBarcode.Trim()}_RIGHT", 0).ToString();
                cameraCounts[2] = objINI.GetInt32(strSection, $"{strBarcode.Trim()}_RIGHT", 0);
                pWindowMain.label1.Content = objINI.GetInt32(strSection, $"{today}_{strBarcode.Trim()}_Count", 0).ToString();


                bReturn = true;

            } while (false);

            return bReturn;
        }
        public void SetAllGain()
        {
            var pDocument = CDocument.getDocument;

            for (int iCameraCount = 0; iCameraCount < m_objCameras.Length; iCameraCount++)
            {
                if (null != m_objCameras[iCameraCount])
                {
                    if (0 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dGainCam1;
                        m_objCameras[iCameraCount].SetGain(dGain);
                    }
                    else if (1 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dGainCam2;
                        m_objCameras[iCameraCount].SetGain(dGain);
                    }
                    else if (2 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dGainCam2;
                        m_objCameras[iCameraCount].SetGain(dGain);
                    }
                }
            }
        }

        public void SetAllExposureTime()
        {
            var pDocument = CDocument.getDocument;

            for (int iCameraCount = 0; iCameraCount < m_objCameras.Length; iCameraCount++)
            {
                if (null != m_objCameras[iCameraCount])
                {
                    if (0 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dExposureTimeCam1;
                        m_objCameras[iCameraCount].SetExposure(dGain);
                    }
                    else if (1 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dExposureTimeCam2;
                        m_objCameras[iCameraCount].SetExposure(dGain);
                    }
                    else if (2 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dExposureTimeCam3;
                        m_objCameras[iCameraCount].SetExposure(dGain);
                    }
                }
            }
        }

        public void SetAllFrameRate()
        {
            var pDocument = CDocument.getDocument;

            for (int iCameraCount = 0; iCameraCount < m_objCameras.Length; iCameraCount++)
            {
                if (null != m_objCameras[iCameraCount])
                {
                    if (0 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dFrameRateCam1;
                        m_objCameras[iCameraCount].SetFrameRate(dGain);
                    }
                    else if (1 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dFrameRateCam2;
                        m_objCameras[iCameraCount].SetFrameRate(dGain);
                    }
                    else if (2 == iCameraCount)
                    {
                        double dGain = pDocument.m_objConfig.GetSystemParameter().dFrameRateCam3;
                        m_objCameras[iCameraCount].SetFrameRate(dGain);
                    }
                }
            }
        }

        public void SWTrigger()
        {
            foreach (var cam in m_objCameras)
            {
                if (null != cam)
                {
                    cam.SWTrigger();
                }
            }
        }
        public CDeviceCamera GetCamera(int index)
        {
            if (index < 0 || index >= m_objCameras.Length)
                return null;
            return m_objCameras[index];
        }

        public void SetMode(CDefine.enumMode mode)
        {
            foreach (var cam in m_objCameras)
            {
                if (null != cam)
                {
                    if (CDefine.enumMode.LIVE == mode)
                    {
                        cam.Setmode(CDefine.enumMode.LIVE);
                    }
                    else
                    {
                        cam.Setmode(CDefine.enumMode.TRIGGER);
                    }
                }
            }
        }

        private void grabCallback(int iCameraIndex, WriteableBitmap bmp)
        {
            var pDocument = CDocument.getDocument;

            pDocument.UpdateDisplayImageMain(iCameraIndex, bmp);

            pDocument.UpdateDisplayImageSetting(iCameraIndex, bmp);
        }
    }
}
