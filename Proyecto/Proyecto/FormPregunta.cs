﻿using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FormPregunta : Form
    {
        private int moduloId;
        private string moduloNombre;
        private List<Pregunta> preguntas;
        private int indiceActual = 0;
        private int puntajeActual;

        public FormPregunta(int moduloId)
        {
            InitializeComponent();
            this.moduloId = moduloId;

            // Aseguramos que el PictureBox no deforme las imágenes
            if (picImagen1 != null)
            {
                picImagen1.SizeMode = PictureBoxSizeMode.Zoom;
            }

            // --- CORRECCIÓN CRÍTICA: Vinculación manual de eventos Click ---
            AsignarEventosBotones();

            CargarModuloNombre();
            CargarPuntajeActual();
            CargarPreguntas();
            MostrarPregunta();
        }

        private void AsignarEventosBotones()
        {
            // Vinculamos dinámicamente el método OpcionClick a cada botón nuevo
            if (btnOp11 != null) btnOp11.Click += new EventHandler(OpcionClick);
            if (btnOp21 != null) btnOp21.Click += new EventHandler(OpcionClick);
            if (btnOp31 != null) btnOp31.Click += new EventHandler(OpcionClick);
            if (btnOp41 != null) btnOp41.Click += new EventHandler(OpcionClick);
        }

        private void CargarModuloNombre()
        {
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                string query = "SELECT nombre_es FROM modulos WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", moduloId);
                object resultado = cmd.ExecuteScalar();
                moduloNombre = (resultado != null) ? resultado.ToString() : "";
            }
        }

        private void CargarPuntajeActual()
        {
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT puntos FROM usuarios WHERE id = @id", con);
                cmd.Parameters.AddWithValue("@id", Sesion.IdUsuario);
                puntajeActual = Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void CargarPreguntas()
        {
            preguntas = new List<Pregunta>();
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                string query = "SELECT id, texto_es, texto_en, imagen_url FROM preguntas WHERE modulo_id = @modId";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@modId", moduloId);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pregunta p = new Pregunta();
                        p.Id = reader.GetInt32(0);
                        p.Texto = (Sesion.Idioma == "es") ? reader.GetString(1) : reader.GetString(2);
                        p.ImagenUrl = reader.IsDBNull(3) ? null : reader.GetString(3);
                        preguntas.Add(p);
                    }
                }

                foreach (var p in preguntas)
                {
                    MySqlCommand cmdOpc = new MySqlCommand("SELECT id, texto_es, texto_en, es_correcta FROM opciones WHERE pregunta_id = @pid", con);
                    cmdOpc.Parameters.AddWithValue("@pid", p.Id);
                    using (MySqlDataReader dr = cmdOpc.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Opcion op = new Opcion();
                            op.Id = dr.GetInt32(0);
                            op.Texto = (Sesion.Idioma == "es") ? dr.GetString(1) : dr.GetString(2);
                            op.EsCorrecta = dr.GetBoolean(3);
                            op.TextoCorrecto = (Sesion.Idioma == "es") ? dr.GetString(1) : dr.GetString(2);
                            p.Opciones.Add(op);
                        }
                    }
                }
            }
        }

        private void MostrarPregunta()
        {
            // Validar que los botones existan en la interfaz
            if (btnOp11 == null || btnOp21 == null || btnOp31 == null || btnOp41 == null)
            {
                MessageBox.Show("Error de inicialización de los botones. Revise los nombres en el diseño.");
                this.Close();
                return;
            }

            if (indiceActual >= preguntas.Count)
            {
                MessageBox.Show("¡Módulo completado! :)");
                
                if (this.Owner != null && this.Owner is FormModulos)
                {
                    FormModulos modulos = (FormModulos)this.Owner;
                    if (modulos.Owner != null && modulos.Owner is FormJugador)
                    {
                        ((FormJugador)modulos.Owner).ActualizarPuntaje();
                    }
                }
                
                if (this.Owner != null)
                    this.Owner.Show();
                this.Close();
                return;
            }

            Pregunta p = preguntas[indiceActual];
            lblPregunta1.Text = p.Texto;

            // --- LOGICA DE IMÁGENES SEGURA Y FLEXIBLE ---
            if (picImagen1 != null)
            {
                if (!string.IsNullOrEmpty(p.ImagenUrl))
                {
                    try
                    {
                        // Busca la imagen de forma relativa a la carpeta de ejecución bin/Debug/
                        string rutaCompleta = System.IO.Path.Combine(Application.StartupPath, p.ImagenUrl);

                        if (System.IO.File.Exists(rutaCompleta))
                        {
                            picImagen1.Image = Image.FromFile(rutaCompleta);
                        }
                        else
                        {
                            picImagen1.Load(p.ImagenUrl); // Por si es una URL web
                        }
                        picImagen1.Visible = true;
                        picImagen1.BringToFront(); // Evita que quede escondida detrás del fondo
                    }
                    catch
                    {
                        picImagen1.Image = null;
                        picImagen1.Visible = false;
                    }
                }
                else
                {
                    picImagen1.Image = null;
                    picImagen1.Visible = false;
                }
            }

            // Forzar a la ventana a redibujarse para que no desaparezca la interfaz
            this.Refresh();

            // Cargar datos en los botones
            var botones = new[] { btnOp11, btnOp21, btnOp31, btnOp41 };
            for (int i = 0; i < p.Opciones.Count && i < botones.Length; i++)
            {
                botones[i].Text = p.Opciones[i].Texto;
                botones[i].Tag = p.Opciones[i];
                botones[i].Visible = true;
            }
            for (int i = p.Opciones.Count; i < botones.Length; i++)
            {
                botones[i].Visible = false;
            }
        }

        private void OpcionClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            
            Opcion op = btn.Tag as Opcion;
            if (op == null) return;

            int cambio = op.EsCorrecta ? 10 : -5;
            int nuevoPuntaje = puntajeActual + cambio;
            if (nuevoPuntaje < 0) nuevoPuntaje = 0;

            try
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand("UPDATE usuarios SET puntos = @puntos WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@puntos", nuevoPuntaje);
                    cmd.Parameters.AddWithValue("@id", Sesion.IdUsuario);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar puntos: " + ex.Message);
            }

            puntajeActual = nuevoPuntaje;

            string mensaje = op.EsCorrecta ? "¡Correcto! +10 puntos" : "Incorrecto. -5 puntos.";
            MessageBox.Show(mensaje);
            
            indiceActual++;
            MostrarPregunta();
        }

        private void FormPregunta_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.Owner != null)
                this.Owner.Show();
        }
    }

    public class Pregunta
    {
        public int Id;
        public string Texto;
        public string ImagenUrl;
        public List<Opcion> Opciones = new List<Opcion>();
    }

    public class Opcion
    {
        public int Id;
        public string Texto;
        public bool EsCorrecta;
        public string TextoCorrecto;
    }
}