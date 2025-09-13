using System;
using System.Windows.Forms;
using Library.App.Services;
using Library.App.Domain;

namespace Library.App
{
    public partial class UsersForm : Form
    {
        private readonly LibraryService _svc;

        public UsersForm(LibraryService svc)
        {
            InitializeComponent();
            _svc = svc;
            Text = "Usuarios";

            LoadData();
            btnNew.Click += (s, e) => OnNew();
            btnEdit.Click += (s, e) => OnEdit();
            btnDelete.Click += (s, e) => OnDelete();
        }

        private void LoadData()
        {
            _bs.DataSource = _svc.Users;
            grid.DataSource = _bs;
        }

        private void OnNew()
        {
            var f = new UserEditForm();
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                Person u = f.TypeValue == "Estudiante" ? (Person)new Student(f.NameValue) : new Teacher(f.NameValue);
                _svc.Users.Add(u);
                LoadData();
            }
        }

        private void OnEdit()
        {
            if (grid.CurrentRow?.DataBoundItem is Person p)
            {
                var f = new UserEditForm(p);
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    p.Name = f.NameValue;
                    LoadData();
                }
            }
        }

        private void OnDelete()
        {
            if (grid.CurrentRow?.DataBoundItem is Person p)
            {
                _svc.Users.Remove(p);
                LoadData();
            }
        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
