namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Ингредиенты__Менеджер_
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
            dataGridView1 = new DataGridView();
            label4 = new Label();
            del = new Button();
            добавить = new Button();
            назад = new Button();
            save = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 31);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(474, 281);
            dataGridView1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.BackColor = Color.Beige;
            label4.Font = new Font("Segoe UI Light", 8.25F);
            label4.ForeColor = Color.SaddleBrown;
            label4.ImeMode = ImeMode.NoControl;
            label4.Location = new Point(514, 308);
            label4.Name = "label4";
            label4.Size = new Size(82, 13);
            label4.TabIndex = 8;
            label4.Text = "©2025 CafeSoft";
            // 
            // del
            // 
            del.AllowDrop = true;
            del.Anchor = AnchorStyles.Top;
            del.BackColor = Color.SaddleBrown;
            del.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            del.ForeColor = SystemColors.Window;
            del.ImeMode = ImeMode.NoControl;
            del.Location = new Point(492, 67);
            del.Name = "del";
            del.Size = new Size(95, 30);
            del.TabIndex = 9;
            del.Text = "Удалить";
            del.UseVisualStyleBackColor = false;
            // 
            // добавить
            // 
            добавить.AllowDrop = true;
            добавить.Anchor = AnchorStyles.Top;
            добавить.BackColor = Color.SaddleBrown;
            добавить.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            добавить.ForeColor = SystemColors.Window;
            добавить.ImeMode = ImeMode.NoControl;
            добавить.Location = new Point(492, 31);
            добавить.Name = "добавить";
            добавить.Size = new Size(95, 30);
            добавить.TabIndex = 10;
            добавить.Text = "Добавить";
            добавить.UseVisualStyleBackColor = false;
            добавить.Click += добавить_Click;
            // 
            // назад
            // 
            назад.AllowDrop = true;
            назад.Anchor = AnchorStyles.Top;
            назад.BackColor = Color.SaddleBrown;
            назад.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            назад.ForeColor = SystemColors.Window;
            назад.ImeMode = ImeMode.NoControl;
            назад.Location = new Point(492, 139);
            назад.Name = "назад";
            назад.Size = new Size(95, 30);
            назад.TabIndex = 12;
            назад.Text = "Назад";
            назад.UseVisualStyleBackColor = false;
            назад.Click += назад_Click;
            // 
            // save
            // 
            save.AllowDrop = true;
            save.Anchor = AnchorStyles.Top;
            save.BackColor = Color.SaddleBrown;
            save.Font = new Font("Book Antiqua", 11.25F, FontStyle.Italic);
            save.ForeColor = SystemColors.Window;
            save.ImeMode = ImeMode.NoControl;
            save.Location = new Point(492, 103);
            save.Name = "save";
            save.Size = new Size(95, 30);
            save.TabIndex = 13;
            save.Text = "Сохранить";
            save.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 15.75F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.SaddleBrown;
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(223, 3);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 14;
            label1.Text = "Ингредиенты";
            // 
            // Ингредиенты__Менеджер_
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(595, 323);
            Controls.Add(label1);
            Controls.Add(save);
            Controls.Add(назад);
            Controls.Add(добавить);
            Controls.Add(del);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            Name = "Ингредиенты__Менеджер_";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ингредиенты";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label4;
        private Button del;
        private Button добавить;
        private Button назад;
        private Button save;
        private Label label1;
    }
}