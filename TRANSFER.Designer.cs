namespace AMBAR_DINER.Views
{
    partial class TRANSFER
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbFiliallar = new System.Windows.Forms.ComboBox();
            this.cmbMehsul = new System.Windows.Forms.ComboBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtMiqdar = new System.Windows.Forms.TextBox();
            this.txtSatisQiymeti = new System.Windows.Forms.TextBox();
            this.txtMebleh = new System.Windows.Forms.TextBox();
            this.dtpTarixi = new System.Windows.Forms.DateTimePicker();
            this.dgvTRANSFER = new System.Windows.Forms.DataGridView();
            this.btnElaveEt = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnSil = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnRedaktor = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnAxtar = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnGeri = new AMBAR_DINER.UIComponents.CyberButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTRANSFER)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "FILIAL";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "MEHSUL";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(623, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "MIQDAR";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(623, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(187, 29);
            this.label5.TabIndex = 4;
            this.label5.Text = "SATIS QIYMETİ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(623, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 29);
            this.label6.TabIndex = 5;
            this.label6.Text = "MEBLEH";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(35, 160);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 29);
            this.label7.TabIndex = 6;
            this.label7.Text = "TARIX";
            // 
            // cmbFiliallar
            // 
            this.cmbFiliallar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiliallar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFiliallar.FormattingEnabled = true;
            this.cmbFiliallar.Location = new System.Drawing.Point(209, 58);
            this.cmbFiliallar.Name = "cmbFiliallar";
            this.cmbFiliallar.Size = new System.Drawing.Size(408, 37);
            this.cmbFiliallar.TabIndex = 8;
            // 
            // cmbMehsul
            // 
            this.cmbMehsul.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMehsul.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMehsul.FormattingEnabled = true;
            this.cmbMehsul.Location = new System.Drawing.Point(209, 107);
            this.cmbMehsul.Name = "cmbMehsul";
            this.cmbMehsul.Size = new System.Drawing.Size(408, 37);
            this.cmbMehsul.TabIndex = 9;
            this.cmbMehsul.SelectedIndexChanged += new System.EventHandler(this.cmbMehsul_SelectedIndexChanged);
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(209, 15);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(408, 34);
            this.txtID.TabIndex = 7;
            // 
            // txtMiqdar
            // 
            this.txtMiqdar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMiqdar.Location = new System.Drawing.Point(795, 15);
            this.txtMiqdar.Name = "txtMiqdar";
            this.txtMiqdar.Size = new System.Drawing.Size(381, 34);
            this.txtMiqdar.TabIndex = 10;
            this.txtMiqdar.TextChanged += new System.EventHandler(this.txtMiqdar_TextChanged);
            // 
            // txtSatisQiymeti
            // 
            this.txtSatisQiymeti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSatisQiymeti.Location = new System.Drawing.Point(795, 58);
            this.txtSatisQiymeti.Name = "txtSatisQiymeti";
            this.txtSatisQiymeti.Size = new System.Drawing.Size(381, 34);
            this.txtSatisQiymeti.TabIndex = 11;
            this.txtSatisQiymeti.TextChanged += new System.EventHandler(this.txtSatisQiymeti_TextChanged);
            // 
            // txtMebleh
            // 
            this.txtMebleh.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMebleh.Location = new System.Drawing.Point(795, 107);
            this.txtMebleh.Name = "txtMebleh";
            this.txtMebleh.ReadOnly = true;
            this.txtMebleh.Size = new System.Drawing.Size(381, 34);
            this.txtMebleh.TabIndex = 12;
            // 
            // dtpTarixi
            // 
            this.dtpTarixi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTarixi.Location = new System.Drawing.Point(209, 156);
            this.dtpTarixi.Name = "dtpTarixi";
            this.dtpTarixi.Size = new System.Drawing.Size(408, 34);
            this.dtpTarixi.TabIndex = 13;
            // 
            // dgvTRANSFER
            // 
            this.dgvTRANSFER.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTRANSFER.Location = new System.Drawing.Point(27, 220);
            this.dgvTRANSFER.Name = "dgvTRANSFER";
            this.dgvTRANSFER.RowHeadersWidth = 51;
            this.dgvTRANSFER.RowTemplate.Height = 24;
            this.dgvTRANSFER.Size = new System.Drawing.Size(1149, 280);
            this.dgvTRANSFER.TabIndex = 14;
            this.dgvTRANSFER.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTRANSFER_CellClick);
            // 
            // btnElaveEt
            // 
            this.btnElaveEt.BackColor = System.Drawing.Color.Transparent;
            this.btnElaveEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnElaveEt.FlatAppearance.BorderSize = 0;
            this.btnElaveEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElaveEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnElaveEt.ForeColor = System.Drawing.Color.White;
            this.btnElaveEt.Location = new System.Drawing.Point(43, 545);
            this.btnElaveEt.Name = "btnElaveEt";
            this.btnElaveEt.Size = new System.Drawing.Size(193, 68);
            this.btnElaveEt.TabIndex = 15;
            this.btnElaveEt.Text = "ƏLAVƏ ET";
            this.btnElaveEt.UseVisualStyleBackColor = false;
            this.btnElaveEt.Click += new System.EventHandler(this.btnElaveEt_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Transparent;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(272, 545);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(193, 68);
            this.btnSil.TabIndex = 16;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnRedaktor
            // 
            this.btnRedaktor.BackColor = System.Drawing.Color.Transparent;
            this.btnRedaktor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRedaktor.FlatAppearance.BorderSize = 0;
            this.btnRedaktor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedaktor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRedaktor.ForeColor = System.Drawing.Color.White;
            this.btnRedaktor.Location = new System.Drawing.Point(501, 545);
            this.btnRedaktor.Name = "btnRedaktor";
            this.btnRedaktor.Size = new System.Drawing.Size(193, 68);
            this.btnRedaktor.TabIndex = 17;
            this.btnRedaktor.Text = "REDAKTOR";
            this.btnRedaktor.UseVisualStyleBackColor = false;
            this.btnRedaktor.Click += new System.EventHandler(this.btnRedaktor_Click);
            // 
            // btnAxtar
            // 
            this.btnAxtar.BackColor = System.Drawing.Color.Transparent;
            this.btnAxtar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAxtar.FlatAppearance.BorderSize = 0;
            this.btnAxtar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAxtar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAxtar.ForeColor = System.Drawing.Color.White;
            this.btnAxtar.Location = new System.Drawing.Point(730, 545);
            this.btnAxtar.Name = "btnAxtar";
            this.btnAxtar.Size = new System.Drawing.Size(193, 68);
            this.btnAxtar.TabIndex = 18;
            this.btnAxtar.Text = "AXTAR";
            this.btnAxtar.UseVisualStyleBackColor = false;
            this.btnAxtar.Click += new System.EventHandler(this.btnAxtar_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.Transparent;
            this.btnGeri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(983, 545);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(193, 68);
            this.btnGeri.TabIndex = 19;
            this.btnGeri.Text = "GERİ";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // TRANSFER
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 630);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnAxtar);
            this.Controls.Add(this.btnRedaktor);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnElaveEt);
            this.Controls.Add(this.dgvTRANSFER);
            this.Controls.Add(this.dtpTarixi);
            this.Controls.Add(this.txtMebleh);
            this.Controls.Add(this.txtSatisQiymeti);
            this.Controls.Add(this.txtMiqdar);
            this.Controls.Add(this.cmbMehsul);
            this.Controls.Add(this.cmbFiliallar);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "TRANSFER";
            this.Text = "TRANSFER";
            this.Load += new System.EventHandler(this.TRANSFER_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTRANSFER)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtMiqdar;
        private System.Windows.Forms.TextBox txtSatisQiymeti;
        private System.Windows.Forms.TextBox txtMebleh;

        private System.Windows.Forms.ComboBox cmbFiliallar;
        private System.Windows.Forms.ComboBox cmbMehsul;

        private System.Windows.Forms.DateTimePicker dtpTarixi;
        private System.Windows.Forms.DataGridView dgvTRANSFER;

        private AMBAR_DINER.UIComponents.CyberButton btnElaveEt;
        private AMBAR_DINER.UIComponents.CyberButton btnSil;
        private AMBAR_DINER.UIComponents.CyberButton btnRedaktor;
        private AMBAR_DINER.UIComponents.CyberButton btnAxtar;
        private AMBAR_DINER.UIComponents.CyberButton btnGeri;
    }
}
