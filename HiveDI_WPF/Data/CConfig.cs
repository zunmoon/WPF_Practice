using MvCameraControl;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveDI_WPF
{
    public class CConfig
    {
        private string m_strCurrentPath;
        private CSystemParameter m_objSystemParameter;

        public readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice
                                   | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;
        public class CSystemParameter : ICloneable
        {
            public string strDeviceSerialCam1;
            public string strDeviceSerialCam2;
            public string strDeviceSerialCam3;

            public double dGainCam1;
            public double dGainCam2;
            public double dGainCam3;

            public double dExposureTimeCam1;
            public double dExposureTimeCam2;
            public double dExposureTimeCam3;

            public double dFrameRateCam1;
            public double dFrameRateCam2;
            public double dFrameRateCam3;

            public string strLensA;
            public string strLensB;
            public string strLensC;

            public double dFocusALensA;
            public double dFocusBLensA;
            public double dFocusCLensA;

            public double dFocusALensB;
            public double dFocusBLensB;
            public double dFocusCLensB;

            public double dFocusALensC;
            public double dFocusBLensC;
            public double dFocusCLensC;

            public string strSerialPortName;
            public int iSerialPortBaudRate;

            public string strImagePath;
            public int iImageFormat;

            public object Clone()
            {
                CSystemParameter obj = new CSystemParameter();
                obj.strDeviceSerialCam1 = this.strDeviceSerialCam1;
                obj.strDeviceSerialCam2 = this.strDeviceSerialCam2;
                obj.strDeviceSerialCam3 = this.strDeviceSerialCam3;

                obj.dGainCam1 = this.dGainCam1;
                obj.dGainCam2 = this.dGainCam2;
                obj.dGainCam3 = this.dGainCam3;

                obj.dExposureTimeCam1 = this.dExposureTimeCam1;
                obj.dExposureTimeCam2 = this.dExposureTimeCam2;
                obj.dExposureTimeCam3 = this.dExposureTimeCam3;

                obj.dFrameRateCam1 = this.dFrameRateCam1;
                obj.dFrameRateCam2 = this.dFrameRateCam2;
                obj.dFrameRateCam3 = this.dFrameRateCam3;

                obj.strLensA = this.strLensA;
                obj.strLensB = this.strLensB;
                obj.strLensC = this.strLensC;

                obj.dFocusALensA = this.dFocusALensA;
                obj.dFocusBLensA = this.dFocusBLensA;
                obj.dFocusCLensA = this.dFocusCLensA;

                obj.dFocusALensB = this.dFocusALensB;
                obj.dFocusBLensB = this.dFocusBLensB;
                obj.dFocusCLensB = this.dFocusCLensB;

                obj.dFocusALensC = this.dFocusALensC;
                obj.dFocusBLensC = this.dFocusBLensC;
                obj.dFocusCLensC = this.dFocusCLensC;

                obj.strSerialPortName = this.strSerialPortName;
                obj.iSerialPortBaudRate = this.iSerialPortBaudRate;

                obj.strImagePath = this.strImagePath;
                obj.iImageFormat = this.iImageFormat;

                return obj;
            }
        }


        public bool Initialize()
        {
            bool bReturn = false;
            do
            {
                m_strCurrentPath = Directory.GetCurrentDirectory();
                m_objSystemParameter = new CSystemParameter();

                LoadSystemParameter();
                SaveSystemParameter(m_objSystemParameter);
                bReturn = true;

            } while (false);

            return bReturn;
        }

        public bool LoadSystemParameter()
        {
            bool bReturn = false;
            do
            {
                string strPath = string.Format(@"{0}\{1}", m_strCurrentPath, CDefine.DEF_CONFIG_INI);
                ClassINI objINI = new ClassINI(strPath);

                string strSection = "CAMERA";
                var varParameter = m_objSystemParameter;
                varParameter.strDeviceSerialCam1 = objINI.GetString(strSection, "strDeviceSerialCam1", "");
                varParameter.strDeviceSerialCam2 = objINI.GetString(strSection, "strDeviceSerialCam2", "");
                varParameter.strDeviceSerialCam3 = objINI.GetString(strSection, "strDeviceSerialCam3", "");

                varParameter.dGainCam1 = objINI.GetDouble(strSection, "dGainCam1", 0);
                varParameter.dGainCam2 = objINI.GetDouble(strSection, "dGainCam2", 0);
                varParameter.dGainCam3 = objINI.GetDouble(strSection, "dGainCam3", 0);

                varParameter.dExposureTimeCam1 = objINI.GetDouble(strSection, "dExposureTimeCam1", 1);
                varParameter.dExposureTimeCam2 = objINI.GetDouble(strSection, "dExposureTimeCam2", 1);
                varParameter.dExposureTimeCam3 = objINI.GetDouble(strSection, "dExposureTimeCam3", 1);

                varParameter.dFrameRateCam1 = objINI.GetDouble(strSection, "dFrameRateCam1", 10);
                varParameter.dFrameRateCam2 = objINI.GetDouble(strSection, "dFrameRateCam2", 10);
                varParameter.dFrameRateCam3 = objINI.GetDouble(strSection, "dFrameRateCam3", 10);

                strSection = "LENS";
                varParameter.strLensA = objINI.GetString(strSection, "strLensA", "");
                varParameter.strLensB = objINI.GetString(strSection, "strLensB", "");
                varParameter.strLensC = objINI.GetString(strSection, "strLensC", "");

                varParameter.dFocusALensA = objINI.GetDouble(strSection, "dFocusALensA", 100);
                varParameter.dFocusBLensA = objINI.GetDouble(strSection, "dFocusBLensA", 100);
                varParameter.dFocusCLensA = objINI.GetDouble(strSection, "dFocusCLensA", 100);

                varParameter.dFocusALensB = objINI.GetDouble(strSection, "dFocusALensB", 100);
                varParameter.dFocusBLensB = objINI.GetDouble(strSection, "dFocusBLensB", 100);
                varParameter.dFocusCLensB = objINI.GetDouble(strSection, "dFocusCLensB", 100);

                varParameter.dFocusALensC = objINI.GetDouble(strSection, "dFocusALensC", 100);
                varParameter.dFocusBLensC = objINI.GetDouble(strSection, "dFocusBLensC", 100);
                varParameter.dFocusCLensC = objINI.GetDouble(strSection, "dFocusCLensC", 100);

                strSection = "SERIALPORT";
                varParameter.strSerialPortName = objINI.GetString(strSection, "strSerialPortName", "COM1");
                varParameter.iSerialPortBaudRate = objINI.GetInt32(strSection, "iSerialPortBaudRate", 1);

                strSection = "IMAGE";
                varParameter.strImagePath = objINI.GetString(strSection, "strImagePath", "C:\\HiveLensCtrl");

                bReturn = true;

            } while (false);

            return bReturn;
        }

        public bool SaveSystemParameter(CSystemParameter objSystemParameter)
        {
            bool bReturn = false;

            do
            {
                string strPath = string.Format(@"{0}\{1}", m_strCurrentPath, CDefine.DEF_CONFIG_INI);
                ClassINI objINI = new ClassINI(strPath);

                var varParameter = objSystemParameter;

                string strSection = "CAMERA";
                objINI.WriteValue(strSection, "strDeviceSerialCam1", varParameter.strDeviceSerialCam1);
                objINI.WriteValue(strSection, "strDeviceSerialCam2", varParameter.strDeviceSerialCam2);
                objINI.WriteValue(strSection, "strDeviceSerialCam3", varParameter.strDeviceSerialCam3);

                objINI.WriteValue(strSection, "dGainCam1", varParameter.dGainCam1);
                objINI.WriteValue(strSection, "dGainCam2", varParameter.dGainCam2);
                objINI.WriteValue(strSection, "dGainCam3", varParameter.dGainCam3);

                objINI.WriteValue(strSection, "dExposureTimeCam1", varParameter.dExposureTimeCam1);
                objINI.WriteValue(strSection, "dExposureTimeCam2", varParameter.dExposureTimeCam2);
                objINI.WriteValue(strSection, "dExposureTimeCam3", varParameter.dExposureTimeCam3);

                objINI.WriteValue(strSection, "dFrameRateCam1", varParameter.dFrameRateCam1);
                objINI.WriteValue(strSection, "dFrameRateCam2", varParameter.dFrameRateCam2);
                objINI.WriteValue(strSection, "dFrameRateCam3", varParameter.dFrameRateCam3);

                strSection = "LENS";
                objINI.WriteValue(strSection, "strLensA", varParameter.strLensA);
                objINI.WriteValue(strSection, "strLensB", varParameter.strLensB);
                objINI.WriteValue(strSection, "strLensC", varParameter.strLensC);

                objINI.WriteValue(strSection, "dFocusALensA", varParameter.dFocusALensA);
                objINI.WriteValue(strSection, "dFocusBLensA", varParameter.dFocusBLensA);
                objINI.WriteValue(strSection, "dFocusCLensA", varParameter.dFocusCLensA);

                objINI.WriteValue(strSection, "dFocusALensB", varParameter.dFocusALensB);
                objINI.WriteValue(strSection, "dFocusBLensB", varParameter.dFocusBLensB);
                objINI.WriteValue(strSection, "dFocusCLensB", varParameter.dFocusCLensB);

                objINI.WriteValue(strSection, "dFocusALensC", varParameter.dFocusALensC);
                objINI.WriteValue(strSection, "dFocusBLensC", varParameter.dFocusBLensC);
                objINI.WriteValue(strSection, "dFocusCLensC", varParameter.dFocusCLensC);

                strSection = "SERIALPORT";
                objINI.WriteValue(strSection, "strSerialPortName", varParameter.strSerialPortName);
                objINI.WriteValue(strSection, "iSerialPortBaudRate", varParameter.iSerialPortBaudRate);

                strSection = "IMAGE";
                objINI.WriteValue(strSection, "strImagePath", varParameter.strImagePath);

            } while (false);

            return bReturn;
        }

        public string GetCurrentPath()
        {
            return m_strCurrentPath;
        }

        public CSystemParameter GetSystemParameter()
        {
            LoadSystemParameter();
            return m_objSystemParameter;
        }


    }
}
