namespace xestaxana
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblRezerv = new Label();
            btnAxtar = new Button();
            txtAdSoyad = new TextBox();
            btnYaddaSaxla = new Button();
            label5 = new Label();
            btnGeri = new Button();
            lblTarix = new Label();
            lblStatus = new Label();
            txtTelefon = new MaskedTextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 255, 192);
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(109, 98);
            label1.Name = "label1";
            label1.Size = new Size(76, 21);
            label1.TabIndex = 1;
            label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 255, 192);
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(126, 138);
            label2.Name = "label2";
            label2.Size = new Size(59, 21);
            label2.TabIndex = 2;
            label2.Text = "Telefon";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Red;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(67, 196);
            label3.Name = "label3";
            label3.Size = new Size(118, 21);
            label3.TabIndex = 3;
            label3.Text = "Qeydiyyat tarixi";
            label3.Click += label3_Click;
            // 
            // lblRezerv
            // 
            lblRezerv.AutoSize = true;
            lblRezerv.BackColor = Color.Cyan;
            lblRezerv.Font = new Font("Segoe UI", 12F);
            lblRezerv.Location = new Point(234, 234);
            lblRezerv.Name = "lblRezerv";
            lblRezerv.Size = new Size(95, 21);
            lblRezerv.TabIndex = 4;
            lblRezerv.Text = "Rezerv tarixi";
            // 
            // btnAxtar
            // 
            btnAxtar.BackColor = Color.FromArgb(128, 255, 128);
            btnAxtar.Cursor = Cursors.Hand;
            btnAxtar.Font = new Font("Segoe UI", 12F);
            btnAxtar.Location = new Point(436, 111);
            btnAxtar.Name = "btnAxtar";
            btnAxtar.Size = new Size(82, 31);
            btnAxtar.TabIndex = 5;
            btnAxtar.Text = "Axtar";
            btnAxtar.UseVisualStyleBackColor = false;
            btnAxtar.Click += btnAxtar_Click;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(210, 100);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(200, 23);
            txtAdSoyad.TabIndex = 6;
            // 
            // btnYaddaSaxla
            // 
            btnYaddaSaxla.BackColor = Color.FromArgb(128, 255, 128);
            btnYaddaSaxla.Cursor = Cursors.Hand;
            btnYaddaSaxla.Font = new Font("Segoe UI", 12F);
            btnYaddaSaxla.Location = new Point(174, 277);
            btnYaddaSaxla.Name = "btnYaddaSaxla";
            btnYaddaSaxla.Size = new Size(116, 31);
            btnYaddaSaxla.TabIndex = 8;
            btnYaddaSaxla.Text = "Yadda Saxla";
            btnYaddaSaxla.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label5.Location = new Point(210, 24);
            label5.Name = "label5";
            label5.Size = new Size(200, 28);
            label5.TabIndex = 10;
            label5.Text = "Xeste Gorus Sistemi";
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.FromArgb(128, 255, 128);
            btnGeri.Cursor = Cursors.Hand;
            btnGeri.Font = new Font("Segoe UI", 12F);
            btnGeri.Location = new Point(312, 277);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(114, 31);
            btnGeri.TabIndex = 11;
            btnGeri.Text = "Evvelki Sehife";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // lblTarix
            // 
            lblTarix.AutoSize = true;
            lblTarix.BackColor = Color.Cyan;
            lblTarix.Font = new Font("Segoe UI", 12F);
            lblTarix.Location = new Point(234, 196);
            lblTarix.Name = "lblTarix";
            lblTarix.Size = new Size(0, 21);
            lblTarix.TabIndex = 12;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(234, 344);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 14;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(210, 136);
            txtTelefon.Mask = "(999) 00-000-00-00";
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(200, 23);
            txtTelefon.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(82, 234);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 16;
            label4.Text = "Rezerv Tarixi :";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(584, 402);
            Controls.Add(label4);
            Controls.Add(txtTelefon);
            Controls.Add(lblStatus);
            Controls.Add(lblTarix);
            Controls.Add(btnGeri);
            Controls.Add(label5);
            Controls.Add(btnYaddaSaxla);
            Controls.Add(txtAdSoyad);
            Controls.Add(btnAxtar);
            Controls.Add(lblRezerv);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Xeste Gorus Sistemi";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblRezerv;
        private Button btnAxtar;
        private TextBox txtAdSoyad;
        private Button btnYaddaSaxla;
        private Label label5;
        private Button btnGeri;
        private Label lblTarix;
        private DateTimePicker dtpRezervVaxt;
        private Label lblStatus;
        private MaskedTextBox txtTelefon;
        private Label label4;
    }
}