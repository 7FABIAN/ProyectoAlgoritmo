using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FormPreguntaDialog : Form
    {
        public int ModuloId { get; private set; }
        public string TextoEs { get; private set; }
        public string TextoEn { get; private set; }
        public string ImagenUrl { get; private set; }
        public List<OpcionTemp> Opciones { get; private set; }

        public FormPreguntaDialog()
        {
            InitializeComponent();
            // CREAR COLUMNAS DEL DataGridView AQUÍ (evita errores del diseñador)
            ConfigurarColumnasDataGridView();
            Opciones = new List<OpcionTemp>();
            CargarModulos();
            AgregarFilasOpciones();
        }

        private void ConfigurarColumnasDataGridView()
        {
            // Limpiar columnas existentes (por si acaso)
            dgvOpciones.Columns.Clear();

            // Columna para texto en español
            DataGridViewTextBoxColumn colEs = new DataGridViewTextBoxColumn();
            colEs.HeaderText = "Texto (Español)";
            colEs.Name = "colEs";
            colEs.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Columna para texto en inglés
            DataGridViewTextBoxColumn colEn = new DataGridViewTextBoxColumn();
            colEn.HeaderText = "Texto (English)";
            colEn.Name = "colEn";
            colEn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Columna para indicar si es correcta
            DataGridViewCheckBoxColumn colCorrecta = new DataGridViewCheckBoxColumn();
            colCorrecta.HeaderText = "¿Correcta?";
            colCorrecta.Name = "colCorrecta";
            colCorrecta.Width = 80;
            colCorrecta.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            // Agregar columnas al DataGridView
            dgvOpciones.Columns.AddRange(new DataGridViewColumn[] { colEs, colEn, colCorrecta });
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
            cmbModulo.DisplayMember = "nombre_es";
            cmbModulo.ValueMember = "id";
            cmbModulo.DataSource = dt;
        }

        private void AgregarFilasOpciones()
        {
            dgvOpciones.Rows.Clear();
            for (int i = 0; i < 4; i++)
                dgvOpciones.Rows.Add("", "", false);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cmbModulo.SelectedValue == null || string.IsNullOrWhiteSpace(txtTextoEs.Text) || string.IsNullOrWhiteSpace(txtTextoEn.Text))
            {
                MessageBox.Show("Complete módulo y texto de la pregunta.");
                return;
            }

            bool hayCorrecta = false;
            Opciones.Clear();
            foreach (DataGridViewRow row in dgvOpciones.Rows)
            {
                if (row.IsNewRow) continue;
                string es = row.Cells[0].Value == null ? "" : row.Cells[0].Value.ToString();
                string en = row.Cells[1].Value == null ? "" : row.Cells[1].Value.ToString();
                bool correcta = row.Cells[2].Value is bool && (bool)row.Cells[2].Value;

                if (string.IsNullOrWhiteSpace(es) || string.IsNullOrWhiteSpace(en))
                {
                    MessageBox.Show("Todas las opciones deben tener texto en ambos idiomas.");
                    return;
                }
                if (correcta) hayCorrecta = true;
                Opciones.Add(new OpcionTemp { TextoEs = es, TextoEn = en, EsCorrecta = correcta });
            }

            if (!hayCorrecta)
            {
                MessageBox.Show("Debe seleccionar al menos una opción como correcta.");
                return;
            }

            ModuloId = (int)cmbModulo.SelectedValue;
            TextoEs = txtTextoEs.Text.Trim();
            TextoEn = txtTextoEn.Text.Trim();
            ImagenUrl = txtImagenUrl.Text.Trim();
            if (string.IsNullOrEmpty(ImagenUrl)) ImagenUrl = null;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    public class OpcionTemp
    {
        public string TextoEs { get; set; }
        public string TextoEn { get; set; }
        public bool EsCorrecta { get; set; }
    }
}