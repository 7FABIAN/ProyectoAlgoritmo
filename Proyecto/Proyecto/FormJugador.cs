using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FormJugador : Form
    {
        private int puntajeTotal = 0;

        public FormJugador()
        {
            InitializeComponent();
            cmbIdioma.SelectedIndex = 0;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            CargarPuntaje();
        }

        public void ActualizarPuntaje()
        {
            CargarPuntaje();
        }

        private void CargarPuntaje()
        {
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT puntos FROM usuarios WHERE id = @id", con);
                cmd.Parameters.AddWithValue("@id", Sesion.IdUsuario);
                puntajeTotal = Convert.ToInt32(cmd.ExecuteScalar());
                lblPuntaje.Text = "Puntuación: " + puntajeTotal;
            }
        }

        private void btnVerModulos_Click(object sender, EventArgs e)
        {
            Sesion.Idioma = (cmbIdioma.SelectedItem.ToString() == "Español") ? "es" : "en";
            FormModulos f = new FormModulos();
            f.Owner = this;
            f.Show();
            this.Hide();
        }

        private void Button1Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Cerrar sesión?", "Salir", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // CORRECCIÓN: reemplazar Owner?.Show() por verificación explícita
                if (this.Owner != null)
                    this.Owner.Show();
                this.Close();
            }
        }
        
        void CmbIdiomaSelectedIndexChanged(object sender, EventArgs e)
        {
        	
        }
    }
}