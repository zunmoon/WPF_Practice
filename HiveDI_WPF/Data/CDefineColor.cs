using System.Windows.Controls;
using System.Windows.Media;

namespace HiveDI_WPF
{
    public class CDefineColor
    {
        public SolidColorBrush COLOR_ACTIVATE = new SolidColorBrush(Color.FromRgb(0, 84, 255));
        public SolidColorBrush COLOR_UNACTIVATE = new SolidColorBrush(Color.FromRgb(70, 70, 70));
        public SolidColorBrush COLOR_WHITE = new SolidColorBrush(Color.FromRgb(255, 255, 255));

        public void SetControlColor(Control objControl, SolidColorBrush objForeColor, SolidColorBrush objBackColor)
        {
            if (objControl.Foreground != objForeColor)
            {
                objControl.Foreground = objForeColor;
            }
            if (objControl.Background != objBackColor)
            {
                objControl.Background = objBackColor;
            }
        }
    }
}