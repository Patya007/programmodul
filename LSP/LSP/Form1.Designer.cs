namespace LSP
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
            this.buttonKnight = new System.Windows.Forms.Button();
            this.buttonArcher = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonKnight
            // 
            this.buttonKnight.Location = new System.Drawing.Point(66, 163);
            this.buttonKnight.Name = "buttonKnight";
            this.buttonKnight.Size = new System.Drawing.Size(85, 36);
            this.buttonKnight.TabIndex = 0;
            this.buttonKnight.Text = "button1";
            this.buttonKnight.UseVisualStyleBackColor = true;
            this.buttonKnight.Click += new System.EventHandler(this.buttonKnight_Click);
            // 
            // buttonArcher
            // 
            this.buttonArcher.Location = new System.Drawing.Point(57, 231);
            this.buttonArcher.Name = "buttonArcher";
            this.buttonArcher.Size = new System.Drawing.Size(93, 37);
            this.buttonArcher.TabIndex = 1;
            this.buttonArcher.Text = "button2";
            this.buttonArcher.UseVisualStyleBackColor = true;
            this.buttonArcher.Click += new System.EventHandler(this.buttonArcher_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(76, 333);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(35, 13);
            this.labelResult.TabIndex = 2;
            this.labelResult.Text = "label1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonArcher);
            this.Controls.Add(this.buttonKnight);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonKnight;
        private System.Windows.Forms.Button buttonArcher;
        private System.Windows.Forms.Label labelResult;
    }
}

