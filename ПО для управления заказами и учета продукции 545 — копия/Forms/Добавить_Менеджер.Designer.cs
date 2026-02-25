namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Добавить_Менеджер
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
            textBox1 = new TextBox();
            label1 = new Label();
            Vxod = new Button();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(127, 21);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(231, 23);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.SaddleBrown;
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 1;
            label1.Text = "Название:";
            // 
            // Vxod
            // 
            Vxod.AllowDrop = true;
            Vxod.Anchor = AnchorStyles.Top;
            Vxod.BackColor = Color.SaddleBrown;
            Vxod.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            Vxod.ForeColor = SystemColors.Window;
            Vxod.ImeMode = ImeMode.NoControl;
            Vxod.Location = new Point(162, 79);
            Vxod.Name = "Vxod";
            Vxod.Size = new Size(95, 30);
            Vxod.TabIndex = 6;
            Vxod.Text = "Добавить";
            Vxod.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.AllowDrop = true;
            button1.Anchor = AnchorStyles.Top;
            button1.BackColor = Color.SaddleBrown;
            button1.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            button1.ForeColor = SystemColors.Window;
            button1.ImeMode = ImeMode.NoControl;
            button1.Location = new Point(263, 79);
            button1.Name = "button1";
            button1.Size = new Size(95, 30);
            button1.TabIndex = 7;
            button1.Text = "Отмена";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Light", 8.25F);
            label2.ForeColor = Color.SaddleBrown;
            label2.ImeMode = ImeMode.NoControl;
            label2.Location = new Point(289, 112);
            label2.Name = "label2";
            label2.Size = new Size(82, 13);
            label2.TabIndex = 8;
            label2.Text = "©2025 CafeSoft";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Book Antiqua", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.SaddleBrown;
            label3.ImeMode = ImeMode.NoControl;
            label3.Location = new Point(11, 50);
            label3.Name = "label3";
            label3.Size = new Size(78, 23);
            label3.TabIndex = 10;
            label3.Text = "Кол-во:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(126, 50);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(231, 23);
            textBox2.TabIndex = 9;
            // 
            // Добавить_Менеджер
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(369, 128);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(Vxod);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Добавить_Менеджер";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавить игредиент";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Button Vxod;
        private Button button1;
        private Label label2;
        private Label label3;
        private TextBox textBox2;
    }
}