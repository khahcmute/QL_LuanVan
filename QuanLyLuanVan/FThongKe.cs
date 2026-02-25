using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyLuanVan
{
    public partial class FThongKe : Form
    {
        GiangVienDao gvd = new GiangVienDao();
        GiangVien gv;
        Form fcon;
        public FThongKe(GiangVien gv)
        {
            InitializeComponent();
            this.gv = gv;
            DrawScoreChart();
        }

        private void DrawScoreChart()
        {
            List<Tuple<int, float>> scores = gvd.SoLuongDiem(gv);

            Panel chartPanel = new Panel();
            chartPanel.Size = new Size(990, 550);

            Chart chart = new Chart();
            chart.Size = chartPanel.Size;
            chart.Location = new Point(0, 0);

            ChartArea chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);

            Series series = new Series();
            series.ChartType = SeriesChartType.Column;

            foreach (var score in scores)
            {
                int point = score.Item1;
                float studentCount = score.Item2;

                DataPoint dataPoint = new DataPoint();
                dataPoint.XValue = point;
                dataPoint.YValues = new double[] { studentCount };

                series.Points.Add(dataPoint);
            }

            chart.Series.Add(series);

            chartArea.AxisX.Title = "Số điểm";
            chartArea.AxisY.Title = "Số lượng học sinh";

            chartPanel.Controls.Add(chart);
            flpThongKe.Controls.Add(chartPanel);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Control.OpenChildForm(ref fcon, new FChoDiem(gv), pnlBody);
        }
    }
}