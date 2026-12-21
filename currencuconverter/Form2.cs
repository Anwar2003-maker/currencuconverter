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
    public partial class btnSwap: Form
    {
        public btnSwap()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            double amount;

            if (!double.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("ادخل مبلغ صحيح");
                return;
            }
            string from = cmbFrom.Text;
            string to = cmbTo.Text;
         
            if(from == "" || to == "")
{
                MessageBox.Show("اختر العملات");
                return;
            }
            try
            {
                string folder = System.IO.Path.Combine(Application.StartupPath, "History");

                string latestFile = System.IO.Directory.GetFiles(folder, "*.json")
                    .OrderByDescending(f => System.IO.Path.GetFileName(f))
                    .First();

                string json = System.IO.File.ReadAllText(latestFile);

                var data = Newtonsoft.Json.Linq.JObject.Parse(json);

                var rates = (data["rates"] ?? data).ToObject<Dictionary<string, double>>();

                if (!rates.ContainsKey(from) || !rates.ContainsKey(to))
                {
                    MessageBox.Show("العملة غير متوفرة");
                    return;
                }

                double result = amount / rates[from] * rates[to];

                lblResult.Text = result.ToString("F2");
            }
            catch
            {
                MessageBox.Show("خطأ في قراءة أسعار العملات");
            }
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string temp = cmbFrom.Text;
            cmbFrom.Text = cmbTo.Text;
            cmbTo.Text = temp;
            btnConvert.PerformClick();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();

            if (f.ShowDialog() == DialogResult.OK)
            {
                cmbFrom.Text = f.SelectedPair.Item1;
                cmbTo.Text = f.SelectedPair.Item2;

               
            }


        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedIndex == -1 ||
    cmbTo.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار العملتين");
                return;
            }

            var pair = System.Tuple.Create(
                cmbFrom.Text, cmbTo.Text);

            if (Form4.favorites.Contains(pair))
            {
                MessageBox.Show("الزوج موجود في المفضلة");
            }
            else
            {
                Form4.favorites.Add(pair);
                MessageBox.Show("تمت الإضافة للمفضلة بنجاح");
            }

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            Form5 f = new Form5();
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }
    }
}         

     
   

