using ApplicationBusiness.Interfaces;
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
    public partial class FormBeer : Form
    {
        private readonly IBeerRepository _repository;
        private readonly IServiceProvider _serviceProvider;
        private const string EditButtonColumnName = "btEdit";
        private const string DeleteButtonColumnName = "btDelete";

        public FormBeer(IBeerRepository repository, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _repository = repository;
            _serviceProvider = serviceProvider;
        }

        private async void FormBeer_Load(object sender, EventArgs e)
        {
            await RefreshGrid();
            AddColumns();
        }

        private async Task RefreshGrid()
        {
            var beers = await _repository.GetAllAsync();
            DataGridBeer.DataSource = beers;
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
            if (DataGridBeer.Columns.Contains(name))
                return;

            DataGridBeer.Columns.Add(new DataGridViewButtonColumn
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

        private async void DataGridBeer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int idRow = Convert.ToInt32(DataGridBeer.Rows[e.RowIndex].Cells["Id"].Value);
            string type = DataGridBeer.Columns[e.ColumnIndex].Name;

            switch (type)
            {
                case EditButtonColumnName:
                    await EditRow(idRow);
                    break;
                case DeleteButtonColumnName:
                    string beerName = Convert.ToString(DataGridBeer.Rows[e.RowIndex].Cells["Name"].Value) ?? "";
                    await DeleteRow(idRow, beerName);
                    break;
                default:
                    break;
            }
        }

        private async Task EditRow(int idRow)
        {
            var beer = await _repository.GetByIdAsync(idRow);

            if (beer is null)
            {
                MessageBox.Show(
                    this,
                    "Selected beer not found.",
                    "Beer not found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            //using var frm = _serviceProvider.GetRequiredService<FormNewEditBrand>();
            //frm.SetInfo(beer);

            //if (frm.ShowDialog(this) == DialogResult.OK)
            await RefreshGrid();
        }

        private async Task DeleteRow(int idRow, string beerName)
        {
            var confirm = MessageBox.Show(
                this,
                $"Are you sure you want to delete the beer {beerName}?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            if (!await _repository.DeleteAsync(idRow))
            {
                MessageBox.Show(
                    this,
                    "Selected beer not found.",
                    "Beer not found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await RefreshGrid();
        }

        private async void BtNewBeer_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormNewEditBeer>();
            frm.ShowDialog(this);
            await RefreshGrid();
        }
    }
}
