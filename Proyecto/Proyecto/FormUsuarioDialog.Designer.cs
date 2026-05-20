namespace Proyecto
{
    partial class FormUsuarioDialog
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
        	this.txtNombre = new System.Windows.Forms.TextBox();
        	this.txtClave = new System.Windows.Forms.TextBox();
        	this.cmbRol = new System.Windows.Forms.ComboBox();
        	this.btnAceptar = new System.Windows.Forms.Button();
        	this.btnCancelar = new System.Windows.Forms.Button();
        	this.label1 = new System.Windows.Forms.Label();
        	this.label2 = new System.Windows.Forms.Label();
        	this.label3 = new System.Windows.Forms.Label();
        	this.SuspendLayout();
        	// 
        	// txtNombre
        	// 
        	this.txtNombre.Location = new System.Drawing.Point(80, 30);
        	this.txtNombre.Name = "txtNombre";
        	this.txtNombre.Size = new System.Drawing.Size(150, 20);
        	this.txtNombre.TabIndex = 3;
        	// 
        	// txtClave
        	// 
        	this.txtClave.Location = new System.Drawing.Point(80, 70);
        	this.txtClave.Name = "txtClave";
        	this.txtClave.Size = new System.Drawing.Size(150, 20);
        	this.txtClave.TabIndex = 4;
        	this.txtClave.UseSystemPasswordChar = true;
        	// 
        	// cmbRol
        	// 
        	this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        	this.cmbRol.Items.AddRange(new object[] {
        	        	        	"Jugador",
        	        	        	"Administrador"});
        	this.cmbRol.Location = new System.Drawing.Point(80, 110);
        	this.cmbRol.Name = "cmbRol";
        	this.cmbRol.Size = new System.Drawing.Size(150, 21);
        	this.cmbRol.TabIndex = 5;
        	// 
        	// btnAceptar
        	// 
        	this.btnAceptar.Location = new System.Drawing.Point(60, 150);
        	this.btnAceptar.Name = "btnAceptar";
        	this.btnAceptar.Size = new System.Drawing.Size(75, 25);
        	this.btnAceptar.TabIndex = 6;
        	this.btnAceptar.Text = "Aceptar";
        	this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
        	// 
        	// btnCancelar
        	// 
        	this.btnCancelar.Location = new System.Drawing.Point(150, 150);
        	this.btnCancelar.Name = "btnCancelar";
        	this.btnCancelar.Size = new System.Drawing.Size(75, 25);
        	this.btnCancelar.TabIndex = 7;
        	this.btnCancelar.Text = "Cancelar";
        	this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
        	// 
        	// label1
        	// 
        	this.label1.Location = new System.Drawing.Point(20, 33);
        	this.label1.Name = "label1";
        	this.label1.Size = new System.Drawing.Size(54, 23);
        	this.label1.TabIndex = 0;
        	this.label1.Text = "Nombre:";
        	// 
        	// label2
        	// 
        	this.label2.Location = new System.Drawing.Point(20, 73);
        	this.label2.Name = "label2";
        	this.label2.Size = new System.Drawing.Size(54, 23);
        	this.label2.TabIndex = 1;
        	this.label2.Text = "Clave:";
        	// 
        	// label3
        	// 
        	this.label3.Location = new System.Drawing.Point(20, 113);
        	this.label3.Name = "label3";
        	this.label3.Size = new System.Drawing.Size(54, 23);
        	this.label3.TabIndex = 2;
        	this.label3.Text = "Rol:";
        	// 
        	// FormUsuarioDialog
        	// 
        	this.ClientSize = new System.Drawing.Size(284, 201);
        	this.Controls.Add(this.label1);
        	this.Controls.Add(this.label2);
        	this.Controls.Add(this.label3);
        	this.Controls.Add(this.txtNombre);
        	this.Controls.Add(this.txtClave);
        	this.Controls.Add(this.cmbRol);
        	this.Controls.Add(this.btnAceptar);
        	this.Controls.Add(this.btnCancelar);
        	this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        	this.MaximizeBox = false;
        	this.MinimizeBox = false;
        	this.Name = "FormUsuarioDialog";
        	this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        	this.Text = "Nuevo Usuario";
        	this.ResumeLayout(false);
        	this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}