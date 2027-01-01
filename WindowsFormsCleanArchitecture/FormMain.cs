using Microsoft.Extensions.DependencyInjection;

namespace WindowsFormsCleanArchitecture
{
    public partial class FormMain : Form
    {
        private readonly IServiceProvider _serviceProvider;

        public FormMain(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void MarcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //var frm = new FormBrand();
            //frm.ShowDialog();
            //MessageBox.Show("Se cerró el formulario de marcas");
            var frm = _serviceProvider.GetRequiredService<FormBrand>();
            frm.ShowDialog();
        }

        private void BeersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormBeer>();
            frm.ShowDialog();
        }
    }
}
