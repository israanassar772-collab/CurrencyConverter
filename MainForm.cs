using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class MainForm : Form
    {
        private bool _menuCollapsed = false;
        private Button[] _menuButtons;
        private string[] _fullTexts;
        private readonly string[] _shortTexts = { "≡", "⌂", "≣", "⇄", "★", "↗", "⇦" };
        private Font _normalFont;
        private Font _iconFont;

        public MainForm()
        {
            InitializeComponent();
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // أزرار القائمة بنفس ترتيب _shortTexts
            _menuButtons = new Button[]
            {
                btnToggle, btnHome, btnRates, btnConvert, btnFavorites, btnChart, btnLogout
            };

            _fullTexts = new string[_menuButtons.Length];
            ToolTip tip = new ToolTip();
            for (int i = 0; i < _menuButtons.Length; i++)
            {
                _fullTexts[i] = _menuButtons[i].Text;
                tip.SetToolTip(_menuButtons[i], _fullTexts[i]);
            }

            _normalFont = btnHome.Font;
            _iconFont = new Font("Segoe UI Symbol", 14F);
        }

        // تعرض أي شاشة (UserControl) داخل البانل الأساسي
        public void ShowControl(UserControl control)
        {
            pnlContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(control);
        }

        // تفتح شاشة التحويل بزوج عملات جاهز (من المفضلة)
        public void OpenConvert(string from, string to)
        {
            ShowControl(new ConvertControl(from, to));
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowControl(new HomeControl());
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // طي القائمة وتوسيعها
        private void btnToggle_Click(object sender, EventArgs e)
        {
            _menuCollapsed = !_menuCollapsed;
            pnlMenu.Width = _menuCollapsed ? 60 : 200;

            for (int i = 0; i < _menuButtons.Length; i++)
            {
                _menuButtons[i].Text = _menuCollapsed ? _shortTexts[i] : _fullTexts[i];
                _menuButtons[i].Font = _menuCollapsed ? _iconFont : _normalFont;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowControl(new HomeControl());
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            ShowControl(new RatesControl());
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            ShowControl(new ConvertControl());
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            ShowControl(new FavoritesControl());
        }

        private void btnChart_Click(object sender, EventArgs e)
        {
            ShowControl(new ChartControl());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FavoritesStore.Clear();
            Application.Restart();
        }
    }
}
