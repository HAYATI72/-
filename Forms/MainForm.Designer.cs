namespace ПО_для_управления_заказами_и_учета_продукции.Forms
{
    partial class MainForm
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
            btnTestConnection = new Button();
            btnCreateDatabase = new Button();
            btnShowData = new Button();
            SuspendLayout();
            // 
            // btnTestConnection
            // 
            btnTestConnection.Location = new Point(12, 12);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(153, 23);
            btnTestConnection.TabIndex = 0;
            btnTestConnection.Text = "Тест";
            btnTestConnection.UseVisualStyleBackColor = true;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnCreateDatabase
            // 
            btnCreateDatabase.Location = new Point(12, 41);
            btnCreateDatabase.Name = "btnCreateDatabase";
            btnCreateDatabase.Size = new Size(153, 23);
            btnCreateDatabase.TabIndex = 1;
            btnCreateDatabase.Text = "СоздатьDB";
            btnCreateDatabase.UseVisualStyleBackColor = true;
            btnCreateDatabase.Click += btnCreateDatabase_Click;
            // 
            // btnShowData
            // 
            btnShowData.Location = new Point(12, 70);
            btnShowData.Name = "btnShowData";
            btnShowData.Size = new Size(153, 23);
            btnShowData.TabIndex = 2;
            btnShowData.Text = "Показать данные";
            btnShowData.UseVisualStyleBackColor = true;
            btnShowData.Click += btnShowData_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(175, 104);
            Controls.Add(btnShowData);
            Controls.Add(btnCreateDatabase);
            Controls.Add(btnTestConnection);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnTestConnection;
        private Button btnCreateDatabase;
        private Button btnShowData;
    }
}