using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveDI_WPF
{
    public class CProcessMain
    {
        public CDeviceCameraManager _cameraManager;
        public CDeviceSerialPort _serialPort;
        public CDeviceLensManager _lensManager;
        public CProcessManager _processManager;
        public CProcessMain()
        {

        }

        public bool Initialize()
        {
            var pDocument = CDocument.getDocument;

            bool bReturn = false;

            do
            {
                _cameraManager = new CDeviceCameraManager();
                if (false == _cameraManager.Initialize())
                    break;

                _serialPort = new CDeviceSerialPort();
                if (false == _serialPort.Initialize())
                    break;

                _lensManager = new CDeviceLensManager();
                if (false == _lensManager.Initialize())
                    break;

                _processManager = new CProcessManager();
                if (false == _processManager.Initialize())
                    break;



                bReturn = true;
            } while (false);

            return bReturn;
        }

        public void Deinitialize()
        {
            _cameraManager.Deinitialize();
            _serialPort.ClosePort();
        }
    }
}
