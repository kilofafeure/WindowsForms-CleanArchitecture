namespace WindowsFormsCleanArchitecture
{
    partial class FormNewEditBrand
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
            label1 = new Label();
            tBBrandName = new TextBox();
            btBrandSave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Brand: ";
            // 
            // tBBrandName
            // 
            tBBrandName.Location = new Point(71, 24);
            tBBrandName.MaxLength = 50;
            tBBrandName.Name = "tBBrandName";
            tBBrandName.Size = new Size(431, 27);
            tBBrandName.TabIndex = 1;
            // 
            // btBrandSave
            // 
            btBrandSave.Location = new Point(408, 85);
            btBrandSave.Name = "btBrandSave";
            btBrandSave.Size = new Size(94, 29);
            btBrandSave.TabIndex = 2;
            btBrandSave.Text = "Save";
            btBrandSave.UseVisualStyleBackColor = true;
            btBrandSave.Click += BtBrandSave_Click;
            // 
            // FormNewEditBrand
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(518, 155);
            Controls.Add(btBrandSave);
            Controls.Add(tBBrandName);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormNewEditBrand";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add/Edit Brand";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tBBrandName;
        private Button btBrandSave;
    }
}