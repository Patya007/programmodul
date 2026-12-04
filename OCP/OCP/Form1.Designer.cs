namespace OCP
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
            this.label1 = new System.Windows.Forms.Label();
            this.buttonSword = new System.Windows.Forms.Button();
            this.buttonBow = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.buttonStaff = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(277, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "OCP-Открытость для расширения";
            // 
            // buttonSword
            // 
            this.buttonSword.Location = new System.Drawing.Point(108, 210);
            this.buttonSword.Name = "buttonSword";
            this.buttonSword.Size = new System.Drawing.Size(72, 26);
            this.buttonSword.TabIndex = 1;
            this.buttonSword.Text = "button1";
            this.buttonSword.UseVisualStyleBackColor = true;
            this.buttonSword.Click += new System.EventHandler(this.buttonSword_Click);
            // 
            // buttonBow
            // 
            this.buttonBow.Location = new System.Drawing.Point(101, 285);
            this.buttonBow.Name = "buttonBow";
            this.buttonBow.Size = new System.Drawing.Size(92, 28);
            this.buttonBow.TabIndex = 2;
            this.buttonBow.Text = "button2";
            this.buttonBow.UseVisualStyleBackColor = true;
            this.buttonBow.Click += new System.EventHandler(this.buttonBow_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(328, 325);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(35, 13);
            this.labelResult.TabIndex = 3;
            this.labelResult.Text = "label2";
            // 
            // buttonStaff
            // 
            this.buttonStaff.Location = new System.Drawing.Point(262, 139);
            this.buttonStaff.Name = "buttonStaff";
            this.buttonStaff.Size = new System.Drawing.Size(100, 42);
            this.buttonStaff.TabIndex = 4;
            this.buttonStaff.Text = "button1";
            this.buttonStaff.UseVisualStyleBackColor = true;
            this.buttonStaff.Click += new System.EventHandler(this.buttonStaff_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonStaff);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonBow);
            this.Controls.Add(this.buttonSword);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonSword;
        private System.Windows.Forms.Button buttonBow;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Button buttonStaff;
    }
}

