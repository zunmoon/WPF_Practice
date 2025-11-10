using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USBLensCtrlLibrary;

namespace HiveDI_WPF
{
    public class CDeviceLens
    {
        private int m_iDeviceNum;
        public USBLensCtrl m_objLensCtrl;
        private bool m_bIsConnect = false;

        public CDeviceLens(int deviceNum)
        {
            m_iDeviceNum = deviceNum;
        }

        public bool Initialize()
        {
            bool bReturn = false;
            var pDocument = CDocument.getDocument;

            do
            {
                m_objLensCtrl = new USBLensCtrl();

                if (false == m_objLensCtrl.Connect((uint)m_iDeviceNum, out string msg))
                    break;

                m_bIsConnect = true;
                bReturn = true;
                m_objLensCtrl.Disconnect(out string message);
            } while (false);

            return bReturn;
        }

        public bool SetFocus(CDefine.enumFocusType type)
        {
            var pDocument = CDocument.getDocument;
            bool bReturn = false;
            do
            {
                ushort position = 0;


                if (0 == m_iDeviceNum)
                {
                    if (CDefine.enumFocusType.FOCUS_A == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusALensA;
                    else if (CDefine.enumFocusType.FOCUS_B == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusBLensA;
                    else if (CDefine.enumFocusType.FOCUS_C == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusCLensA;
                }
                else if (1 == m_iDeviceNum)
                {
                    if (CDefine.enumFocusType.FOCUS_A == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusALensB;
                    else if (CDefine.enumFocusType.FOCUS_B == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusBLensB;
                    else if (CDefine.enumFocusType.FOCUS_C == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusCLensB;
                }
                else if (2 == m_iDeviceNum)
                {
                    if (CDefine.enumFocusType.FOCUS_A == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusALensC;
                    else if (CDefine.enumFocusType.FOCUS_B == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusBLensC;
                    else if (CDefine.enumFocusType.FOCUS_C == type)
                        position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusCLensC;
                }
                //pDeviceLensManager.m_objLens[m_iDeviceNum].m_objLensCtrl.withFocus = true;
                //pDeviceLensManager.m_objLens[m_iDeviceNum].m_objLensCtrl.SetFocusPosition(position);
                if (false == m_objLensCtrl.Connect((uint)m_iDeviceNum, out string msg))
                    break;

                m_objLensCtrl.SetFocusPosition(position);

                m_objLensCtrl.Disconnect(out string message);

                bReturn = true;
            } while (false);

            return bReturn;
        }

        public bool IsConnect()
        {
            return m_bIsConnect;
        }

    }
}
