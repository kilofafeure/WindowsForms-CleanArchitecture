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
        private int _id = 0;

        public FormNewEditBrand(AddBrand addBrand)
        {
            InitializeComponent();
            _addBrand = addBrand;
        }

        public void SetInfo(Brand brand)
        {
            Text = "Editar Marca";
            this._id = brand.Id;
            tBBrandName.Text = brand.Name;
        }

        private async void BtBrandSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_id == 0)
                {
                    await Add();
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task Add()
        {
            string name = tBBrandName.Text.Trim();
            await _addBrand.ExecuteAsync(new Brand() { Name = name });
            this.Close();
        }
    }
}
