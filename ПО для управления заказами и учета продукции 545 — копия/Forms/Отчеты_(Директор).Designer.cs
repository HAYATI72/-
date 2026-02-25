namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Отчеты__Директор_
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
            comboBox1 = new ComboBox();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            Vxod = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Top;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Сегодня", "7 Дней", "30 Дней", "3 Месяца", "1 Год" });
            comboBox1.Location = new Point(12, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(459, 23);
            comboBox1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 32);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(459, 275);
            dataGridView1.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Light", 8.25F);
            label2.ForeColor = Color.SaddleBrown;
            label2.ImeMode = ImeMode.NoControl;
            label2.Location = new Point(402, 345);
            label2.Name = "label2";
            label2.Size = new Size(82, 13);
            label2.TabIndex = 6;
            label2.Text = "©2025 CafeSoft";
            // 
            // Vxod
            // 
            Vxod.AllowDrop = true;
            Vxod.Anchor = AnchorStyles.Top;
            Vxod.BackColor = Color.SaddleBrown;
            Vxod.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            Vxod.ForeColor = SystemColors.Window;
            Vxod.ImeMode = ImeMode.NoControl;
            Vxod.Location = new Point(376, 313);
            Vxod.Name = "Vxod";
            Vxod.Size = new Size(95, 30);
            Vxod.TabIndex = 7;
            Vxod.Text = "Назад";
            Vxod.UseVisualStyleBackColor = false;
            Vxod.Click += Vxod_Click;
            // 
            // Отчеты__Директор_
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(483, 360);
            Controls.Add(Vxod);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(comboBox1);
            Name = "Отчеты__Директор_";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчеты";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private DataGridView dataGridView1;
        private Label label2;
        private Button Vxod;
    }
}