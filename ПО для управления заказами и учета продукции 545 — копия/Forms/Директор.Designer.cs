namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Директор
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Директор));
            label1 = new Label();
            istor = new Button();
            pros = new Button();
            sclad = new Button();
            Close = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = Color.SaddleBrown;
            label1.Name = "label1";
            // 
            // istor
            // 
            resources.ApplyResources(istor, "istor");
            istor.BackColor = Color.SaddleBrown;
            istor.ForeColor = SystemColors.Window;
            istor.Name = "istor";
            istor.UseVisualStyleBackColor = false;
            istor.Click += istor_Click;
            // 
            // pros
            // 
            resources.ApplyResources(pros, "pros");
            pros.BackColor = Color.SaddleBrown;
            pros.ForeColor = SystemColors.Window;
            pros.Name = "pros";
            pros.UseVisualStyleBackColor = false;
            pros.Click += prosmotr_Click;
            // 
            // sclad
            // 
            resources.ApplyResources(sclad, "sclad");
            sclad.BackColor = Color.SaddleBrown;
            sclad.ForeColor = SystemColors.Window;
            sclad.Name = "sclad";
            sclad.UseVisualStyleBackColor = false;
            sclad.Click += sclad_Click;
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
            // Директор
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            Controls.Add(label2);
            Controls.Add(Close);
            Controls.Add(sclad);
            Controls.Add(pros);
            Controls.Add(istor);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Директор";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button istor;
        private Button pros;
        private Button sclad;
        private Button Close;
        private Label label2;
    }
}