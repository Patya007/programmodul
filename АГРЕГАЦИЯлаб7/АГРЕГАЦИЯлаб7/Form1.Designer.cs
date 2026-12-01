namespace АГРЕГАЦИЯлаб7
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
            this.buttonAddDepertament = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonAddDepertament
            // 
            this.buttonAddDepertament.Location = new System.Drawing.Point(254, 222);
            this.buttonAddDepertament.Name = "buttonAddDepertament";
            this.buttonAddDepertament.Size = new System.Drawing.Size(300, 94);
            this.buttonAddDepertament.TabIndex = 0;
            this.buttonAddDepertament.Text = "button1";
            this.buttonAddDepertament.UseVisualStyleBackColor = true;
            this.buttonAddDepertament.Click += new System.EventHandler(this.buttonAddDepartament_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonAddDepertament);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonAddDepertament;
    }
}

