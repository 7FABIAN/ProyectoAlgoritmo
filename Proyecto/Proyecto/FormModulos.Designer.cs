/*
 * Created by SharpDevelop.
 * User: NBS Store
 * Date: 11/5/2026
 * Time: 8:57 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Proyecto
{
    partial class FormModulos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
        	System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormModulos));
        	this.lblTitulo = new System.Windows.Forms.Label();
        	this.btnAtras = new System.Windows.Forms.Button();
        	this.btnCerrarPrograma = new System.Windows.Forms.Button();
        	this.SuspendLayout();
        	// 
        	// lblTitulo
        	// 
        	this.lblTitulo.AutoSize = true;
        	this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
        	this.lblTitulo.Font = new System.Drawing.Font("Franklin Gothic Demi", 26.25F);
        	this.lblTitulo.ForeColor = System.Drawing.Color.OrangeRed;
        	this.lblTitulo.Location = new System.Drawing.Point(155, 9);
        	this.lblTitulo.Name = "lblTitulo";
        	this.lblTitulo.Size = new System.Drawing.Size(176, 41);
        	this.lblTitulo.TabIndex = 0;
        	this.lblTitulo.Text = "MÓDULOS";
        	// 
        	// btnAtras
        	// 
        	this.btnAtras.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
        	this.btnAtras.Location = new System.Drawing.Point(30, 410);
        	this.btnAtras.Name = "btnAtras";
        	this.btnAtras.Size = new System.Drawing.Size(100, 35);
        	this.btnAtras.TabIndex = 1;
        	this.btnAtras.Text = "← Atrás";
        	this.btnAtras.UseVisualStyleBackColor = true;
        	this.btnAtras.Click += new System.EventHandler(this.btnAtras_Click);
        	// 
        	// btnCerrarPrograma
        	// 
        	this.btnCerrarPrograma.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
        	this.btnCerrarPrograma.ForeColor = System.Drawing.Color.Red;
        	this.btnCerrarPrograma.Location = new System.Drawing.Point(354, 410);
        	this.btnCerrarPrograma.Name = "btnCerrarPrograma";
        	this.btnCerrarPrograma.Size = new System.Drawing.Size(100, 35);
        	this.btnCerrarPrograma.TabIndex = 2;
        	this.btnCerrarPrograma.Text = "Cerrar";
        	this.btnCerrarPrograma.UseVisualStyleBackColor = true;
        	this.btnCerrarPrograma.Click += new System.EventHandler(this.btnCerrarPrograma_Click);
        	// 
        	// FormModulos
        	// 
        	this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        	this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        	this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
        	this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        	this.ClientSize = new System.Drawing.Size(484, 461);
        	this.ControlBox = false;
        	this.Controls.Add(this.btnCerrarPrograma);
        	this.Controls.Add(this.btnAtras);
        	this.Controls.Add(this.lblTitulo);
        	this.DoubleBuffered = true;
        	this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        	this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        	this.Name = "FormModulos";
        	this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        	this.Text = "Módulos Educativos";
        	this.ResumeLayout(false);
        	this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnAtras;
        private System.Windows.Forms.Button btnCerrarPrograma;
    }
}