using System.Windows.Forms;
using Library.App.Services;

namespace Library.App
{
    public partial class MainForm : Form
    {
        private readonly LibraryService _svc;

        public MainForm(LibraryService svc)
        {
            InitializeComponent();
            _svc = svc;
            Text = "Gestión de Biblioteca";

            btnBooks.Click += (s, e) => new BooksForm(_svc).ShowDialog(this);
            btnUsers.Click += (s, e) => new UsersForm(_svc).ShowDialog(this);
            btnLoans.Click += (s, e) => new LoansForm(_svc).ShowDialog(this);
            btnDash.Click  += (s, e) => new DashboardForm(_svc).ShowDialog(this);
        }
    }
}
