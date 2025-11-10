using System;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;

namespace HiveDI_WPF
{
    public class CDeviceSerialPort
    {
        public SerialPort m_objSerialPort;
        private StringBuilder receiveBuffer = new StringBuilder();

        public CDeviceSerialPort()
        {

        }

        public bool Initialize()
        {
            var pDocument = CDocument.getDocument;
            bool bReturn = false;

            do
            {
                m_objSerialPort = new SerialPort(pDocument.m_objConfig.GetSystemParameter().strSerialPortName, pDocument.m_objConfig.GetSystemParameter().iSerialPortBaudRate);
                //m_objSerialPort.PortName = pDocument.m_objConfig.GetSystemParameter().strSerialPortName;
                //m_objSerialPort.BaudRate = pDocument.m_objConfig.GetSystemParameter().iSerialPortBaudRate;
                //m_objSerialPort.DataBits = 8;
                //m_objSerialPort.Parity = Parity.None;

                m_objSerialPort.DataReceived += SerialPort_DataReceived;

                OpenPort();

                bReturn = true;
            } while (false);

            return bReturn;
        }

        public bool OpenPort()
        {
            bool bReturn = false;
            do
            {
                try
                {
                    m_objSerialPort.Open();
                    if (!m_objSerialPort.IsOpen)
                        break;

                    bReturn = true;
                }
                catch (Exception ex) { }
            } while (false);

            return bReturn;
        }

        public bool ClosePort()
        {
            bool bReturn = false;
            do
            {
                if (m_objSerialPort.IsOpen)
                    m_objSerialPort.Close();

                bReturn = true;
            } while (false);

            return bReturn;
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            var pDocument = CDocument.getDocument;
            var pWindowMain = CWindowMain.GetInstance();
            var pColor = new CDefineColor();

            string incoming = m_objSerialPort.ReadExisting();
            receiveBuffer.Append(incoming);

            string data = receiveBuffer.ToString();

            int index;
            while ((index = data.IndexOf('\r')) != -1)
            {
                string completeMsg = data.Substring(0, index).Trim();

                if ("0001" == completeMsg)
                {
                    if (0 >= pWindowMain.tbBarcode.Text.Length)
                    {
                        pDocument.SetSave(CDefine.enumSave.TRUE);


                        // 이미 CFormPopUp이 열려있으면 Enter 키 입력
                        //var openedPopUp = Application.Windows.OfType<CFormPopUp>().FirstOrDefault();
                        //if (openedPopUp != null)
                        //{
                        //    // 방법 1: DialogResult로 닫기
                        //    openedPopUp.DialogResult = DialogResult.OK;

                        //    // 방법 2: 실제 Enter 키 입력 시뮬레이션
                        //    // SendKeys.Send("{ENTER}");

                        //    return; // 새 팝업 안 띄움
                        //}

                        // 팝업이 없으면 새로 띄움
                        var objPopUp = new CWindowPopUp();
                        objPopUp.SetPopUp(CDefine.enumDialog.WARNING, "바코드를 찍어주세요.");
                        objPopUp.ShowDialog();
                        pDocument.SetSave(CDefine.enumSave.FALSE);
                    }
                    else
                    {
                        if (CDefine.enumCamMode.LIVE_MODE_ON == pDocument.GetCameMode())
                        {
                            pDocument.m_objProcessMain._cameraManager.SnapShotAllCam(pWindowMain.tbBarcode.Text);
                        }
                        else
                        {
                            pDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_ON);
                        }
                    }
                }
                else if ("0010" == completeMsg)
                {
                    pDocument.SetFocusType(CDefine.enumFocusType.FOCUS_A);
                    pWindowMain.BtnFocusA.Background = pColor.COLOR_ACTIVATE;
                    pWindowMain.BtnFocusB.Background = pColor.COLOR_UNACTIVATE;
                    pWindowMain.BtnFocusC.Background = pColor.COLOR_UNACTIVATE;
                }
                else if ("0100" == completeMsg)
                {
                    pDocument.SetFocusType(CDefine.enumFocusType.FOCUS_B);
                    pWindowMain.BtnFocusA.Background = pColor.COLOR_UNACTIVATE;
                    pWindowMain.BtnFocusB.Background = pColor.COLOR_ACTIVATE;
                    pWindowMain.BtnFocusC.Background = pColor.COLOR_UNACTIVATE;
                }
                else if ("1000" == completeMsg)
                {
                    pDocument.SetFocusType(CDefine.enumFocusType.FOCUS_C);
                    pWindowMain.BtnFocusA.Background = pColor.COLOR_UNACTIVATE;
                    pWindowMain.BtnFocusB.Background = pColor.COLOR_UNACTIVATE;
                    pWindowMain.BtnFocusC.Background = pColor.COLOR_ACTIVATE;
                }

                data = data.Substring(index + 1);
            }

            receiveBuffer.Clear();
            receiveBuffer.Append(data);

            Thread.Sleep(500);
        }

        public bool IsConnect()
        {
            bool bReturn = false;
            do
            {
                if (true == m_objSerialPort.IsOpen)
                    bReturn = true;

            } while (false);

            return bReturn;
        }
    }
}
