namespace HiveDI_WPF
{
    public class CDefine
    {
        public const string DEF_CONFIG_INI = "Congif.ini";
        public const string DEF_IMAGE_INI = "Image.ini";

        public enum enumFocusType
        {
            FOCUS_A = 0, FOCUS_B, FOCUS_C, FOCUS_FINAL
        };

        public enum enumCamMode
        {
            LIVE_MODE_OFF = 0, LIVE_MODE_ON, TRIGGER_MODE_READY, TRIGGER_MODE_OFF, TRIGGER_MODE_ON
        };

        public enum enumMode
        {
            LIVE = 0, TRIGGER = 1
        }

        public enum enumSave
        {
            TRUE = 0, FALSE
        };

        public enum enumDialog
        {
            QUESTION = 0, WARNING, ERROR, SUCCESS
        };

        public const string DEF_WAIT_PROGRAM = "Wait";

    }
}
