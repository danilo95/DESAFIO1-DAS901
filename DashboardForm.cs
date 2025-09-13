using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Library.App.Services;

namespace Library.App
{
    public partial class DashboardForm : Form
    {
        private readonly LibraryService _svc;

        public DashboardForm(LibraryService svc)
        {
            InitializeComponent();
            _svc = svc;
            Text = "Dashboard";
            LoadCharts();
        }

        private void LoadCharts()
        {
            chartBooks.Series.Clear();
            var s1 = new Series("Préstamos") { ChartType = SeriesChartType.Column };
            foreach (var t in _svc.TopBorrowedBooks(10))
                s1.Points.AddXY(t.Item1.Title, t.Item2);
            chartBooks.Series.Add(s1);

            chartUsers.Series.Clear();
            var s2 = new Series("Préstamos") { ChartType = SeriesChartType.Bar };
            foreach (var t in _svc.MostActiveUsers(10))
                s2.Points.AddXY(t.Item1.Name, t.Item2);
            chartUsers.Series.Add(s2);
        }
    }
}
