using ApplicationBusiness.Interfaces;
using Entities;
using Microsoft.Extensions.DependencyInjection;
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
        private readonly IServiceProvider _serviceProvider;

        public FormBrand(IBrandRepository repository, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _repository = repository;
            _serviceProvider = serviceProvider;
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

        private async void BtNewBrand_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormNewEditBrand>();
            frm.ShowDialog();
            await RefreshGrid();
        }
    }
}
