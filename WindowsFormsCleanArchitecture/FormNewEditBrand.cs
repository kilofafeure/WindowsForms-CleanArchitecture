using ApplicationBusiness;
using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsCleanArchitecture
{
    public partial class FormNewEditBrand : Form
    {
        private readonly AddBrand _addBrand;
        private readonly EditBrand _editBrand;
        private int _id = 0;

        public FormNewEditBrand(AddBrand addBrand, EditBrand editBrand)
        {
            InitializeComponent();
            _addBrand = addBrand;
            _editBrand = editBrand;
        }

        public void SetInfo(Brand brand)
        {
            Text = "Edit Brand";
            this._id = brand.Id;
            tBBrandName.Text = brand.Name;
        }

        private async void BtBrandSave_Click(object sender, EventArgs e)
        {
            var saveButton = (Button)sender;
            saveButton.Enabled = false;

            try
            {
                var brand = new Brand
                {
                    Id = _id,
                    Name = tBBrandName.Text
                };

                if (_id == 0)
                    await _addBrand.ExecuteAsync(brand);
                else
                    await _editBrand.ExecuteAsync(brand);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Failed to save brand.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    saveButton.Enabled = true;
            }
        }

    }
}
