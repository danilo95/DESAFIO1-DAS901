using System;
using System.Windows.Forms;
using Library.App.Domain;

namespace Library.App
{
    public partial class BookEditForm : Form
    {
        public string TitleValue => txtTitle.Text;
        public string AuthorValue => txtAuthor.Text;
        public string IsbnValue => txtIsbn.Text;
        public int YearValue => (int)numYear.Value;
        public int StockValue => (int)numStock.Value;

        public BookEditForm(Book b = null)
        {
            InitializeComponent();

            if (b != null)
            {
                txtTitle.Text = b.Title;
                txtAuthor.Text = b.Author;
                txtIsbn.Text = b.Isbn;
                numYear.Value = b.Year;
                numStock.Value = b.Stock;
            }
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                    string.IsNullOrWhiteSpace(txtIsbn.Text) ||
                    numYear.Value <= 0 ||
                    numStock.Value < 0)
                {
                    MessageBox.Show("Todos los campos son obligatorios y deben ser válidos.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    e.Cancel = true; 
                }
            }

            base.OnFormClosing(e);
        }
    }
}