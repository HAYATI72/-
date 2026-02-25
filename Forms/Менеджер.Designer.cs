namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Менеджер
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Менеджер));
            label1 = new Label();
            otchot = new Button();
            stat = new Button();
            Close = new Button();
            label2 = new Label();
            ингредиенты = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = Color.SaddleBrown;
            label1.Name = "label1";
            // 
            // otchot
            // 
            resources.ApplyResources(otchot, "otchot");
            otchot.BackColor = Color.SaddleBrown;
            otchot.ForeColor = SystemColors.Window;
            otchot.Name = "otchot";
            otchot.UseVisualStyleBackColor = false;
            otchot.Click += otchot_Click;
            // 
            // stat
            // 
            resources.ApplyResources(stat, "stat");
            stat.BackColor = Color.SaddleBrown;
            stat.ForeColor = SystemColors.Window;
            stat.Name = "stat";
            stat.UseVisualStyleBackColor = false;
            stat.Click += stat_Click;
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
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = Color.SaddleBrown;
            label2.Name = "label2";
            // 
            // ингредиенты
            // 
            resources.ApplyResources(ингредиенты, "ингредиенты");
            ингредиенты.BackColor = Color.SaddleBrown;
            ингредиенты.ForeColor = SystemColors.Window;
            ингредиенты.Name = "ингредиенты";
            ингредиенты.UseVisualStyleBackColor = false;
            ингредиенты.Click += ингредиенты_Click;
            // 
            // Менеджер
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            Controls.Add(ингредиенты);
            Controls.Add(label2);
            Controls.Add(Close);
            Controls.Add(stat);
            Controls.Add(otchot);
            Controls.Add(label1);
            Name = "Менеджер";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button otchot;
        private Button stat;
        private Button Close;
        private Label label2;
        private Button ингредиенты;
    }
}