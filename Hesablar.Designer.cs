namespace AMBAR_DINER.Views
{
    partial class Hesablar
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvHesablar = new System.Windows.Forms.DataGridView();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtToplamBorcu = new System.Windows.Forms.TextBox();
            this.txtOdenilen = new System.Windows.Forms.TextBox();
            this.txtQaliq = new System.Windows.Forms.TextBox();
            this.dtpTarixi = new System.Windows.Forms.DateTimePicker();
            this.cmbFilial = new System.Windows.Forms.ComboBox();
            this.btnGeri = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnAxtar = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnSil = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnRedaktor = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnElaveEt = new AMBAR_DINER.UIComponents.CyberButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesablar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(240, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(240, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Filial";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(240, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Toplam Borcu";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(240, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "Odenilen";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(240, 209);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 29);
            this.label5.TabIndex = 4;
            this.label5.Text = "Qaliq";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(240, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 29);
            this.label6.TabIndex = 5;
            this.label6.Text = "Tarix";
            // 
            // dgvHesablar
            // 
            this.dgvHesablar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHesablar.Location = new System.Drawing.Point(245, 326);
            this.dgvHesablar.Name = "dgvHesablar";
            this.dgvHesablar.RowHeadersWidth = 51;
            this.dgvHesablar.RowTemplate.Height = 24;
            this.dgvHesablar.Size = new System.Drawing.Size(815, 150);
            this.dgvHesablar.TabIndex = 6;
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(408, 15);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(489, 34);
            this.txtID.TabIndex = 7;
            // 
            // txtToplamBorcu
            // 
            this.txtToplamBorcu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToplamBorcu.Location = new System.Drawing.Point(408, 106);
            this.txtToplamBorcu.Name = "txtToplamBorcu";
            this.txtToplamBorcu.Size = new System.Drawing.Size(489, 34);
            this.txtToplamBorcu.TabIndex = 9;
            // 
            // txtOdenilen
            // 
            this.txtOdenilen.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOdenilen.Location = new System.Drawing.Point(408, 153);
            this.txtOdenilen.Name = "txtOdenilen";
            this.txtOdenilen.Size = new System.Drawing.Size(489, 34);
            this.txtOdenilen.TabIndex = 10;
            // 
            // txtQaliq
            // 
            this.txtQaliq.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQaliq.Location = new System.Drawing.Point(408, 204);
            this.txtQaliq.Name = "txtQaliq";
            this.txtQaliq.Size = new System.Drawing.Size(489, 34);
            this.txtQaliq.TabIndex = 11;
            // 
            // dtpTarixi
            // 
            this.dtpTarixi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTarixi.Location = new System.Drawing.Point(408, 254);
            this.dtpTarixi.Name = "dtpTarixi";
            this.dtpTarixi.Size = new System.Drawing.Size(489, 34);
            this.dtpTarixi.TabIndex = 12;
            // 
            // cmbFilial
            // 
            this.cmbFilial.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilial.FormattingEnabled = true;
            this.cmbFilial.Location = new System.Drawing.Point(408, 60);
            this.cmbFilial.Name = "cmbFilial";
            this.cmbFilial.Size = new System.Drawing.Size(489, 37);
            this.cmbFilial.TabIndex = 13;
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.Transparent;
            this.btnGeri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(967, 539);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(193, 68);
            this.btnGeri.TabIndex = 49;
            this.btnGeri.Text = "GERI";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnAxtar
            // 
            this.btnAxtar.BackColor = System.Drawing.Color.Transparent;
            this.btnAxtar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAxtar.FlatAppearance.BorderSize = 0;
            this.btnAxtar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAxtar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAxtar.ForeColor = System.Drawing.Color.White;
            this.btnAxtar.Location = new System.Drawing.Point(738, 539);
            this.btnAxtar.Name = "btnAxtar";
            this.btnAxtar.Size = new System.Drawing.Size(193, 68);
            this.btnAxtar.TabIndex = 48;
            this.btnAxtar.Text = "AXTAR";
            this.btnAxtar.UseVisualStyleBackColor = false;
            this.btnAxtar.Click += new System.EventHandler(this.btnAxtar_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Transparent;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(509, 539);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(193, 68);
            this.btnSil.TabIndex = 47;
            this.btnSil.Text = "SIL";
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
            this.btnRedaktor.Location = new System.Drawing.Point(259, 539);
            this.btnRedaktor.Name = "btnRedaktor";
            this.btnRedaktor.Size = new System.Drawing.Size(193, 68);
            this.btnRedaktor.TabIndex = 46;
            this.btnRedaktor.Text = "REDAKTOR";
            this.btnRedaktor.UseVisualStyleBackColor = false;
            this.btnRedaktor.Click += new System.EventHandler(this.btnRedaktor_Click);
            // 
            // btnElaveEt
            // 
            this.btnElaveEt.BackColor = System.Drawing.Color.Transparent;
            this.btnElaveEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnElaveEt.FlatAppearance.BorderSize = 0;
            this.btnElaveEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElaveEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnElaveEt.ForeColor = System.Drawing.Color.White;
            this.btnElaveEt.Location = new System.Drawing.Point(11, 539);
            this.btnElaveEt.Name = "btnElaveEt";
            this.btnElaveEt.Size = new System.Drawing.Size(193, 68);
            this.btnElaveEt.TabIndex = 45;
            this.btnElaveEt.Text = "ELAVE_ET";
            this.btnElaveEt.UseVisualStyleBackColor = false;
            this.btnElaveEt.Click += new System.EventHandler(this.btnElaveEt_Click);
            // 
            // Hesablar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 811);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnAxtar);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnRedaktor);
            this.Controls.Add(this.btnElaveEt);
            this.Controls.Add(this.cmbFilial);
            this.Controls.Add(this.dtpTarixi);
            this.Controls.Add(this.txtQaliq);
            this.Controls.Add(this.txtOdenilen);
            this.Controls.Add(this.txtToplamBorcu);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.dgvHesablar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Hesablar";
            this.Text = "Hesablar";
            this.Load += new System.EventHandler(this.Hesablar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesablar)).EndInit();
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
        private System.Windows.Forms.DataGridView dgvHesablar;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtToplamBorcu;
        private System.Windows.Forms.TextBox txtOdenilen;
        private System.Windows.Forms.TextBox txtQaliq;
        private System.Windows.Forms.DateTimePicker dtpTarixi;
        private System.Windows.Forms.ComboBox cmbFilial;
        private UIComponents.CyberButton btnGeri;
        private UIComponents.CyberButton btnAxtar;
        private UIComponents.CyberButton btnSil;
        private UIComponents.CyberButton btnRedaktor;
        private UIComponents.CyberButton btnElaveEt;
    }
}