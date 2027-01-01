using ApplicationBusiness.Interfaces;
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
    }
}
