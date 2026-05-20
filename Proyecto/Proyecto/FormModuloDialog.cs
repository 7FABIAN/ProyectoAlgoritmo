using System;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class FormModuloDialog : Form
    {
        public string NombreEs { get; private set; }
        public string NombreEn { get; private set; }

        public FormModuloDialog()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEs.Text) || string.IsNullOrWhiteSpace(txtEn.Text))
            {
                MessageBox.Show("Complete ambos nombres.");
                return;
            }
            NombreEs = txtEs.Text.Trim();
            NombreEn = txtEn.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}