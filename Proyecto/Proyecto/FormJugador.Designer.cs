namespace Proyecto
{
    partial class FormJugador
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
        	System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormJugador));
        	this.lblPuntaje = new System.Windows.Forms.Label();
        	this.btnCerrarSesion = new System.Windows.Forms.Button();
        	this.btnVerModulos = new System.Windows.Forms.Button();
        	this.cmbIdioma = new System.Windows.Forms.ComboBox();
        	this.pictureBox1 = new System.Windows.Forms.PictureBox();
        	((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
        	this.SuspendLayout();
        	// 
        	// lblPuntaje
        	// 
        	this.lblPuntaje.AutoSize = true;
        	this.lblPuntaje.BackColor = System.Drawing.Color.Transparent;
        	this.lblPuntaje.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        	this.lblPuntaje.Location = new System.Drawing.Point(159, 54);
        	this.lblPuntaje.Name = "lblPuntaje";
        	this.lblPuntaje.Size = new System.Drawing.Size(162, 34);
        	this.lblPuntaje.TabIndex = 0;
        	this.lblPuntaje.Text = "Puntuación: 0";
        	// 
        	// btnCerrarSesion
        	// 
        	this.btnCerrarSesion.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 12F);
        	this.btnCerrarSesion.Location = new System.Drawing.Point(150, 280);
        	this.btnCerrarSesion.Name = "btnCerrarSesion";
        	this.btnCerrarSesion.Size = new System.Drawing.Size(180, 40);
        	this.btnCerrarSesion.TabIndex = 3;
        	this.btnCerrarSesion.Text = "Cerrar sesión";
        	this.btnCerrarSesion.Click += new System.EventHandler(this.Button1Click);
        	// 
        	// btnVerModulos
        	// 
        	this.btnVerModulos.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 12F);
        	this.btnVerModulos.Location = new System.Drawing.Point(150, 150);
        	this.btnVerModulos.Name = "btnVerModulos";
        	this.btnVerModulos.Size = new System.Drawing.Size(180, 40);
        	this.btnVerModulos.TabIndex = 1;
        	this.btnVerModulos.Text = "Ver Módulos";
        	this.btnVerModulos.Click += new System.EventHandler(this.btnVerModulos_Click);
        	// 
        	// cmbIdioma
        	// 
        	this.cmbIdioma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        	this.cmbIdioma.Items.AddRange(new object[] {
        	        	        	"Español",
        	        	        	"English"});
        	this.cmbIdioma.Location = new System.Drawing.Point(150, 220);
        	this.cmbIdioma.Name = "cmbIdioma";
        	this.cmbIdioma.Size = new System.Drawing.Size(180, 21);
        	this.cmbIdioma.TabIndex = 2;
        	this.cmbIdioma.SelectedIndexChanged += new System.EventHandler(this.CmbIdiomaSelectedIndexChanged);
        	// 
        	// pictureBox1
        	// 
        	this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
        	this.pictureBox1.Location = new System.Drawing.Point(0, -2);
        	this.pictureBox1.Name = "pictureBox1";
        	this.pictureBox1.Size = new System.Drawing.Size(484, 464);
        	this.pictureBox1.TabIndex = 4;
        	this.pictureBox1.TabStop = false;
        	// 
        	// FormJugador
        	// 
        	this.BackColor = System.Drawing.SystemColors.ControlLightLight;
        	this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
        	this.ClientSize = new System.Drawing.Size(484, 461);
        	this.Controls.Add(this.lblPuntaje);
        	this.Controls.Add(this.btnVerModulos);
        	this.Controls.Add(this.cmbIdioma);
        	this.Controls.Add(this.btnCerrarSesion);
        	this.Controls.Add(this.pictureBox1);
        	this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        	this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        	this.MaximizeBox = false;
        	this.MinimizeBox = false;
        	this.Name = "FormJugador";
        	this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        	this.Text = "Jugador";
        	((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
        	this.ResumeLayout(false);
        	this.PerformLayout();
        }
        private System.Windows.Forms.PictureBox pictureBox1;

        private System.Windows.Forms.Label lblPuntaje;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnVerModulos;
        private System.Windows.Forms.ComboBox cmbIdioma;
    }
}