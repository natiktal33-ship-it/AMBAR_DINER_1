namespace AMBAR_DINER.Views
{
    partial class FILIALLAR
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
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtFilialAdi = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUnvan = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAdmin = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNomresi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvFiliallar = new System.Windows.Forms.DataGridView();
            this.btnGeri = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnAxtar = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnSil = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnRedaktor = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnElaveEt = new AMBAR_DINER.UIComponents.CyberButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiliallar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(224, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(432, 22);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(399, 34);
            this.txtID.TabIndex = 1;
            // 
            // txtFilialAdi
            // 
            this.txtFilialAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilialAdi.Location = new System.Drawing.Point(434, 81);
            this.txtFilialAdi.Name = "txtFilialAdi";
            this.txtFilialAdi.Size = new System.Drawing.Size(399, 34);
            this.txtFilialAdi.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(224, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "FilialAdi";
            // 
            // txtUnvan
            // 
            this.txtUnvan.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnvan.Location = new System.Drawing.Point(432, 140);
            this.txtUnvan.Name = "txtUnvan";
            this.txtUnvan.Size = new System.Drawing.Size(399, 34);
            this.txtUnvan.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(222, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 29);
            this.label3.TabIndex = 4;
            this.label3.Text = "Unvan";
            // 
            // txtAdmin
            // 
            this.txtAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdmin.Location = new System.Drawing.Point(432, 199);
            this.txtAdmin.Name = "txtAdmin";
            this.txtAdmin.Size = new System.Drawing.Size(399, 34);
            this.txtAdmin.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(222, 202);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 29);
            this.label4.TabIndex = 6;
            this.label4.Text = "Admin";
            // 
            // txtNomresi
            // 
            this.txtNomresi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomresi.Location = new System.Drawing.Point(432, 258);
            this.txtNomresi.Name = "txtNomresi";
            this.txtNomresi.Size = new System.Drawing.Size(399, 34);
            this.txtNomresi.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(222, 261);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 29);
            this.label5.TabIndex = 8;
            this.label5.Text = "Nomresi";
            // 
            // dgvFiliallar
            // 
            this.dgvFiliallar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFiliallar.Location = new System.Drawing.Point(294, 327);
            this.dgvFiliallar.Name = "dgvFiliallar";
            this.dgvFiliallar.RowHeadersWidth = 51;
            this.dgvFiliallar.RowTemplate.Height = 24;
            this.dgvFiliallar.Size = new System.Drawing.Size(676, 150);
            this.dgvFiliallar.TabIndex = 51;
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.Transparent;
            this.btnGeri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(1002, 514);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(193, 68);
            this.btnGeri.TabIndex = 50;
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
            this.btnAxtar.Location = new System.Drawing.Point(773, 514);
            this.btnAxtar.Name = "btnAxtar";
            this.btnAxtar.Size = new System.Drawing.Size(193, 68);
            this.btnAxtar.TabIndex = 49;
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
            this.btnSil.Location = new System.Drawing.Point(544, 514);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(193, 68);
            this.btnSil.TabIndex = 48;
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
            this.btnRedaktor.Location = new System.Drawing.Point(294, 514);
            this.btnRedaktor.Name = "btnRedaktor";
            this.btnRedaktor.Size = new System.Drawing.Size(193, 68);
            this.btnRedaktor.TabIndex = 47;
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
            this.btnElaveEt.Location = new System.Drawing.Point(46, 514);
            this.btnElaveEt.Name = "btnElaveEt";
            this.btnElaveEt.Size = new System.Drawing.Size(193, 68);
            this.btnElaveEt.TabIndex = 46;
            this.btnElaveEt.Text = "ELAVE_ET";
            this.btnElaveEt.UseVisualStyleBackColor = false;
            this.btnElaveEt.Click += new System.EventHandler(this.btnElaveEt_Click);
            // 
            // FILIALLAR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1222, 626);
            this.Controls.Add(this.dgvFiliallar);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnAxtar);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnRedaktor);
            this.Controls.Add(this.btnElaveEt);
            this.Controls.Add(this.txtNomresi);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtAdmin);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtUnvan);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtFilialAdi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label1);
            this.Name = "FILIALLAR";
            this.Text = "FILIALLAR";
            this.Load += new System.EventHandler(this.FILIALLAR_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiliallar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtFilialAdi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUnvan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAdmin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNomresi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvFiliallar;
        private UIComponents.CyberButton btnGeri;
        private UIComponents.CyberButton btnAxtar;
        private UIComponents.CyberButton btnSil;
        private UIComponents.CyberButton btnRedaktor;
        private UIComponents.CyberButton btnElaveEt;
    }
}