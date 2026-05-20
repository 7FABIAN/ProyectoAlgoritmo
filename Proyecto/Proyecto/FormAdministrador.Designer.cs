namespace Proyecto
{
    partial class FormAdministrador
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
        	System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdministrador));
        	this.tabControl1 = new System.Windows.Forms.TabControl();
        	this.tabUsuarios = new System.Windows.Forms.TabPage();
        	this.dgvUsuarios = new System.Windows.Forms.DataGridView();
        	this.btnAgregarUsuario = new System.Windows.Forms.Button();
        	this.btnEliminarUsuario = new System.Windows.Forms.Button();
        	this.pictureBox1 = new System.Windows.Forms.PictureBox();
        	this.tabModulos = new System.Windows.Forms.TabPage();
        	this.dgvModulos = new System.Windows.Forms.DataGridView();
        	this.btnAgregarModulo = new System.Windows.Forms.Button();
        	this.btnEliminarModulo = new System.Windows.Forms.Button();
        	this.btnGenerarPreguntas = new System.Windows.Forms.Button();
        	this.tabPreguntas = new System.Windows.Forms.TabPage();
        	this.dgvPreguntas = new System.Windows.Forms.DataGridView();
        	this.btnAgregarPregunta = new System.Windows.Forms.Button();
        	this.btnEliminarPregunta = new System.Windows.Forms.Button();
        	this.tabControl1.SuspendLayout();
        	this.tabUsuarios.SuspendLayout();
        	((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
        	((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
        	this.tabModulos.SuspendLayout();
        	((System.ComponentModel.ISupportInitialize)(this.dgvModulos)).BeginInit();
        	this.tabPreguntas.SuspendLayout();
        	((System.ComponentModel.ISupportInitialize)(this.dgvPreguntas)).BeginInit();
        	this.SuspendLayout();
        	// 
        	// tabControl1
        	// 
        	this.tabControl1.Controls.Add(this.tabUsuarios);
        	this.tabControl1.Controls.Add(this.tabModulos);
        	this.tabControl1.Controls.Add(this.tabPreguntas);
        	this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
        	this.tabControl1.Location = new System.Drawing.Point(0, 0);
        	this.tabControl1.Name = "tabControl1";
        	this.tabControl1.SelectedIndex = 0;
        	this.tabControl1.Size = new System.Drawing.Size(684, 461);
        	this.tabControl1.TabIndex = 0;
        	// 
        	// tabUsuarios
        	// 
        	this.tabUsuarios.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabUsuarios.BackgroundImage")));
        	this.tabUsuarios.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        	this.tabUsuarios.Controls.Add(this.dgvUsuarios);
        	this.tabUsuarios.Controls.Add(this.btnAgregarUsuario);
        	this.tabUsuarios.Controls.Add(this.btnEliminarUsuario);
        	this.tabUsuarios.Controls.Add(this.pictureBox1);
        	this.tabUsuarios.Location = new System.Drawing.Point(4, 22);
        	this.tabUsuarios.Name = "tabUsuarios";
        	this.tabUsuarios.Padding = new System.Windows.Forms.Padding(3);
        	this.tabUsuarios.Size = new System.Drawing.Size(676, 435);
        	this.tabUsuarios.TabIndex = 0;
        	this.tabUsuarios.Text = "Usuarios";
        	// 
        	// dgvUsuarios
        	// 
        	this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        	this.dgvUsuarios.Location = new System.Drawing.Point(38, 31);
        	this.dgvUsuarios.Name = "dgvUsuarios";
        	this.dgvUsuarios.Size = new System.Drawing.Size(604, 315);
        	this.dgvUsuarios.TabIndex = 0;
        	// 
        	// btnAgregarUsuario
        	// 
        	this.btnAgregarUsuario.Location = new System.Drawing.Point(230, 362);
        	this.btnAgregarUsuario.Name = "btnAgregarUsuario";
        	this.btnAgregarUsuario.Size = new System.Drawing.Size(100, 30);
        	this.btnAgregarUsuario.TabIndex = 1;
        	this.btnAgregarUsuario.Text = "Agregar";
        	this.btnAgregarUsuario.Click += new System.EventHandler(this.btnAgregarUsuario_Click);
        	// 
        	// btnEliminarUsuario
        	// 
        	this.btnEliminarUsuario.Location = new System.Drawing.Point(356, 362);
        	this.btnEliminarUsuario.Name = "btnEliminarUsuario";
        	this.btnEliminarUsuario.Size = new System.Drawing.Size(100, 30);
        	this.btnEliminarUsuario.TabIndex = 2;
        	this.btnEliminarUsuario.Text = "Eliminar";
        	this.btnEliminarUsuario.Click += new System.EventHandler(this.btnEliminarUsuario_Click);
        	// 
        	// pictureBox1
        	// 
        	this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
        	this.pictureBox1.Location = new System.Drawing.Point(0, 0);
        	this.pictureBox1.Name = "pictureBox1";
        	this.pictureBox1.Size = new System.Drawing.Size(676, 435);
        	this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        	this.pictureBox1.TabIndex = 3;
        	this.pictureBox1.TabStop = false;
        	// 
        	// tabModulos
        	// 
        	this.tabModulos.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabModulos.BackgroundImage")));
        	this.tabModulos.Controls.Add(this.dgvModulos);
        	this.tabModulos.Controls.Add(this.btnAgregarModulo);
        	this.tabModulos.Controls.Add(this.btnEliminarModulo);
        	this.tabModulos.Controls.Add(this.btnGenerarPreguntas);
        	this.tabModulos.Location = new System.Drawing.Point(4, 22);
        	this.tabModulos.Name = "tabModulos";
        	this.tabModulos.Padding = new System.Windows.Forms.Padding(3);
        	this.tabModulos.Size = new System.Drawing.Size(676, 435);
        	this.tabModulos.TabIndex = 1;
        	this.tabModulos.Text = "Módulos";
        	// 
        	// dgvModulos
        	// 
        	this.dgvModulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        	this.dgvModulos.Location = new System.Drawing.Point(6, 6);
        	this.dgvModulos.Name = "dgvModulos";
        	this.dgvModulos.Size = new System.Drawing.Size(664, 350);
        	this.dgvModulos.TabIndex = 0;
        	// 
        	// btnAgregarModulo
        	// 
        	this.btnAgregarModulo.Location = new System.Drawing.Point(6, 362);
        	this.btnAgregarModulo.Name = "btnAgregarModulo";
        	this.btnAgregarModulo.Size = new System.Drawing.Size(100, 30);
        	this.btnAgregarModulo.TabIndex = 1;
        	this.btnAgregarModulo.Text = "Agregar";
        	this.btnAgregarModulo.Click += new System.EventHandler(this.btnAgregarModulo_Click);
        	// 
        	// btnEliminarModulo
        	// 
        	this.btnEliminarModulo.Location = new System.Drawing.Point(112, 362);
        	this.btnEliminarModulo.Name = "btnEliminarModulo";
        	this.btnEliminarModulo.Size = new System.Drawing.Size(100, 30);
        	this.btnEliminarModulo.TabIndex = 2;
        	this.btnEliminarModulo.Text = "Eliminar";
        	this.btnEliminarModulo.Click += new System.EventHandler(this.btnEliminarModulo_Click);
        	// 
        	// btnGenerarPreguntas
        	// 
        	this.btnGenerarPreguntas.Location = new System.Drawing.Point(220, 362);
        	this.btnGenerarPreguntas.Name = "btnGenerarPreguntas";
        	this.btnGenerarPreguntas.Size = new System.Drawing.Size(150, 30);
        	this.btnGenerarPreguntas.TabIndex = 3;
        	this.btnGenerarPreguntas.Text = "Generar 3 preguntas";
        	this.btnGenerarPreguntas.Click += new System.EventHandler(this.btnGenerarPreguntas_Click);
        	// 
        	// tabPreguntas
        	// 
        	this.tabPreguntas.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabPreguntas.BackgroundImage")));
        	this.tabPreguntas.Controls.Add(this.dgvPreguntas);
        	this.tabPreguntas.Controls.Add(this.btnAgregarPregunta);
        	this.tabPreguntas.Controls.Add(this.btnEliminarPregunta);
        	this.tabPreguntas.Location = new System.Drawing.Point(4, 22);
        	this.tabPreguntas.Name = "tabPreguntas";
        	this.tabPreguntas.Size = new System.Drawing.Size(676, 435);
        	this.tabPreguntas.TabIndex = 2;
        	this.tabPreguntas.Text = "Preguntas";
        	// 
        	// dgvPreguntas
        	// 
        	this.dgvPreguntas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        	this.dgvPreguntas.Location = new System.Drawing.Point(6, 6);
        	this.dgvPreguntas.Name = "dgvPreguntas";
        	this.dgvPreguntas.Size = new System.Drawing.Size(664, 350);
        	this.dgvPreguntas.TabIndex = 0;
        	// 
        	// btnAgregarPregunta
        	// 
        	this.btnAgregarPregunta.Location = new System.Drawing.Point(6, 362);
        	this.btnAgregarPregunta.Name = "btnAgregarPregunta";
        	this.btnAgregarPregunta.Size = new System.Drawing.Size(100, 30);
        	this.btnAgregarPregunta.TabIndex = 1;
        	this.btnAgregarPregunta.Text = "Agregar";
        	this.btnAgregarPregunta.Click += new System.EventHandler(this.btnAgregarPregunta_Click);
        	// 
        	// btnEliminarPregunta
        	// 
        	this.btnEliminarPregunta.Location = new System.Drawing.Point(112, 362);
        	this.btnEliminarPregunta.Name = "btnEliminarPregunta";
        	this.btnEliminarPregunta.Size = new System.Drawing.Size(100, 30);
        	this.btnEliminarPregunta.TabIndex = 2;
        	this.btnEliminarPregunta.Text = "Eliminar";
        	this.btnEliminarPregunta.Click += new System.EventHandler(this.btnEliminarPregunta_Click);
        	// 
        	// FormAdministrador
        	// 
        	this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        	this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        	this.ClientSize = new System.Drawing.Size(684, 461);
        	this.Controls.Add(this.tabControl1);
        	this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        	this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        	this.MaximizeBox = false;
        	this.MinimizeBox = false;
        	this.Name = "FormAdministrador";
        	this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        	this.Text = "Administrador";
        	this.tabControl1.ResumeLayout(false);
        	this.tabUsuarios.ResumeLayout(false);
        	((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
        	((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
        	this.tabModulos.ResumeLayout(false);
        	((System.ComponentModel.ISupportInitialize)(this.dgvModulos)).EndInit();
        	this.tabPreguntas.ResumeLayout(false);
        	((System.ComponentModel.ISupportInitialize)(this.dgvPreguntas)).EndInit();
        	this.ResumeLayout(false);
        }

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabUsuarios;
        private System.Windows.Forms.TabPage tabModulos;
        private System.Windows.Forms.TabPage tabPreguntas;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.Button btnAgregarUsuario;
        private System.Windows.Forms.Button btnEliminarUsuario;
        private System.Windows.Forms.DataGridView dgvModulos;
        private System.Windows.Forms.Button btnAgregarModulo;
        private System.Windows.Forms.Button btnEliminarModulo;
        private System.Windows.Forms.Button btnGenerarPreguntas;
        private System.Windows.Forms.DataGridView dgvPreguntas;
        private System.Windows.Forms.Button btnAgregarPregunta;
        private System.Windows.Forms.Button btnEliminarPregunta;
    }
}