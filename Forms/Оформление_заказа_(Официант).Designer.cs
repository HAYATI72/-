namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Оформление_заказов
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Оформление_заказов));
            Close = new Button();
            label1 = new Label();
            оформить = new Button();
            label2 = new Label();
            Clear = new Button();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // Close
            // 
            resources.ApplyResources(Close, "Close");
            Close.BackColor = Color.SaddleBrown;
            Close.ForeColor = SystemColors.Window;
            Close.Name = "Close";
            Close.UseVisualStyleBackColor = false;
            Close.Click += Close_Click;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = Color.SaddleBrown;
            label1.Name = "label1";
            // 
            // оформить
            // 
            resources.ApplyResources(оформить, "оформить");
            оформить.BackColor = Color.SaddleBrown;
            оформить.ForeColor = SystemColors.Window;
            оформить.Name = "оформить";
            оформить.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = Color.SaddleBrown;
            label2.Name = "label2";
            // 
            // Clear
            // 
            resources.ApplyResources(Clear, "Clear");
            Clear.BackColor = Color.SaddleBrown;
            Clear.ForeColor = SystemColors.Window;
            Clear.Name = "Clear";
            Clear.UseVisualStyleBackColor = false;
            Clear.Click += Clear_Click;
            // 
            // textBox3
            // 
            resources.ApplyResources(textBox3, "textBox3");
            textBox3.Name = "textBox3";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.AllowDrop = true;
            label3.ForeColor = Color.SaddleBrown;
            label3.Name = "label3";
            // 
            // textBox2
            // 
            resources.ApplyResources(textBox2, "textBox2");
            textBox2.Name = "textBox2";
            // 
            // textBox1
            // 
            resources.ApplyResources(textBox1, "textBox1");
            textBox1.Name = "textBox1";
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.AllowDrop = true;
            label4.ForeColor = Color.SaddleBrown;
            label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.AllowDrop = true;
            label5.ForeColor = Color.SaddleBrown;
            label5.Name = "label5";
            // 
            // textBox4
            // 
            resources.ApplyResources(textBox4, "textBox4");
            textBox4.Name = "textBox4";
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.AllowDrop = true;
            label7.ForeColor = Color.SaddleBrown;
            label7.Name = "label7";
            // 
            // Оформление_заказов
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            Controls.Add(label7);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(Clear);
            Controls.Add(label2);
            Controls.Add(оформить);
            Controls.Add(label1);
            Controls.Add(Close);
            Name = "Оформление_заказов";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Close;
        private Label label1;
        private Button оформить;
        private Label label2;
        private Button Clear;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label5;
        private TextBox textBox4;
        private Label label7;
    }
}