namespace modul12_103082400037
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtInputA;
        private System.Windows.Forms.TextBox txtInputB;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblHasil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtInputA = new System.Windows.Forms.TextBox();
            this.txtInputB = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.lblHasil = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtInputA
            // 
            this.txtInputA.Location = new System.Drawing.Point(30, 29);
            this.txtInputA.Name = "txtInputA";
            this.txtInputA.PlaceholderText = "Masukkan nilai a";
            this.txtInputA.Size = new System.Drawing.Size(220, 27);
            this.txtInputA.TabIndex = 0;
            // 
            // txtInputB
            // 
            this.txtInputB.Location = new System.Drawing.Point(30, 72);
            this.txtInputB.Name = "txtInputB";
            this.txtInputB.PlaceholderText = "Masukkan nilai b";
            this.txtInputB.Size = new System.Drawing.Size(220, 27);
            this.txtInputB.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(30, 116);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(220, 34);
            this.button1.TabIndex = 2;
            this.button1.Text = "Cari Nilai Pangkat";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblHasil
            // 
            this.lblHasil.AutoSize = true;
            this.lblHasil.Location = new System.Drawing.Point(30, 170);
            this.lblHasil.Name = "lblHasil";
            this.lblHasil.Size = new System.Drawing.Size(142, 20);
            this.lblHasil.TabIndex = 3;
            this.lblHasil.Text = "Hasil akan tampil di sini";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 230);
            this.Controls.Add(this.lblHasil);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtInputB);
            this.Controls.Add(this.txtInputA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TP Modul 12 - Dynasty Danna Gunawan (103082400037)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
