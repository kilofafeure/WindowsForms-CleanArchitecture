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
        private const string EditButtonColumnName = "btEdit";
        private const string DeleteButtonColumnName = "btDelete";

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
            AddColumns();
        }

        private async void BtNewBrand_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormNewEditBrand>();
            frm.ShowDialog();
            await RefreshGrid();
        }

        private void AddColumns()
        {
            AddButtonColumn(EditButtonColumnName, "Editar", Color.Blue, Color.Navy);
            AddButtonColumn(DeleteButtonColumnName, "Borrar", Color.Red, Color.Firebrick);
        }

        private void AddButtonColumn(
            string name,
            string text,
            Color backColor,
            Color selectionBackColor)
        {
            if (DataGridBrand.Columns.Contains(name))
                return;

            DataGridBrand.Columns.Add(new DataGridViewButtonColumn
            {
                Name = name,
                Text = text,
                HeaderText = string.Empty,
                UseColumnTextForButtonValue = true,
                Width = 80,
                FlatStyle = FlatStyle.Flat,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = backColor,
                    ForeColor = Color.White,
                    SelectionBackColor = selectionBackColor,
                    SelectionForeColor = Color.White,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                }
            });
        }

        private async void DataGridBrand_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int idRow = Convert.ToInt32(DataGridBrand.Rows[e.RowIndex].Cells["Id"].Value);
            string type = DataGridBrand.Columns[e.ColumnIndex].Name;

            switch (type)
            {
                case EditButtonColumnName:
                    await EditRow(idRow);
                    break;
                case DeleteButtonColumnName:
                    string brandName = Convert.ToString(DataGridBrand.Rows[e.RowIndex].Cells["Name"].Value) ?? "";
                    await DeleteRow(idRow, brandName);
                    break;
                default:
                    break;
            }
        }

        private async Task EditRow(int idRow)
        {
            var brand = await _repository.GetByIdAsync(idRow);

            if (brand is null)
            {
                MessageBox.Show(
                    this,
                    "Selected brand not found.",
                    "Brand not found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var frm = _serviceProvider.GetRequiredService<FormNewEditBrand>();
            frm.SetInfo(brand);

            if (frm.ShowDialog(this) == DialogResult.OK)
                await RefreshGrid();
        }

        private async Task DeleteRow(int idRow, string brandName)
        {
            var confirm = MessageBox.Show(
                this,
                $"Are you sure you want to delete the brand {brandName}?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            if (!await _repository.DeleteAsync(idRow))
            {
                MessageBox.Show(
                    this,
                    "Selected brand not found.",
                    "Brand not found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await RefreshGrid();
        }
    }
}
