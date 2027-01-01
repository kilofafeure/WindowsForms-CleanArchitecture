namespace WindowsFormsCleanArchitecture
{
    partial class FormNewEditBeer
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
            btBeerSave = new Button();
            tBBeerName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            labelAlcoholPercent = new Label();
            cboBrand = new ComboBox();
            nudAlcohol = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudAlcohol).BeginInit();
            SuspendLayout();
            // 
            // btBeerSave
            // 
            btBeerSave.Location = new Point(475, 168);
            btBeerSave.Name = "btBeerSave";
            btBeerSave.Size = new Size(94, 29);
            btBeerSave.TabIndex = 4;
            btBeerSave.Text = "Save";
            btBeerSave.UseVisualStyleBackColor = true;
            btBeerSave.Click += BtBeerSave_Click;
            // 
            // tBBeerName
            // 
            tBBeerName.Location = new Point(89, 21);
            tBBeerName.MaxLength = 50;
            tBBeerName.Name = "tBBeerName";
            tBBeerName.Size = new Size(480, 27);
            tBBeerName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 24);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 3;
            label1.Text = "Beer: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 66);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 6;
            label2.Text = "Alcohol: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 107);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 7;
            label3.Text = "Brand: ";
            // 
            // labelAlcoholPercent
            // 
            labelAlcoholPercent.AutoSize = true;
            labelAlcoholPercent.Location = new Point(159, 66);
            labelAlcoholPercent.Name = "labelAlcoholPercent";
            labelAlcoholPercent.Size = new Size(21, 20);
            labelAlcoholPercent.TabIndex = 8;
            labelAlcoholPercent.Text = "%";
            // 
            // cboBrand
            // 
            cboBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBrand.FormattingEnabled = true;
            cboBrand.Location = new Point(89, 107);
            cboBrand.Name = "cboBrand";
            cboBrand.Size = new Size(480, 28);
            cboBrand.TabIndex = 3;
            // 
            // nudAlcohol
            // 
            nudAlcohol.DecimalPlaces = 2;
            nudAlcohol.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudAlcohol.Minimum = 0m;
            nudAlcohol.Maximum = 100m;
            nudAlcohol.Location = new Point(89, 63);
            nudAlcohol.Name = "nudAlcohol";
            nudAlcohol.Size = new Size(64, 27);
            nudAlcohol.TabIndex = 2;
            // 
            // FormNewEditBeer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 209);
            Controls.Add(labelAlcoholPercent);
            Controls.Add(nudAlcohol);
            Controls.Add(cboBrand);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btBeerSave);
            Controls.Add(tBBeerName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormNewEditBeer";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add/Edit Beer";
            Load += FormNewEditBeer_Load;
            ((System.ComponentModel.ISupportInitialize)nudAlcohol).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btBeerSave;
        private TextBox tBBeerName;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label labelAlcoholPercent;
        private ComboBox cboBrand;
        private NumericUpDown nudAlcohol;
    }
}