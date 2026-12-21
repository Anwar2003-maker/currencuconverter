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
    public partial class Form5: Form
    {
        public Form5()
        {
            InitializeComponent();
            dtpFrom.Value = new DateTime(2026, 12,1);
            dtpTo.Value = new DateTime(2026, 12,5);
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملة");
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("يرجى تحديد تاريخ صحيح");
                return;
            }

            string currency = cmbCurrency.Text;
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            chartHistory.Series.Clear();
            chartHistory.Series.Add(currency);

            chartHistory.Series[currency].ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            var prices = new System.Collections.Generic.List<double>();

            for (DateTime day = from; day <= to; day = day.AddDays(1))
            {
                string path = System.IO.Path.Combine(
                    Application.StartupPath,
                    "History",
                    day.ToString("yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture) + ".json");

                if (!System.IO.File.Exists(path))
                    continue;

                string json = System.IO.File.ReadAllText(path);

                var data = Newtonsoft.Json.Linq.JObject.Parse(json);
                var rates = (data["rates"] ?? data).ToObject<System.Collections.Generic.Dictionary<string, double>>();

                if (rates != null && rates.ContainsKey(currency))
                {
                    double price = rates[currency];
                    prices.Add(price);

                    chartHistory.Series[currency].Points.AddXY(
                        day.ToString("dd/MM",
                        System.Globalization.CultureInfo.InvariantCulture), price);
                }
            }

            if (prices.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لهذه الفترة");
                return;
            }
            double max = System.Linq.Enumerable.Max(prices);
            double min = System.Linq.Enumerable.Min(prices);
            double avg = System.Linq.Enumerable.Average(prices);
            lblMax.Text = "أعلى سعر: " + max.ToString("F2");
            lblMin.Text = "أدنى سعر: " + min.ToString("F2");
            lblAvg.Text = "متوسط السعر: " + avg.ToString("F2");
            lblDays.Text = "عدد الأيام: " + prices.Count.ToString();


        }
    }
}
