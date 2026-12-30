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
            btNewBrand = new Button();
            DataGridBrand = new DataGridView();
            PanelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridBrand).BeginInit();
            SuspendLayout();
            // 
            // PanelBrand
            // 
            PanelBrand.Controls.Add(btNewBrand);
            PanelBrand.Dock = DockStyle.Top;
            PanelBrand.Location = new Point(0, 0);
            PanelBrand.Margin = new Padding(3, 4, 3, 4);
            PanelBrand.Name = "PanelBrand";
            PanelBrand.Size = new Size(914, 90);
            PanelBrand.TabIndex = 0;
            // 
            // btNewBrand
            // 
            btNewBrand.Location = new Point(12, 22);
            btNewBrand.Name = "btNewBrand";
            btNewBrand.Size = new Size(125, 32);
            btNewBrand.TabIndex = 0;
            btNewBrand.Text = "Nueva Marca";
            btNewBrand.Click += BtNewBrand_Click;
            // 
            // DataGridBrand
            // 
            DataGridBrand.AllowUserToAddRows = false;
            DataGridBrand.AllowUserToDeleteRows = false;
            DataGridBrand.AllowUserToOrderColumns = true;
            DataGridBrand.AllowUserToResizeRows = false;
            DataGridBrand.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridBrand.Dock = DockStyle.Fill;
            DataGridBrand.Location = new Point(0, 90);
            DataGridBrand.Margin = new Padding(3, 4, 3, 4);
            DataGridBrand.MultiSelect = false;
            DataGridBrand.Name = "DataGridBrand";
            DataGridBrand.ReadOnly = true;
            DataGridBrand.RowHeadersVisible = false;
            DataGridBrand.RowHeadersWidth = 51;
            DataGridBrand.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridBrand.Size = new Size(914, 510);
            DataGridBrand.TabIndex = 1;
            DataGridBrand.CellContentClick += DataGridBrand_CellContentClick;
            // 
            // FormBrand
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(DataGridBrand);
            Controls.Add(PanelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBrand";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Marcas";
            Load += FormBrand_Load;
            PanelBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DataGridBrand).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelBrand;
        private DataGridView DataGridBrand;
        private Button btNewBrand;
    }
}