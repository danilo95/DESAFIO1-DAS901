namespace Library.App
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnLoans;
        private System.Windows.Forms.Button btnDash;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnLoans = new System.Windows.Forms.Button();
            this.btnDash = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBooks
            // 
            this.btnBooks.Location = new System.Drawing.Point(32, 27);
            this.btnBooks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(213, 49);
            this.btnBooks.TabIndex = 3;
            this.btnBooks.Text = "Libros";
            // 
            // btnUsers
            // 
            this.btnUsers.Location = new System.Drawing.Point(269, 27);
            this.btnUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(213, 49);
            this.btnUsers.TabIndex = 2;
            this.btnUsers.Text = "Usuarios";
            // 
            // btnLoans
            // 
            this.btnLoans.Location = new System.Drawing.Point(32, 143);
            this.btnLoans.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLoans.Name = "btnLoans";
            this.btnLoans.Size = new System.Drawing.Size(213, 49);
            this.btnLoans.TabIndex = 1;
            this.btnLoans.Text = "Préstamos";
            // 
            // btnDash
            // 
            this.btnDash.Location = new System.Drawing.Point(269, 143);
            this.btnDash.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDash.Name = "btnDash";
            this.btnDash.Size = new System.Drawing.Size(213, 49);
            this.btnDash.TabIndex = 0;
            this.btnDash.Text = "Dashboard";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(521, 237);
            this.Controls.Add(this.btnDash);
            this.Controls.Add(this.btnLoans);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.btnBooks);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }
    }
}
