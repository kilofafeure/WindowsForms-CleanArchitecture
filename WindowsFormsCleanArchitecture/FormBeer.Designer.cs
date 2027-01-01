namespace WindowsFormsCleanArchitecture
{
    partial class FormBeer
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
            btNewBeer = new Button();
            DataGridBeer = new DataGridView();
            PanelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridBeer).BeginInit();
            SuspendLayout();
            // 
            // PanelBrand
            // 
            PanelBrand.Controls.Add(btNewBeer);
            PanelBrand.Dock = DockStyle.Top;
            PanelBrand.Location = new Point(0, 0);
            PanelBrand.Margin = new Padding(3, 4, 3, 4);
            PanelBrand.Name = "PanelBrand";
            PanelBrand.Size = new Size(800, 90);
            PanelBrand.TabIndex = 1;
            // 
            // btNewBeer
            // 
            btNewBeer.Location = new Point(12, 22);
            btNewBeer.Name = "btNewBeer";
            btNewBeer.Size = new Size(125, 32);
            btNewBeer.TabIndex = 0;
            btNewBeer.Text = "New Beer";
            btNewBeer.Click += BtNewBeer_Click;
            // 
            // DataGridBeer
            // 
            DataGridBeer.AllowUserToAddRows = false;
            DataGridBeer.AllowUserToDeleteRows = false;
            DataGridBeer.AllowUserToOrderColumns = true;
            DataGridBeer.AllowUserToResizeRows = false;
            DataGridBeer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridBeer.Dock = DockStyle.Fill;
            DataGridBeer.Location = new Point(0, 90);
            DataGridBeer.Margin = new Padding(3, 4, 3, 4);
            DataGridBeer.MultiSelect = false;
            DataGridBeer.Name = "DataGridBeer";
            DataGridBeer.ReadOnly = true;
            DataGridBeer.RowHeadersVisible = false;
            DataGridBeer.RowHeadersWidth = 51;
            DataGridBeer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridBeer.Size = new Size(800, 360);
            DataGridBeer.TabIndex = 2;
            DataGridBeer.CellContentClick += DataGridBeer_CellContentClick;
            // 
            // FormBeer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DataGridBeer);
            Controls.Add(PanelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBeer";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "Beers";
            Load += FormBeer_Load;
            PanelBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DataGridBeer).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelBrand;
        private Button btNewBeer;
        private DataGridView DataGridBeer;
    }
}