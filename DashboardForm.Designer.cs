namespace Library.App
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBooks;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.chartBooks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartUsers = new System.Windows.Forms.DataVisualization.Charting.Chart();
            var ca1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var ca2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.chartBooks.ChartAreas.Add(ca1);
            this.chartUsers.ChartAreas.Add(ca2);
            this.chartBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.chartBooks.Height = 250;
            this.chartUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Controls.Add(this.chartUsers);
            this.Controls.Add(this.chartBooks);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Name = "DashboardForm";
        }
    }
}
