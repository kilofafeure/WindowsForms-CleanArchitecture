using ApplicationBusiness;
using ApplicationBusiness.Interfaces;
using Entities;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsCleanArchitecture
{
    public partial class FormNewEditBeer : Form
    {
        private readonly IRepository<Brand> _brandRepository;
        private readonly AddBeer _addBeer;
        private readonly EditBeer _editBeer;
        private Beer? _beer = null;
        private sealed record BrandSelectionOption(int? Id, string Name);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Beer Beer
        {
            set
            {
                _beer = value;
            }
        }

        public FormNewEditBeer(IRepository<Brand> brandRepository, AddBeer addBeer, EditBeer editBeer)
        {
            InitializeComponent();
            _brandRepository = brandRepository;
            _addBeer = addBeer;
            _editBeer = editBeer;
        }

        private async void FormNewEditBeer_Load(object sender, EventArgs e)
        {
            await ChangeData();
        }

        private async Task ChangeData()
        {
            var brandOptions = (await _brandRepository.GetAllAsync())
                .Select(brand => new BrandSelectionOption(brand.Id, brand.Name))
                .Prepend(new BrandSelectionOption(null, "No brand"))
                .ToList();

            cboBrand.DisplayMember = nameof(BrandSelectionOption.Name);
            cboBrand.ValueMember = nameof(BrandSelectionOption.Id);
            cboBrand.DataSource = brandOptions;
            cboBrand.SelectedIndex = 0;

            if (_beer is null)
                return;

            tBBeerName.Text = _beer.Name;
            maskedTextBox1.Text = _beer.Alcohol.ToString(CultureInfo.CurrentCulture);

            if (_beer.BrandId.HasValue)
                cboBrand.SelectedValue = _beer.BrandId.Value;
        }

        private async void BtBeerSave_Click(object sender, EventArgs e)
        {
            var saveButton = (Button)sender;
            saveButton.Enabled = false;

            try
            {
                if (!decimal.TryParse(maskedTextBox1.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var alcohol))
                {
                    MessageBox.Show(
                        this,
                        "Enter a valid alcohol percentage.",
                        "Invalid value",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var beer = _beer ?? new Beer
                {
                    Name = string.Empty
                };

                beer.Name = tBBeerName.Text.Trim();
                beer.BrandId = cboBrand.SelectedValue is int brandId
                    ? brandId
                    : null;
                beer.Alcohol = alcohol;

                if (_beer is null)
                    await _addBeer.ExecuteAsync(beer);
                else
                    await _editBeer.ExecuteAsync(beer);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Beer could not be saved",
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
