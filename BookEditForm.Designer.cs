namespace Library.App
{
    partial class BookEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.NumericUpDown numStock;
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
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.numYear.Minimum = 1800;
            this.numYear.Maximum = 3000;
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.numStock.Minimum = 0;
            this.numStock.Maximum = 100000;
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            // 
            // table
            // 
            this.table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table.ColumnCount = 2;
            this.table.RowCount = 6;
            this.table.Padding = new System.Windows.Forms.Padding(8);
            this.Controls.Add(this.table);
            // layout helper
            void add(string label, System.Windows.Forms.Control c, int row)
            {
                var lbl = new System.Windows.Forms.Label();
                lbl.Text = label; lbl.AutoSize = true;
                this.table.Controls.Add(lbl, 0, row);
                this.table.Controls.Add(c, 1, row);
            }
            add("Título:", this.txtTitle, 0);
            add("Autor:", this.txtAuthor, 1);
            add("ISBN:", this.txtIsbn, 2);
            add("Año:", this.numYear, 3);
            add("Stock:", this.numStock, 4);
            var flow = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft };
            this.btnOk.Text = "Aceptar"; this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCancel.Text = "Cancelar"; this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            flow.Controls.Add(this.btnOk); flow.Controls.Add(this.btnCancel);
            this.table.Controls.Add(flow, 0, 5);
            this.table.SetColumnSpan(flow, 2);

            // 
            // BookEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 250);
            this.Name = "BookEditForm";

            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
        }
    }
}
