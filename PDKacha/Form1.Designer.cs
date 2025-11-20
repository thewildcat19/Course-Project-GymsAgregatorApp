namespace PDKacha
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.TrainingType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ToTime = new System.Windows.Forms.ComboBox();
            this.FromTime = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.Sorting = new System.Windows.Forms.ComboBox();
            this.ResetFilterB = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.TrainingType);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.ToTime);
            this.panel1.Controls.Add(this.FromTime);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.Sorting);
            this.panel1.Location = new System.Drawing.Point(758, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(245, 554);
            this.panel1.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(94, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Сортировка";
            // 
            // TrainingType
            // 
            this.TrainingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TrainingType.FormattingEnabled = true;
            this.TrainingType.Location = new System.Drawing.Point(6, 120);
            this.TrainingType.Name = "TrainingType";
            this.TrainingType.Size = new System.Drawing.Size(236, 21);
            this.TrainingType.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(89, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Тип тренировок";
            // 
            // ToTime
            // 
            this.ToTime.FormattingEnabled = true;
            this.ToTime.Location = new System.Drawing.Point(154, 65);
            this.ToTime.Name = "ToTime";
            this.ToTime.Size = new System.Drawing.Size(88, 21);
            this.ToTime.TabIndex = 9;
            // 
            // FromTime
            // 
            this.FromTime.FormattingEnabled = true;
            this.FromTime.Location = new System.Drawing.Point(26, 65);
            this.FromTime.Name = "FromTime";
            this.FromTime.Size = new System.Drawing.Size(88, 21);
            this.FromTime.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(123, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "До:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "C:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(89, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Время работы";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(3, 504);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(239, 47);
            this.button2.TabIndex = 4;
            this.button2.Text = "Применить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Sorting
            // 
            this.Sorting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Sorting.FormattingEnabled = true;
            this.Sorting.Location = new System.Drawing.Point(3, 21);
            this.Sorting.Name = "Sorting";
            this.Sorting.Size = new System.Drawing.Size(239, 21);
            this.Sorting.TabIndex = 1;
            // 
            // ResetFilterB
            // 
            this.ResetFilterB.Location = new System.Drawing.Point(552, 13);
            this.ResetFilterB.Name = "ResetFilterB";
            this.ResetFilterB.Size = new System.Drawing.Size(110, 21);
            this.ResetFilterB.TabIndex = 2;
            this.ResetFilterB.Text = "Сброс фильров";
            this.ResetFilterB.UseVisualStyleBackColor = true;
            this.ResetFilterB.Click += new System.EventHandler(this.resetButton_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(12, 37);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(731, 528);
            this.flowLayoutPanel1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(668, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Фильтры>";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1013, 578);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.ResetFilterB);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "Главная страница";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button ResetFilterB;
        private System.Windows.Forms.ComboBox Sorting;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox ToTime;
        private System.Windows.Forms.ComboBox FromTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox TrainingType;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
    }
}

