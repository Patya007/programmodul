namespace акума
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.txtPatya = new System.Windows.Forms.TextBox();
            this.textPatya2 = new System.Windows.Forms.TextBox();
            this.textPatya3 = new System.Windows.Forms.TextBox();
            this.lblPatya = new System.Windows.Forms.Label();
            this.lblPatya2 = new System.Windows.Forms.Label();
            this.lblPatya3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.ForeColor = System.Drawing.Color.Firebrick;
            this.button1.Location = new System.Drawing.Point(124, 229);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(514, 180);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtPatya
            // 
            this.txtPatya.Location = new System.Drawing.Point(70, 74);
            this.txtPatya.Margin = new System.Windows.Forms.Padding(4);
            this.txtPatya.Name = "txtPatya";
            this.txtPatya.Size = new System.Drawing.Size(153, 27);
            this.txtPatya.TabIndex = 2;
            this.txtPatya.Text = "введите имя";
            // 
            // textPatya2
            // 
            this.textPatya2.Location = new System.Drawing.Point(70, 16);
            this.textPatya2.Name = "textPatya2";
            this.textPatya2.Size = new System.Drawing.Size(153, 27);
            this.textPatya2.TabIndex = 4;
            this.textPatya2.Text = "введите фамилию";
            // 
            // textPatya3
            // 
            this.textPatya3.Location = new System.Drawing.Point(70, 129);
            this.textPatya3.Name = "textPatya3";
            this.textPatya3.Size = new System.Drawing.Size(153, 27);
            this.textPatya3.TabIndex = 5;
            this.textPatya3.Text = "введите отчество";
            // 
            // lblPatya
            // 
            this.lblPatya.AutoSize = true;
            this.lblPatya.Location = new System.Drawing.Point(289, 16);
            this.lblPatya.Name = "lblPatya";
            this.lblPatya.Size = new System.Drawing.Size(55, 19);
            this.lblPatya.TabIndex = 6;
            this.lblPatya.Text = "label1";
            // 
            // lblPatya2
            // 
            this.lblPatya2.AutoSize = true;
            this.lblPatya2.Location = new System.Drawing.Point(289, 74);
            this.lblPatya2.Name = "lblPatya2";
            this.lblPatya2.Size = new System.Drawing.Size(55, 19);
            this.lblPatya2.TabIndex = 7;
            this.lblPatya2.Text = "label2";
            // 
            // lblPatya3
            // 
            this.lblPatya3.AutoSize = true;
            this.lblPatya3.Location = new System.Drawing.Point(289, 137);
            this.lblPatya3.Name = "lblPatya3";
            this.lblPatya3.Size = new System.Drawing.Size(55, 19);
            this.lblPatya3.TabIndex = 8;
            this.lblPatya3.Text = "label3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(1200, 657);
            this.Controls.Add(this.lblPatya3);
            this.Controls.Add(this.lblPatya2);
            this.Controls.Add(this.lblPatya);
            this.Controls.Add(this.textPatya3);
            this.Controls.Add(this.textPatya2);
            this.Controls.Add(this.txtPatya);
            this.Controls.Add(this.button1);
            this.Font = new System.Drawing.Font("Microsoft Yi Baiti", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Ахмедова Патя";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtPatya;
        private System.Windows.Forms.TextBox textPatya2;
        private System.Windows.Forms.TextBox textPatya3;
        private System.Windows.Forms.Label lblPatya;
        private System.Windows.Forms.Label lblPatya2;
        private System.Windows.Forms.Label lblPatya3;
    }
}

