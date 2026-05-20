using System;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class FormUsuarioDialog : Form
    {
        public string Nombre { get; private set; }
        public string Clave { get; private set; }
        public string Rol { get; private set; }

        public FormUsuarioDialog()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtClave.Text) || cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }
            Nombre = txtNombre.Text.Trim();
            Clave = txtClave.Text.Trim();
            Rol = cmbRol.SelectedItem.ToString();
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