using System;
using System.Windows.Forms;
using Library.App.Services;
using Library.App.Domain;

namespace Library.App
{
    public partial class BooksForm : Form
    {
        private readonly LibraryService _svc;

        private Book SelectedBook()
        {
            return grid.CurrentRow?.DataBoundItem as Book;
        }


        private void UpdateButtons()
        {
            bool hasSelection = SelectedBook() != null;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private bool EnsureSelectionFor(string action)
        {
            if (SelectedBook() != null) return true;
            MessageBox.Show($"Selecciona un libro para {action}.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        public BooksForm(LibraryService svc)
        {
            InitializeComponent();
            _svc = svc;
            Text = "Libros";
            LoadData();
            btnNew.Click += (s, e) => OnNew();
            btnEdit.Click += (s, e) => OnEdit();
            btnDelete.Click += (s, e) => OnDelete();
            grid.SelectionChanged += (s, e) => UpdateButtons();
            UpdateButtons();
        }

        private void LoadData()
        {
            _bs.DataSource = _svc.Books;   
            grid.DataSource = _bs;
        }

        private void OnNew()
        {
            var f = new BookEditForm();


            if (f.ShowDialog(this) == DialogResult.OK)
            {


                var b = new Book(f.TitleValue, f.YearValue, f.StockValue, f.AuthorValue, f.IsbnValue);
                _svc.Books.Add(b);
                LoadData();
                _bs.ResetBindings(false);
            }
        }

        private void OnEdit()
        {
            if (!EnsureSelectionFor("editar")) return;

            if (grid.CurrentRow?.DataBoundItem is Book b)
            {
                var f = new BookEditForm(b);
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    b.Title = f.TitleValue;
                    b.Author = f.AuthorValue;
                    b.Isbn = f.IsbnValue;
                    b.Year = f.YearValue;
                    b.AddStock(f.StockValue - b.Stock);
                    LoadData();
                    _bs.ResetBindings(false);
                }
            }
        }

        private void OnDelete()
        {
            if (!EnsureSelectionFor("eliminar")) return;

            if (grid.CurrentRow?.DataBoundItem is Book b)
            {
                _svc.Books.Remove(b);
                LoadData();
                _bs.ResetBindings(false);
            }
        }
    }
}
