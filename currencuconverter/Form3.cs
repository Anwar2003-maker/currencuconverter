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
    public partial class Form3: Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnShowRates_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Currency", "العملة");
            dataGridView1.Columns.Add("Rate", "سعر الصرف");

            try
            {
                string path = System.IO.Path.Combine(
     Application.StartupPath,
     "History",
     dtpRatesDate.Value.ToString("yyyy-MM-dd",
     System.Globalization.CultureInfo.InvariantCulture) + ".json");

                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("لا توجد أسعار لهذا التاريخ");
                    return;
                }

                string json = System.IO.File.ReadAllText(path);

                var data = Newtonsoft.Json.Linq.JObject.Parse(json);

                var rates = (data["rates"] ?? data).ToObject<System.Collections.Generic.Dictionary<string, double>>();
                foreach (var rate in rates)
                {
                    dataGridView1.Rows.Add(rate.Key, rate.Value.ToString("F2"));
                }
            }
            catch
            {
                MessageBox.Show("خطأ في قراءة أسعار العملات");
            }
        }
    }
}
