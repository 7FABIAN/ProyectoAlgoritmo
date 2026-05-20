using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        void BtnloginClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtClave.Text))
            {
                MessageBox.Show("Por favor, llene todos los campos.");
                return;
            }

            string query = "SELECT id, rol FROM usuarios WHERE nombre=@user AND clave=@pass";
            using (MySqlConnection conexion = db.Conectar())
            using (MySqlCommand comando = new MySqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@user", txtUsuario.Text);
                comando.Parameters.AddWithValue("@pass", txtClave.Text);
                conexion.Open();
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Sesion.IdUsuario = reader.GetInt32(0);
                        string rol = reader.GetString(1);

                        if (rol == "Administrador")
                        {
                            MessageBox.Show("Bienvenido Administrador");
                            FormAdministrador f = new FormAdministrador();
                            f.Owner = this;
                            f.Show();
                            this.Hide();
                        }
                        else if (rol == "Jugador")
                        {
                            MessageBox.Show("Bienvenido Jugador");
                            FormJugador f = new FormJugador();
                            f.Owner = this;
                            f.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Usuario o clave incorrectos.");
                    }
                }
            }
        }

        void CheckmostrarcontraCheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !checkmostrarcontra.Checked;
        }
    }
}