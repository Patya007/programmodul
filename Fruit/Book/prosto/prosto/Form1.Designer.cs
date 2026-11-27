namespace prosto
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
            this.lblPatya = new System.Windows.Forms.Label();
            this.lblPatya2 = new System.Windows.Forms.Label();
            this.lblPatya3 = new System.Windows.Forms.Label();
            this.txtPatya = new System.Windows.Forms.TextBox();
            this.txtpatya2 = new System.Windows.Forms.TextBox();
            this.txtPatya3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(186, 222);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 33);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblPatya
            // 
            this.lblPatya.AutoSize = true;
            this.lblPatya.Location = new System.Drawing.Point(335, 37);
            this.lblPatya.Name = "lblPatya";
            this.lblPatya.Size = new System.Drawing.Size(35, 13);
            this.lblPatya.TabIndex = 3;
            this.lblPatya.Text = "label1";
            this.lblPatya.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblPatya2
            // 
            this.lblPatya2.AutoSize = true;
            this.lblPatya2.Location = new System.Drawing.Point(335, 57);
            this.lblPatya2.Name = "lblPatya2";
            this.lblPatya2.Size = new System.Drawing.Size(35, 13);
            this.lblPatya2.TabIndex = 4;
            this.lblPatya2.Text = "label2";
            // 
            // lblPatya3
            // 
            this.lblPatya3.AutoSize = true;
            this.lblPatya3.Location = new System.Drawing.Point(335, 76);
            this.lblPatya3.Name = "lblPatya3";
            this.lblPatya3.Size = new System.Drawing.Size(35, 13);
            this.lblPatya3.TabIndex = 5;
            this.lblPatya3.Text = "label3";
            // 
            // txtPatya
            // 
            this.txtPatya.Location = new System.Drawing.Point(39, 19);
            this.txtPatya.Name = "txtPatya";
            this.txtPatya.Size = new System.Drawing.Size(87, 20);
            this.txtPatya.TabIndex = 6;
            this.txtPatya.Text = "введите имя";
            // 
            // txtpatya2
            // 
            this.txtpatya2.Location = new System.Drawing.Point(39, 57);
            this.txtpatya2.Name = "txtpatya2";
            this.txtpatya2.Size = new System.Drawing.Size(143, 20);
            this.txtpatya2.TabIndex = 7;
            this.txtpatya2.Text = "введите фвмилию";
            // 
            // txtPatya3
            // 
            this.txtPatya3.Location = new System.Drawing.Point(39, 98);
            this.txtPatya3.Name = "txtPatya3";
            this.txtPatya3.Size = new System.Drawing.Size(106, 20);
            this.txtPatya3.TabIndex = 8;
            this.txtPatya3.Text = "введите отчество ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtPatya3);
            this.Controls.Add(this.txtpatya2);
            this.Controls.Add(this.txtPatya);
            this.Controls.Add(this.lblPatya3);
            this.Controls.Add(this.lblPatya2);
            this.Controls.Add(this.lblPatya);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblPatya;
        private System.Windows.Forms.Label lblPatya2;
        private System.Windows.Forms.Label lblPatya3;
        private System.Windows.Forms.TextBox txtPatya;
        private System.Windows.Forms.TextBox txtpatya2;
        private System.Windows.Forms.TextBox txtPatya3;
    }
}

