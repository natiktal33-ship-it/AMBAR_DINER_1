namespace AMBAR_DINER.Views
{
    partial class KATEGORIYA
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
            this.txtID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvKATEGORIYA = new System.Windows.Forms.DataGridView();
            this.txtKATEGORIYA = new System.Windows.Forms.TextBox();
            this.btnGeri = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnAxtar = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnSil = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnRedaktor = new AMBAR_DINER.UIComponents.CyberButton();
            this.btnElaveEt = new AMBAR_DINER.UIComponents.CyberButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKATEGORIYA)).BeginInit();
            this.SuspendLayout();
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(245, 29);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(408, 34);
            this.txtID.TabIndex = 26;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(71, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(167, 29);
            this.label2.TabIndex = 25;
            this.label2.Text = "KATEGORIYA";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(71, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 29);
            this.label1.TabIndex = 24;
            this.label1.Text = "ID";
            // 
            // dgvKATEGORIYA
            // 
            this.dgvKATEGORIYA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKATEGORIYA.Location = new System.Drawing.Point(753, 29);
            this.dgvKATEGORIYA.Name = "dgvKATEGORIYA";
            this.dgvKATEGORIYA.RowHeadersWidth = 51;
            this.dgvKATEGORIYA.RowTemplate.Height = 24;
            this.dgvKATEGORIYA.Size = new System.Drawing.Size(422, 150);
            this.dgvKATEGORIYA.TabIndex = 28;
            this.dgvKATEGORIYA.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKATEGORIYA_CellClick);
            // 
            // txtKATEGORIYA
            // 
            this.txtKATEGORIYA.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKATEGORIYA.Location = new System.Drawing.Point(244, 70);
            this.txtKATEGORIYA.Name = "txtKATEGORIYA";
            this.txtKATEGORIYA.Size = new System.Drawing.Size(408, 34);
            this.txtKATEGORIYA.TabIndex = 34;
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.Transparent;
            this.btnGeri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(982, 255);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(193, 68);
            this.btnGeri.TabIndex = 33;
            this.btnGeri.Text = "GERI";
            this.btnGeri.UseVisualStyleBackColor = false;
            // 
            // btnAxtar
            // 
            this.btnAxtar.BackColor = System.Drawing.Color.Transparent;
            this.btnAxtar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAxtar.FlatAppearance.BorderSize = 0;
            this.btnAxtar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAxtar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAxtar.ForeColor = System.Drawing.Color.White;
            this.btnAxtar.Location = new System.Drawing.Point(753, 255);
            this.btnAxtar.Name = "btnAxtar";
            this.btnAxtar.Size = new System.Drawing.Size(193, 68);
            this.btnAxtar.TabIndex = 32;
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
            this.btnSil.Location = new System.Drawing.Point(524, 255);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(193, 68);
            this.btnSil.TabIndex = 31;
            this.btnSil.Text = "SIL";
            this.btnSil.UseVisualStyleBackColor = false;
            // 
            // btnRedaktor
            // 
            this.btnRedaktor.BackColor = System.Drawing.Color.Transparent;
            this.btnRedaktor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRedaktor.FlatAppearance.BorderSize = 0;
            this.btnRedaktor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedaktor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRedaktor.ForeColor = System.Drawing.Color.White;
            this.btnRedaktor.Location = new System.Drawing.Point(274, 255);
            this.btnRedaktor.Name = "btnRedaktor";
            this.btnRedaktor.Size = new System.Drawing.Size(193, 68);
            this.btnRedaktor.TabIndex = 30;
            this.btnRedaktor.Text = "REDAKTOR";
            this.btnRedaktor.UseVisualStyleBackColor = false;
            // 
            // btnElaveEt
            // 
            this.btnElaveEt.BackColor = System.Drawing.Color.Transparent;
            this.btnElaveEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnElaveEt.FlatAppearance.BorderSize = 0;
            this.btnElaveEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElaveEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnElaveEt.ForeColor = System.Drawing.Color.White;
            this.btnElaveEt.Location = new System.Drawing.Point(26, 255);
            this.btnElaveEt.Name = "btnElaveEt";
            this.btnElaveEt.Size = new System.Drawing.Size(193, 68);
            this.btnElaveEt.TabIndex = 29;
            this.btnElaveEt.Text = "ELAVE_ET";
            this.btnElaveEt.UseVisualStyleBackColor = false;
            this.btnElaveEt.Click += new System.EventHandler(this.btnElaveEt_Click);
            // 
            // KATEGORIYA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 625);
            this.Controls.Add(this.txtKATEGORIYA);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnAxtar);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnRedaktor);
            this.Controls.Add(this.btnElaveEt);
            this.Controls.Add(this.dgvKATEGORIYA);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "KATEGORIYA";
            this.Text = "KATEGORIYA";
            this.Load += new System.EventHandler(this.KATEGORIYA_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKATEGORIYA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private UIComponents.CyberButton btnGeri;
        private UIComponents.CyberButton btnAxtar;
        private UIComponents.CyberButton btnSil;
        private UIComponents.CyberButton btnRedaktor;
        private UIComponents.CyberButton btnElaveEt;
        private System.Windows.Forms.DataGridView dgvKATEGORIYA;
        private System.Windows.Forms.TextBox txtKATEGORIYA;
    }
}