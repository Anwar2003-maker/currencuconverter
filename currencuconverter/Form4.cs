using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace currencuconverter
{
    public partial class Form4: Form
    {
        public static System.Collections.Generic.List<
    System.Tuple<string, string>> favorites =
    new System.Collections.Generic.List<
    System.Tuple<string, string>>();
        public System.Tuple<string, string> SelectedPair;
        public Form4()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("From", "من عملة");
            dataGridView1.Columns.Add("To", "إلى عملة");

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Rows.Clear();

            foreach (var pair in favorites)
            {
                dataGridView1.Rows.Add(
                    pair.Item1, pair.Item2);
            }

        }

        private void btnDeleteFavorite_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج العملات");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            favorites.RemoveAt(index);
            dataGridView1.Rows.RemoveAt(index);

            MessageBox.Show("تم الحذف بنجاح");

        }

        private void btnUseFavorite_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج العملات");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            SelectedPair = favorites[index];

            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectedPair = favorites[e.RowIndex];
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
