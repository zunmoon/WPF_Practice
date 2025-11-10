using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HiveDI_WPF
{
    public class CProcessManager
    {
        private Thread m_threadMonitorTrigger;
        private Thread m_threadMonitorFocus;

        private CDefine.enumFocusType ePostFocusType = CDefine.enumFocusType.FOCUS_FINAL;

        public CProcessManager()
        {

        }

        public bool Initialize()
        {
            bool bReturn = false;

            do
            {
                m_threadMonitorTrigger = new Thread(ThreadCheckTrigger);
                m_threadMonitorTrigger.IsBackground = true;
                m_threadMonitorTrigger.Start();

                m_threadMonitorFocus = new Thread(ThreadCheckFocus);
                m_threadMonitorFocus.IsBackground = true;
                m_threadMonitorFocus.Start();

                bReturn = true;
            } while (false);

            return bReturn;
        }


        private void ThreadCheckTrigger()
        {
            var pDocument = CDocument.getDocument;

            while (true)
            {
                if (CDefine.enumCamMode.TRIGGER_MODE_ON == pDocument.GetCameMode())
                {
                    StartTrigger();
                }
                else if (CDefine.enumCamMode.LIVE_MODE_ON == pDocument.GetCameMode())
                {
                    StartLive();
                }
                else if (CDefine.enumCamMode.LIVE_MODE_OFF == pDocument.GetCameMode())
                {
                    StopLive();
                }

                Thread.Sleep(10);
            }
        }

        private void ThreadCheckFocus()
        {
            var pDocument = CDocument.getDocument;
            while (true)
            {
                if (CDefine.enumFocusType.FOCUS_A == pDocument.GetFocusType())
                {
                    SetFocusType(CDefine.enumFocusType.FOCUS_A);
                }
                else if (CDefine.enumFocusType.FOCUS_B == pDocument.GetFocusType())
                {
                    SetFocusType(CDefine.enumFocusType.FOCUS_B);
                }
                else if (CDefine.enumFocusType.FOCUS_C == pDocument.GetFocusType())
                {
                    SetFocusType(CDefine.enumFocusType.FOCUS_C);
                }
            }
        }

        public void StartTrigger()
        {
            var pDocument = CDocument.getDocument;
            var pWindowMain = CWindowMain.GetInstance();

            pDocument.m_objProcessMain._cameraManager.SetMode(CDefine.enumMode.TRIGGER);


            pDocument.m_objProcessMain._cameraManager.SetAllGain();
            pDocument.m_objProcessMain._cameraManager.SetAllExposureTime();
            pDocument.m_objProcessMain._cameraManager.SetAllFrameRate();

            pDocument.m_objProcessMain._cameraManager.StartAllGrab();

            Thread.Sleep(500);

            pDocument.m_objProcessMain._cameraManager.SWTrigger();

            Thread.Sleep(500);   //바로 Stop 하니까 Grab 안됨..

            pDocument.SetCamMode(CDefine.enumCamMode.TRIGGER_MODE_OFF);
            pDocument.m_objProcessMain._cameraManager.StopAllGrab();

            if (CDefine.enumSave.TRUE == pDocument.GetSave())
            {
                if (pWindowMain.tbBarcode.Text.Length > 0)
                {
                    SnapShotCam(pWindowMain.tbBarcode.Text);
                }
                else
                {
                    var objPopUp = new CWindowPopUp();
                    objPopUp.SetPopUp(CDefine.enumDialog.WARNING, "바코드를 찍어주세요.");
                    objPopUp.ShowDialog();
                }
                pDocument.SetSave(CDefine.enumSave.FALSE);
            }

        }

        private void StartLive()
        {
            var pDocument = CDocument.getDocument;

            pDocument.m_objProcessMain._cameraManager.SetAllGain();
            pDocument.m_objProcessMain._cameraManager.SetAllExposureTime();
            pDocument.m_objProcessMain._cameraManager.SetAllFrameRate();

            pDocument.m_objProcessMain._cameraManager.SetMode(CDefine.enumMode.LIVE);
            pDocument.m_objProcessMain._cameraManager.StartAllGrab();
        }

        private void StopLive()
        {
            var pDocument = CDocument.getDocument;


            pDocument.m_objProcessMain._cameraManager.StopAllGrab();
        }

        private void SnapShotCam(string strBarcode)
        {
            var pDocument = CDocument.getDocument;

            pDocument.m_objProcessMain._cameraManager.SnapShotAllCam(strBarcode);
        }

        private void SetFocusType(CDefine.enumFocusType type)
        {
            if (type == ePostFocusType)
                return;

            var pDocument = CDocument.getDocument;

            ushort position = 0;

            if (CDefine.enumFocusType.FOCUS_A == type)
                position = (ushort)pDocument.m_objConfig.GetSystemParameter().dFocusALensA;


            pDocument.m_objProcessMain._lensManager.FocusMove(type);

            ePostFocusType = type;
        }
    }
}
