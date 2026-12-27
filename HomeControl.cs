using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    // الصفحة الرئيسية (الترحيبية)
    public class HomeControl : UserControl
    {
        public HomeControl()
        {
            this.Padding = new Padding(30, 30, 30, 0);

            Label hint = MakeLabel("اختر إحدى الوظائف من القائمة الجانبية", 11F, FontStyle.Regular, Color.DimGray);
            Label description = MakeLabel("إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً", 11F, FontStyle.Regular, Color.DimGray);
            Label welcome = MakeLabel("مرحباً بك في نظام تحويل العملات", 16F, FontStyle.Bold, Color.Black);
            Label title = MakeLabel("نظام تحويل العملات", 24F, FontStyle.Bold, Color.DarkGoldenrod);

            // آخر عنصر بنضيفه بيطلع فوق (لأن كلهم Dock = Top)
            this.Controls.Add(hint);
            this.Controls.Add(description);
            this.Controls.Add(welcome);
            this.Controls.Add(title);
        }

        private static Label MakeLabel(string text, float size, FontStyle style, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Tahoma", size, style);
            label.ForeColor = color;
            label.AutoSize = false;
            label.Dock = DockStyle.Top;
            label.Height = (int)(size * 3.2f);
            return label;
        }
    }
}
