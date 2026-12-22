namespace WindowsFormsCleanArchitecture
{
    partial class FormBrand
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
            PanelBrand = new Panel();
            DataGridBrand = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DataGridBrand).BeginInit();
            SuspendLayout();
            // 
            // PanelBrand
            // 
            PanelBrand.Dock = DockStyle.Top;
            PanelBrand.Location = new Point(0, 0);
            PanelBrand.Name = "PanelBrand";
            PanelBrand.Size = new Size(800, 100);
            PanelBrand.TabIndex = 0;
            // 
            // DataGridBrand
            // 
            DataGridBrand.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridBrand.Dock = DockStyle.Fill;
            DataGridBrand.Location = new Point(0, 100);
            DataGridBrand.Name = "DataGridBrand";
            DataGridBrand.Size = new Size(800, 350);
            DataGridBrand.TabIndex = 1;
            // 
            // FormBrand
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DataGridBrand);
            Controls.Add(PanelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBrand";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Marcas";
            Load += FormBrand_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridBrand).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelBrand;
        private DataGridView DataGridBrand;
    }
}