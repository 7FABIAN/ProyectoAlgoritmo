namespace Proyecto
{
    partial class FormModuloDialog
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
        	this.txtEs = new System.Windows.Forms.TextBox();
        	this.txtEn = new System.Windows.Forms.TextBox();
        	this.btnAceptar = new System.Windows.Forms.Button();
        	this.btnCancelar = new System.Windows.Forms.Button();
        	this.label1 = new System.Windows.Forms.Label();
        	this.label2 = new System.Windows.Forms.Label();
        	this.SuspendLayout();
        	// 
        	// txtEs
        	// 
        	this.txtEs.Location = new System.Drawing.Point(112, 30);
        	this.txtEs.Name = "txtEs";
        	this.txtEs.Size = new System.Drawing.Size(150, 20);
        	this.txtEs.TabIndex = 2;
        	// 
        	// txtEn
        	// 
        	this.txtEn.Location = new System.Drawing.Point(112, 70);
        	this.txtEn.Name = "txtEn";
        	this.txtEn.Size = new System.Drawing.Size(150, 20);
        	this.txtEn.TabIndex = 3;
        	// 
        	// btnAceptar
        	// 
        	this.btnAceptar.Location = new System.Drawing.Point(45, 110);
        	this.btnAceptar.Name = "btnAceptar";
        	this.btnAceptar.Size = new System.Drawing.Size(75, 25);
        	this.btnAceptar.TabIndex = 4;
        	this.btnAceptar.Text = "Aceptar";
        	this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
        	// 
        	// btnCancelar
        	// 
        	this.btnCancelar.Location = new System.Drawing.Point(160, 110);
        	this.btnCancelar.Name = "btnCancelar";
        	this.btnCancelar.Size = new System.Drawing.Size(75, 25);
        	this.btnCancelar.TabIndex = 5;
        	this.btnCancelar.Text = "Cancelar";
        	this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
        	// 
        	// label1
        	// 
        	this.label1.Location = new System.Drawing.Point(12, 33);
        	this.label1.Name = "label1";
        	this.label1.Size = new System.Drawing.Size(100, 23);
        	this.label1.TabIndex = 0;
        	this.label1.Text = "Nombre (Español):";
        	// 
        	// label2
        	// 
        	this.label2.Location = new System.Drawing.Point(12, 73);
        	this.label2.Name = "label2";
        	this.label2.Size = new System.Drawing.Size(100, 23);
        	this.label2.TabIndex = 1;
        	this.label2.Text = "Nombre (English):";
        	// 
        	// FormModuloDialog
        	// 
        	this.ClientSize = new System.Drawing.Size(284, 161);
        	this.Controls.Add(this.label1);
        	this.Controls.Add(this.label2);
        	this.Controls.Add(this.txtEs);
        	this.Controls.Add(this.txtEn);
        	this.Controls.Add(this.btnAceptar);
        	this.Controls.Add(this.btnCancelar);
        	this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        	this.MaximizeBox = false;
        	this.MinimizeBox = false;
        	this.Name = "FormModuloDialog";
        	this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        	this.Text = "Nuevo Módulo";
        	this.ResumeLayout(false);
        	this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtEs;
        private System.Windows.Forms.TextBox txtEn;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}