namespace Alfin_TesLogic
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtNumber = new TextBox();
            btnHitung = new Button();
            labelJudul = new Label();
            lblOutput = new Label();
            SuspendLayout();

            
            txtNumber.Location = new Point(242, 104);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(310, 23);
            txtNumber.TabIndex = 0;

           
            btnHitung.Location = new Point(558, 104);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(75, 23);
            btnHitung.TabIndex = 1;
            btnHitung.Text = "Hitung";
            btnHitung.UseVisualStyleBackColor = true;

            labelJudul.AutoSize = true;
            labelJudul.Location = new Point(242, 142);
            labelJudul.Name = "labelJudul";
            labelJudul.Size = new Size(33, 15);
            labelJudul.TabIndex = 2;
            labelJudul.Text = "Hasil";

          
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(242, 167);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(13, 15);
            lblOutput.TabIndex = 3;
            lblOutput.Text = "-";
            lblOutput.MaximumSize = new Size(500, 0);

       
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOutput);
            Controls.Add(labelJudul);
            Controls.Add(btnHitung);
            Controls.Add(txtNumber);
            Name = "Form1";
            Text = "Alfin Tes Logic";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumber;
        private Button btnHitung;
        private Label labelJudul;
        private Label lblOutput;
    }
}
