namespace Laba4WindowsForms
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
            this.button1 = new System.Windows.Forms.Button();
            this.ShowClient = new System.Windows.Forms.Button();
            this.ShowPeople_with_faile = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(-1, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(799, 47);
            this.label1.TabIndex = 1;
            this.label1.Text = "Меню действий";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(54, 176);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(250, 69);
            this.button1.TabIndex = 3;
            this.button1.Text = "Добавить клиента и звонок";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ShowClient
            // 
            this.ShowClient.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShowClient.Location = new System.Drawing.Point(491, 176);
            this.ShowClient.Name = "ShowClient";
            this.ShowClient.Size = new System.Drawing.Size(250, 69);
            this.ShowClient.TabIndex = 4;
            this.ShowClient.Text = "Показать всех пользователей ";
            this.ShowClient.UseVisualStyleBackColor = true;
            this.ShowClient.Click += new System.EventHandler(this.ShowClient_Click);
            // 
            // ShowPeople_with_faile
            // 
            this.ShowPeople_with_faile.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShowPeople_with_faile.Location = new System.Drawing.Point(267, 312);
            this.ShowPeople_with_faile.Name = "ShowPeople_with_faile";
            this.ShowPeople_with_faile.Size = new System.Drawing.Size(250, 91);
            this.ShowPeople_with_faile.TabIndex = 6;
            this.ShowPeople_with_faile.Text = "Показать и добавить всех пользователей из файла";
            this.ShowPeople_with_faile.UseVisualStyleBackColor = true;
            this.ShowPeople_with_faile.Click += new System.EventHandler(this.ShowPeople_with_faile_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ShowPeople_with_faile);
            this.Controls.Add(this.ShowClient);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button ShowClient;
        private System.Windows.Forms.Button ShowPeople_with_faile;
    }
}

