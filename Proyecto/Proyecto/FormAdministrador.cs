﻿﻿﻿﻿using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FormAdministrador : Form
    {
        public FormAdministrador()
        {
            InitializeComponent();
            CargarUsuarios();
            CargarModulos();
            CargarPreguntas();
        }

        private void CargarUsuarios()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT id, nombre, rol, puntos FROM usuarios", con);
                da.Fill(dt);
            }
            dgvUsuarios.DataSource = dt;
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            FormUsuarioDialog dlg = new FormUsuarioDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    string sql = "INSERT INTO usuarios (nombre, clave, rol, puntos) VALUES (@nom, @cla, @rol, 0)";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@nom", dlg.Nombre);
                    cmd.Parameters.AddWithValue("@cla", dlg.Clave);
                    cmd.Parameters.AddWithValue("@rol", dlg.Rol);
                    cmd.ExecuteNonQuery();
                }
                CargarUsuarios();
            }
        }

        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["id"].Value);
            if (MessageBox.Show("¿Eliminar usuario?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM usuarios WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                CargarUsuarios();
            }
        }

        private void CargarModulos()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT id, nombre_es, nombre_en FROM modulos", con);
                da.Fill(dt);
            }
            dgvModulos.DataSource = dt;
        }

        private void btnAgregarModulo_Click(object sender, EventArgs e)
        {
            FormModuloDialog dlg = new FormModuloDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    string sql = "INSERT INTO modulos (nombre_es, nombre_en) VALUES (@es, @en)";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@es", dlg.NombreEs);
                    cmd.Parameters.AddWithValue("@en", dlg.NombreEn);
                    cmd.ExecuteNonQuery();

                    long nuevoModuloId = cmd.LastInsertedId;
                    if (MessageBox.Show("¿Desea generar automáticamente 3 preguntas de ejemplo para este módulo?", "Preguntas iniciales", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        GenerarTresPreguntasParaModulo((int)nuevoModuloId);
                        CargarPreguntas();
                    }
                }
                CargarModulos();
            }
        }

        private void GenerarTresPreguntasParaModulo(int moduloId)
        {
            string moduloNombre = "";
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT nombre_es FROM modulos WHERE id = @id", con);
                cmd.Parameters.AddWithValue("@id", moduloId);
                object resultado = cmd.ExecuteScalar();
                if (resultado != null)
                    moduloNombre = resultado.ToString();
                else
                    moduloNombre = "Módulo";
            }

            Random rnd = new Random();

            for (int i = 1; i <= 3; i++)
            {
                string textoEs = "Pregunta ejemplo " + i + " para " + moduloNombre;
                string textoEn = "Example question " + i + " for " + moduloNombre;

                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    string sqlP = "INSERT INTO preguntas (modulo_id, texto_es, texto_en, imagen_url) VALUES (@mod, @es, @en, NULL)";
                    MySqlCommand cmdP = new MySqlCommand(sqlP, con);
                    cmdP.Parameters.AddWithValue("@mod", moduloId);
                    cmdP.Parameters.AddWithValue("@es", textoEs);
                    cmdP.Parameters.AddWithValue("@en", textoEn);
                    cmdP.ExecuteNonQuery();
                    long preguntaId = cmdP.LastInsertedId;

                    int posCorrecta = rnd.Next(0, 4);
                    for (int op = 0; op < 4; op++)
                    {
                        bool esCorrecta = (op == posCorrecta);
                        string textoOpcionEs = "";
                        string textoOpcionEn = "";
                        if (esCorrecta)
                        {
                            textoOpcionEs = "Opción correcta " + i;
                            textoOpcionEn = "Correct option " + i;
                        }
                        else
                        {
                            textoOpcionEs = "Opción incorrecta " + i + "-" + (op + 1);
                            textoOpcionEn = "Incorrect option " + i + "-" + (op + 1);
                        }
                        InsertarOpcion(con, preguntaId, textoOpcionEs, textoOpcionEn, esCorrecta);
                    }
                }
            }
        }

        private void InsertarOpcion(MySqlConnection con, long preguntaId, string textoEs, string textoEn, bool esCorrecta)
        {
            string sql = "INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES (@pid, @es, @en, @cor)";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pid", preguntaId);
            cmd.Parameters.AddWithValue("@es", textoEs);
            cmd.Parameters.AddWithValue("@en", textoEn);
            cmd.Parameters.AddWithValue("@cor", esCorrecta);
            cmd.ExecuteNonQuery();
        }

        private void btnEliminarModulo_Click(object sender, EventArgs e)
        {
            if (dgvModulos.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvModulos.CurrentRow.Cells["id"].Value);
            if (MessageBox.Show("¿Eliminar módulo? Se eliminarán sus preguntas.", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();

                    string sqlOpciones = @"DELETE opciones 
                                           FROM opciones 
                                           INNER JOIN preguntas ON opciones.pregunta_id = preguntas.id 
                                           WHERE preguntas.modulo_id = @id";
                    MySqlCommand cmdOpc = new MySqlCommand(sqlOpciones, con);
                    cmdOpc.Parameters.AddWithValue("@id", id);
                    cmdOpc.ExecuteNonQuery();

                    MySqlCommand cmdPreg = new MySqlCommand("DELETE FROM preguntas WHERE modulo_id = @id", con);
                    cmdPreg.Parameters.AddWithValue("@id", id);
                    cmdPreg.ExecuteNonQuery();

                    MySqlCommand cmdMod = new MySqlCommand("DELETE FROM modulos WHERE id = @id", con);
                    cmdMod.Parameters.AddWithValue("@id", id);
                    cmdMod.ExecuteNonQuery();
                }
                CargarModulos();
                CargarPreguntas();
            }
        }

        private void btnGenerarPreguntas_Click(object sender, EventArgs e)
        {
            if (dgvModulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un módulo primero.");
                return;
            }

            int moduloId = Convert.ToInt32(dgvModulos.CurrentRow.Cells["id"].Value);
            string moduloNombre = dgvModulos.CurrentRow.Cells["nombre_es"].Value.ToString();

            int count = 0;
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM preguntas WHERE modulo_id = @id", con);
                cmd.Parameters.AddWithValue("@id", moduloId);
                count = Convert.ToInt32(cmd.ExecuteScalar());
            }

            if (count >= 3)
            {
                MessageBox.Show("Este módulo ya tiene al menos 3 preguntas. No se agregarán más.");
                return;
            }

            Random rnd = new Random();

            for (int i = 1; i <= 3; i++)
            {
                string textoEs = "Pregunta ejemplo " + i + " para " + moduloNombre;
                string textoEn = "Example question " + i + " for " + moduloNombre;

                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    string sqlP = "INSERT INTO preguntas (modulo_id, texto_es, texto_en, imagen_url) VALUES (@mod, @es, @en, NULL)";
                    MySqlCommand cmdP = new MySqlCommand(sqlP, con);
                    cmdP.Parameters.AddWithValue("@mod", moduloId);
                    cmdP.Parameters.AddWithValue("@es", textoEs);
                    cmdP.Parameters.AddWithValue("@en", textoEn);
                    cmdP.ExecuteNonQuery();
                    long preguntaId = cmdP.LastInsertedId;

                    int posCorrecta = rnd.Next(0, 4);
                    for (int op = 0; op < 4; op++)
                    {
                        bool esCorrecta = (op == posCorrecta);
                        string textoOpcionEs = "";
                        string textoOpcionEn = "";
                        if (esCorrecta)
                        {
                            textoOpcionEs = "Opción correcta " + i;
                            textoOpcionEn = "Correct option " + i;
                        }
                        else
                        {
                            textoOpcionEs = "Opción incorrecta " + i + "-" + (op + 1);
                            textoOpcionEn = "Incorrect option " + i + "-" + (op + 1);
                        }
                        InsertarOpcion(con, preguntaId, textoOpcionEs, textoOpcionEn, esCorrecta);
                    }
                }
            }

            MessageBox.Show("Se agregaron 3 preguntas de ejemplo al módulo.");
            CargarPreguntas();
        }

        private void CargarPreguntas()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = db.Conectar())
            {
                con.Open();
                string sql = @"SELECT p.id, m.nombre_es AS modulo, p.texto_es, p.texto_en, p.imagen_url 
                               FROM preguntas p JOIN modulos m ON p.modulo_id = m.id";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                da.Fill(dt);
            }
            dgvPreguntas.DataSource = dt;
        }

        private void btnAgregarPregunta_Click(object sender, EventArgs e)
        {
            FormPreguntaDialog dlg = new FormPreguntaDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    string sqlP = "INSERT INTO preguntas (modulo_id, texto_es, texto_en, imagen_url) VALUES (@mod, @es, @en, @img)";
                    MySqlCommand cmdP = new MySqlCommand(sqlP, con);
                    cmdP.Parameters.AddWithValue("@mod", dlg.ModuloId);
                    cmdP.Parameters.AddWithValue("@es", dlg.TextoEs);
                    cmdP.Parameters.AddWithValue("@en", dlg.TextoEn);
                    cmdP.Parameters.AddWithValue("@img", dlg.ImagenUrl);
                    cmdP.ExecuteNonQuery();
                    long idPregunta = cmdP.LastInsertedId;

                    foreach (var op in dlg.Opciones)
                    {
                        string sqlO = "INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES (@pid, @es, @en, @cor)";
                        MySqlCommand cmdO = new MySqlCommand(sqlO, con);
                        cmdO.Parameters.AddWithValue("@pid", idPregunta);
                        cmdO.Parameters.AddWithValue("@es", op.TextoEs);
                        cmdO.Parameters.AddWithValue("@en", op.TextoEn);
                        cmdO.Parameters.AddWithValue("@cor", op.EsCorrecta);
                        cmdO.ExecuteNonQuery();
                    }
                }
                CargarPreguntas();
            }
        }

        private void btnEliminarPregunta_Click(object sender, EventArgs e)
        {
            if (dgvPreguntas.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvPreguntas.CurrentRow.Cells["id"].Value);
            if (MessageBox.Show("¿Eliminar pregunta?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection con = db.Conectar())
                {
                    con.Open();
                    MySqlCommand cmdOpc = new MySqlCommand("DELETE FROM opciones WHERE pregunta_id = @id", con);
                    cmdOpc.Parameters.AddWithValue("@id", id);
                    cmdOpc.ExecuteNonQuery();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM preguntas WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                CargarPreguntas();
            }
        }
    }
}