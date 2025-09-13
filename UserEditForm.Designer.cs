namespace Library.App
{
    partial class UserEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table.ColumnCount = 2;
            this.table.RowCount = 3;
            this.table.Padding = new System.Windows.Forms.Padding(8);
            this.Controls.Add(this.table);

            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Items.AddRange(new object[] { "Estudiante", "Profesor" });

            // helper
            void add(string label, System.Windows.Forms.Control c, int row)
            {
                var lbl = new System.Windows.Forms.Label();
                lbl.Text = label; lbl.AutoSize = true;
                this.table.Controls.Add(lbl, 0, row);
                this.table.Controls.Add(c, 1, row);
            }
            add("Nombre:", this.txtName, 0);
            add("Tipo:", this.cmbType, 1);

            var flow = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft };
            this.btnOk.Text = "Aceptar"; this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCancel.Text = "Cancelar"; this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            flow.Controls.Add(this.btnOk); flow.Controls.Add(this.btnCancel);
            this.table.Controls.Add(flow, 0, 2);
            this.table.SetColumnSpan(flow, 2);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 160);
            this.Name = "UserEditForm";
        }
    }
}
