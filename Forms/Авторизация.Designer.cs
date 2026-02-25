namespace ПО_для_управления_заказами_и_учета_продукции
{
    partial class Авторизация
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Авторизация));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            login = new TextBox();
            password = new TextBox();
            Vxod = new Button();
            Vixod = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.AllowDrop = true;
            label1.ForeColor = Color.SaddleBrown;
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.AllowDrop = true;
            label2.ForeColor = Color.SaddleBrown;
            label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.AllowDrop = true;
            label3.ForeColor = Color.SaddleBrown;
            label3.Name = "label3";
            // 
            // login
            // 
            login.AcceptsTab = true;
            resources.ApplyResources(login, "login");
            login.AllowDrop = true;
            login.BackColor = Color.WhiteSmoke;
            login.Name = "login";
            login.Validated += Vxod_Click;
            // 
            // password
            // 
            resources.ApplyResources(password, "password");
            password.AllowDrop = true;
            password.BackColor = Color.WhiteSmoke;
            password.Name = "password";
            password.UseSystemPasswordChar = true;
            // 
            // Vxod
            // 
            resources.ApplyResources(Vxod, "Vxod");
            Vxod.AllowDrop = true;
            Vxod.BackColor = Color.SaddleBrown;
            Vxod.ForeColor = SystemColors.Window;
            Vxod.Name = "Vxod";
            Vxod.UseVisualStyleBackColor = false;
            Vxod.Click += Vxod_Click;
            // 
            // Vixod
            // 
            resources.ApplyResources(Vixod, "Vixod");
            Vixod.AllowDrop = true;
            Vixod.BackColor = Color.SaddleBrown;
            Vixod.ForeColor = SystemColors.Window;
            Vixod.Name = "Vixod";
            Vixod.UseVisualStyleBackColor = false;
            Vixod.Click += Vixod_Click;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.AllowDrop = true;
            label4.BackColor = Color.Beige;
            label4.ForeColor = Color.SaddleBrown;
            label4.Name = "label4";
            // 
            // Авторизация
            // 
            resources.ApplyResources(this, "$this");
            AllowDrop = true;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Beige;
            Controls.Add(label4);
            Controls.Add(Vixod);
            Controls.Add(Vxod);
            Controls.Add(password);
            Controls.Add(login);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Авторизация";
            ShowIcon = false;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox login;
        private TextBox password;
        private Button Vxod;
        private Button Vixod;
        private Label label4;
    }
}
