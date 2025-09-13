using System;
using System.Windows.Forms;
using Library.App.Domain;

namespace Library.App
{
    public partial class UserEditForm : Form
    {
        public string NameValue => txtName.Text;
        public string TypeValue => cmbType.SelectedItem as string;

        public UserEditForm(Person p = null)
        {
            InitializeComponent();

            if (p is Student) cmbType.SelectedIndex = 0;
            else if (p is Teacher) cmbType.SelectedIndex = 1;
            else cmbType.SelectedIndex = 0;

            if (p != null) txtName.Text = p.Name;
        }

       
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(TypeValue))
                {
                    MessageBox.Show("Debes ingresar un nombre y seleccionar un tipo.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    e.Cancel = true; 
                }
            }

            base.OnFormClosing(e);
        }
    }
}