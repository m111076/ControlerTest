namespace ControllerTest
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ControllerTest.Controls.Bsv4820Control bsv4820Control1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.bsv4820Control1 =
                new ControllerTest.Controls.Bsv4820Control();

            this.SuspendLayout();

            this.bsv4820Control1.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.bsv4820Control1.Location =
                new System.Drawing.Point(0, 0);
            this.bsv4820Control1.Name =
                "bsv4820Control1";
            this.bsv4820Control1.Size =
                new System.Drawing.Size(860, 780);
            this.bsv4820Control1.TabIndex = 0;

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize =
                new System.Drawing.Size(860, 780);
            this.Controls.Add(this.bsv4820Control1);
            this.Name = "Form1";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text =
                "EBSV6C2-4820 Controller Test";

            this.ResumeLayout(false);
        }
    }
}
