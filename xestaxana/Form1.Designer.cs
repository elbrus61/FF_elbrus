namespace xestaxana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtAdSoyad = new TextBox();
            btnElaveEt = new Button();
            btnGorus = new Button();
            dataGridView1 = new DataGridView();
            txtYas = new MaskedTextBox();
            txtTelefon = new MaskedTextBox();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 255, 192);
            label1.Location = new Point(121, 75);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Ad Soyad";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 255, 192);
            label2.Location = new Point(145, 111);
            label2.Name = "label2";
            label2.Size = new Size(24, 15);
            label2.TabIndex = 1;
            label2.Text = "Yas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(255, 255, 192);
            label3.Location = new Point(132, 145);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 2;
            label3.Text = "Telefon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label4.Location = new Point(169, 22);
            label4.Name = "label4";
            label4.Size = new Size(241, 28);
            label4.TabIndex = 3;
            label4.Text = "Xeste Qeydiyyat Sistemi";
            label4.Click += label4_Click;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(199, 72);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(186, 23);
            txtAdSoyad.TabIndex = 4;
            // 
            // btnElaveEt
            // 
            btnElaveEt.BackColor = Color.FromArgb(192, 255, 192);
            btnElaveEt.Cursor = Cursors.Hand;
            btnElaveEt.Location = new Point(199, 186);
            btnElaveEt.Name = "btnElaveEt";
            btnElaveEt.Size = new Size(84, 30);
            btnElaveEt.TabIndex = 7;
            btnElaveEt.Text = "Elave et";
            btnElaveEt.UseVisualStyleBackColor = false;
            btnElaveEt.Click += btnElaveEt_Click;
            // 
            // btnGorus
            // 
            btnGorus.BackColor = Color.FromArgb(192, 255, 192);
            btnGorus.Cursor = Cursors.Hand;
            btnGorus.Location = new Point(301, 186);
            btnGorus.Name = "btnGorus";
            btnGorus.Size = new Size(84, 30);
            btnGorus.TabIndex = 8;
            btnGorus.Text = "Goruse kec";
            btnGorus.UseVisualStyleBackColor = false;
            btnGorus.Click += btnGorus_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(66, 291);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(444, 162);
            dataGridView1.TabIndex = 9;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtYas
            // 
            txtYas.Location = new Point(199, 108);
            txtYas.Mask = "00";
            txtYas.Name = "txtYas";
            txtYas.Size = new Size(114, 23);
            txtYas.TabIndex = 10;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(199, 142);
            txtTelefon.Mask = "(999) 00-000-00-00";
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(114, 23);
            txtTelefon.TabIndex = 11;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.FromArgb(128, 255, 255);
            lblStatus.Font = new Font("Segoe UI", 11F);
            lblStatus.Location = new Point(220, 252);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(541, 481);
            Controls.Add(lblStatus);
            Controls.Add(txtTelefon);
            Controls.Add(txtYas);
            Controls.Add(dataGridView1);
            Controls.Add(btnGorus);
            Controls.Add(btnElaveEt);
            Controls.Add(txtAdSoyad);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Xeste Qeydiyyat Sistemi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtAdSoyad;
        private Button btnElaveEt;
        private Button btnGorus;
        private DataGridView dataGridView1;
        private MaskedTextBox txtYas;
        private MaskedTextBox txtTelefon;
        private Label lblStatus;
    }
}
