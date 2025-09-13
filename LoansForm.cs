using System;
using System.Linq;
using System.Windows.Forms;
using Library.App.Services;
using Library.App.Domain;

namespace Library.App
{
    public partial class LoansForm : Form
    {
        private readonly LibraryService _svc;

        public LoansForm(LibraryService svc)
        {
            InitializeComponent();
            _svc = svc;
            Text = "Préstamos";
            LoadData();
            btnLoan.Click += (s, e) => OnLoan();
            btnReturn.Click += (s, e) => OnReturn();
        }

        private void LoadData()
        {
           
            cmbBooks.DataSource = _svc.Books.ToList();
            cmbUsers.DataSource = _svc.Users.ToList();

            
            var rows = _svc.Loans.Select(l => new
            {
                l.Id,
                Libro = _svc.Books.FirstOrDefault(b => b.Id == l.BookId)?.Title,
                Usuario = _svc.Users.FirstOrDefault(u => u.Id == l.UserId)?.Name,
                Fecha = l.LoanDate,
                Devuelto = l.ReturnDate?.ToString("g") ?? ""  
            }).ToList();

            _bs.DataSource = rows;
            grid.AutoGenerateColumns = true;
            grid.DataSource = _bs;

            
            if (grid.Columns["Id"] != null)
                grid.Columns["Id"].Visible = false;
        }

        private void OnLoan()
        {
            if (cmbBooks.SelectedItem is Book b && cmbUsers.SelectedItem is Person u)
            {
                var loan = _svc.CreateLoan(b.Id, u.Id);
                if (loan == null) MessageBox.Show("No hay stock o datos inválidos");
                LoadData();
            }
        }

        private void OnReturn()
        {
            if (grid.CurrentRow == null) return;

           
            var idObj = grid.CurrentRow.Cells["Id"].Value;
            if (idObj is Guid id)
            {
                if (!_svc.ReturnLoan(id))
                    MessageBox.Show("No se pudo devolver.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
            }
        }

        private void header_Paint(object sender, PaintEventArgs e)
        {

        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
