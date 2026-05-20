﻿﻿using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FormModulos : Form
    {
        public FormModulos()
        {
            InitializeComponent();
            this.Load += FormModulos_Load;
            this.FormClosed += FormModulos_FormClosed;
        }

        private void FormModulos_Load(object sender, EventArgs e)
        {
            CargarBotones();
        }

        private void FormModulos_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Al cerrar FormModulos, actualizar puntaje y mostrar el dueño (FormJugador)
            if (this.Owner != null && this.Owner is FormJugador)
            {
                ((FormJugador)this.Owner).ActualizarPuntaje();
                this.Owner.Show();
            }
        }

        private void CargarBotones()
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    string query = "SELECT id, nombre_es, nombre_en FROM modulos";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay módulos en la base de datos. Contacte al administrador.");
                return;
            }

            // Eliminar botones dinámicos anteriores
            for (int i = this.Controls.Count - 1; i >= 0; i--)
            {
                if (this.Controls[i] is Button && ((Button)this.Controls[i]).Name.StartsWith("btnModulo"))
                {
                    this.Controls.RemoveAt(i);
                }
            }

            int y = 120; // Posición Y inicial (debajo del título)
            int espaciado = 55;
            int anchoBoton = 320;
            int altoBoton = 40;
            int x = (this.ClientSize.Width - anchoBoton) / 2;
            if (x < 10) x = 10;

            foreach (DataRow row in dt.Rows)
            {
                Button btn = new Button();
                btn.Name = "btnModulo_" + row["id"].ToString();
                if (Sesion.Idioma == "es")
                    btn.Text = row["nombre_es"].ToString();
                else
                    btn.Text = row["nombre_en"].ToString();
                btn.Tag = row["id"];
                btn.Size = new Size(anchoBoton, altoBoton);
                btn.Location = new Point(x, y);
                btn.BackColor = Color.LightSteelBlue;
                btn.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.DarkBlue;
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += BtnModulo_Click;
                this.Controls.Add(btn);
                y += espaciado;
            }
        }

        private void BtnModulo_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            int moduloId = (int)btn.Tag;

            int countPreguntas = 0;
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM preguntas WHERE modulo_id = @id", con);
                cmd.Parameters.AddWithValue("@id", moduloId);
                countPreguntas = Convert.ToInt32(cmd.ExecuteScalar());
            }

            // Se requieren al menos 3 preguntas para jugar
            if (countPreguntas < 3)
            {
                MessageBox.Show("Este módulo necesita al menos 3 preguntas para poder jugar. Contacte al administrador.");
                return;
            }

            FormPregunta f = new FormPregunta(moduloId);
            f.Owner = this;
            f.Show();
            this.Hide();
        }

        // Botón Atrás: regresa al formulario jugador
        private void btnAtras_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
                this.Owner.Show();
            this.Close();
        }

        // Botón Cerrar programa: cierra toda la aplicación
        private void btnCerrarPrograma_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}