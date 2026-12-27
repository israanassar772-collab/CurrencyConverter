using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class FavoritesControl : UserControl
    {
        public FavoritesControl()
        {
            InitializeComponent();

            btnUse.Click += btnUse_Click;
            btnRemove.Click += btnRemove_Click;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;

            RefreshGrid();
        }

        // يعبّي الجدول من FavoritesStore (قائمة الأزواج Tuple)
        private void RefreshGrid()
        {
            dgvFavorites.Rows.Clear();

            foreach (Tuple<string, string> pair in FavoritesStore.Items)
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);

            if (FavoritesStore.Items.Count == 0)
                lblInfo.Text = "لا توجد أزواج مفضلة بعد (أضيفيها من شاشة التحويل)";
            else
                lblInfo.Text = "عدد الأزواج: " + FavoritesStore.Items.Count;
        }

        // يفتح شاشة التحويل بالزوج اللي بالصف المحدد
        private void UsePair(int index)
        {
            if (index < 0 || index >= FavoritesStore.Items.Count) return;

            Tuple<string, string> pair = FavoritesStore.Items[index];
            MainForm main = FindForm() as MainForm;
            if (main != null)
                main.OpenConvert(pair.Item1, pair.Item2);
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("اختاري زوجاً من الجدول أولاً");
                return;
            }
            UsePair(dgvFavorites.CurrentRow.Index);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("اختاري زوجاً من الجدول أولاً");
                return;
            }
            FavoritesStore.RemoveAt(dgvFavorites.CurrentRow.Index);
            RefreshGrid();
        }

        // دبل كليك على صف = استخدام الزوج (RowIndex = -1 يعني العنوان فنتجاهله)
        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UsePair(e.RowIndex);
        }
    }
}
