namespace AMBAR_DINER.Views
{
    partial class Form1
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.cyberButton1 = new AMBAR_DINER.UIComponents.CyberButton();
            this.cyberButton2 = new AMBAR_DINER.UIComponents.CyberButton();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(153, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "USER";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(153, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "LOGIN";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(368, 63);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(592, 36);
            this.textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(368, 216);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(592, 36);
            this.textBox2.TabIndex = 3;
            // 
            // cyberButton1
            // 
            this.cyberButton1.BackColor = System.Drawing.Color.Transparent;
            this.cyberButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cyberButton1.FlatAppearance.BorderSize = 0;
            this.cyberButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cyberButton1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cyberButton1.ForeColor = System.Drawing.Color.White;
            this.cyberButton1.Location = new System.Drawing.Point(201, 374);
            this.cyberButton1.Name = "cyberButton1";
            this.cyberButton1.Size = new System.Drawing.Size(360, 108);
            this.cyberButton1.TabIndex = 4;
            this.cyberButton1.Text = "EXIT";
            this.cyberButton1.UseVisualStyleBackColor = false;
            // 
            // cyberButton2
            // 
            this.cyberButton2.BackColor = System.Drawing.Color.Transparent;
            this.cyberButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cyberButton2.FlatAppearance.BorderSize = 0;
            this.cyberButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cyberButton2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cyberButton2.ForeColor = System.Drawing.Color.White;
            this.cyberButton2.Location = new System.Drawing.Point(650, 374);
            this.cyberButton2.Name = "cyberButton2";
            this.cyberButton2.Size = new System.Drawing.Size(360, 108);
            this.cyberButton2.TabIndex = 5;
            this.cyberButton2.Text = "OPEN";
            this.cyberButton2.UseVisualStyleBackColor = false;
            this.cyberButton2.Click += new System.EventHandler(this.cyberButton2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 672);
            this.Controls.Add(this.cyberButton2);
            this.Controls.Add(this.cyberButton1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private UIComponents.CyberButton cyberButton1;
        private UIComponents.CyberButton cyberButton2;
    }
}