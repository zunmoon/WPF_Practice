using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveDI_WPF
{
    public class CDeviceLensManager
    {
        public CDeviceLens[] m_objLens = new CDeviceLens[3];
        public static CDeviceLensManager _instance;

        public bool Initialize()
        {
            var pDocument = CDocument.getDocument;
            bool bReturn = false;

            do
            {
                for (int iLensCount = 0; iLensCount < pDocument.m_objLensSerial.Count; iLensCount++)
                {
                    if (pDocument.m_objConfig.GetSystemParameter().strLensA == pDocument.m_objLensSerial[iLensCount])
                    {
                        var lens = new CDeviceLens(0);
                        lens.Initialize();
                        m_objLens[0] = lens;
                    }
                    else if (pDocument.m_objConfig.GetSystemParameter().strLensB == pDocument.m_objLensSerial[iLensCount])
                    {
                        var lens = new CDeviceLens(1); //일단.
                        lens.Initialize();
                        m_objLens[1] = lens;
                    }
                    else if (pDocument.m_objConfig.GetSystemParameter().strLensC == pDocument.m_objLensSerial[iLensCount])
                    {
                        var lens = new CDeviceLens(2);
                        lens.Initialize();
                        m_objLens[2] = lens;
                    }
                }

                bReturn = true;
            } while (false);

            _instance = this;

            return bReturn;
        }

        public static CDeviceLensManager GetInstance()
        {
            return _instance;
        }

        public CDeviceLens GetDevice(int deviceNum)
        {
            return m_objLens[deviceNum];
        }

        public void FocusMove(CDefine.enumFocusType type)
        {
            var pDocument = CDocument.getDocument;

            if (null != m_objLens[0] && pDocument.GetWindowFrame() != null)
                pDocument.GetWindowFrame().ShowWaitMessage(true, "Focus Changing");

            if (m_objLens[0] != null)
                m_objLens[0].SetFocus(type);

            if (m_objLens[2] != null)
                m_objLens[2].SetFocus(type);

            if (m_objLens[1] != null)
                m_objLens[1].SetFocus(type);

            if (null != m_objLens[0] && pDocument.GetWindowFrame() != null)
                pDocument.GetWindowFrame().ShowWaitMessage(false);
        }
    }
}
