namespace HiveDI_WPF
{
    public enum TypeOfMessage
    {
        Success = 0,
        Warning,
        Error,
    }

    public static class LoadingScreen
    {
        static CWindowLoading m_WindowLoading = null;

        static private string m_strProgramName = "HiveVision";

        public static void ShowSplashScreen()
        {
            if (null == m_WindowLoading)
            {
                m_WindowLoading = new CWindowLoading(m_strProgramName);
                m_WindowLoading.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
                m_WindowLoading.ShowSplashScreen();
            }
        }

        public static void CloseSplashScreen()
        {
            if (m_WindowLoading != null)
            {
                m_WindowLoading.CloseSplashScreen();
                m_WindowLoading = null;
            }
        }

        public static void UpdateStatusText(string Text)
        {
            if (m_WindowLoading != null)
                m_WindowLoading.UpdateStatusText(Text);
        }

        public static void UpdateStatusTextWithStatus(string Text, TypeOfMessage tom)
        {
            if (m_WindowLoading != null)
                m_WindowLoading.UpdateStatusTextWithStatus(Text, tom);
        }

        public static void SetValue(int value)
        {
            if (m_WindowLoading != null)
                m_WindowLoading.Set_Value(value);
        }
    }
}
