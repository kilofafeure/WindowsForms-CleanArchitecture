using ApplicationBusiness.Interfaces;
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
    public partial class FormBrand : Form
    {
        private readonly IBrandRepository _repository;

        public FormBrand(IBrandRepository repository)
        {
            InitializeComponent();
            _repository = repository;
        }

        private async Task RefreshGrid()
        {
            var brands = await _repository.GetAllAsync();
            DataGridBrand.DataSource = brands;
        }

        private async void FormBrand_Load(object sender, EventArgs e)
        {
            await RefreshGrid();
        }
    }
}
