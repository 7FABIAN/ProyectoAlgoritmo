/*
 * Created by SharpDevelop.
 * User: NBS Store
 * Date: 10/5/2026
 * Time: 6:28 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Proyecto
{
	partial class FormLogin
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
			this.usuario = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtUsuario = new System.Windows.Forms.TextBox();
			this.txtClave = new System.Windows.Forms.TextBox();
			this.btnlogin = new System.Windows.Forms.Button();
			this.checkmostrarcontra = new System.Windows.Forms.CheckBox();
			this.error1 = new System.Windows.Forms.ErrorProvider(this.components);
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.error1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// usuario
			// 
			this.usuario.AutoSize = true;
			this.usuario.BackColor = System.Drawing.Color.Transparent;
			this.usuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.usuario.ForeColor = System.Drawing.SystemColors.Control;
			this.usuario.Location = new System.Drawing.Point(61, 102);
			this.usuario.Name = "usuario";
			this.usuario.Size = new System.Drawing.Size(64, 15);
			this.usuario.TabIndex = 4;
			this.usuario.Text = "USUARIO:";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Franklin Gothic Demi", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.Control;
			this.label1.Location = new System.Drawing.Point(142, 37);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(104, 37);
			this.label1.TabIndex = 1;
			this.label1.Text = "LOGIN";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.Control;
			this.label2.Location = new System.Drawing.Point(61, 172);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(84, 13);
			this.label2.TabIndex = 7;
			this.label2.Text = "CONTRASEÑA:";
			// 
			// txtUsuario
			// 
			this.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtUsuario.Location = new System.Drawing.Point(61, 120);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(264, 38);
			this.txtUsuario.TabIndex = 8;
			// 
			// txtClave
			// 
			this.txtClave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtClave.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtClave.Location = new System.Drawing.Point(61, 188);
			this.txtClave.Name = "txtClave";
			this.txtClave.Size = new System.Drawing.Size(264, 38);
			this.txtClave.TabIndex = 9;
			this.txtClave.UseSystemPasswordChar = true;
			// 
			// btnlogin
			// 
			this.btnlogin.BackColor = System.Drawing.SystemColors.Window;
			this.btnlogin.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnlogin.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.btnlogin.FlatAppearance.BorderSize = 0;
			this.btnlogin.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnlogin.ForeColor = System.Drawing.SystemColors.Highlight;
			this.btnlogin.Location = new System.Drawing.Point(61, 269);
			this.btnlogin.Name = "btnlogin";
			this.btnlogin.Size = new System.Drawing.Size(264, 38);
			this.btnlogin.TabIndex = 10;
			this.btnlogin.Text = "Login";
			this.btnlogin.UseVisualStyleBackColor = false;
			this.btnlogin.Click += new System.EventHandler(this.BtnloginClick);
			// 
			// checkmostrarcontra
			// 
			this.checkmostrarcontra.BackColor = System.Drawing.Color.Transparent;
			this.checkmostrarcontra.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkmostrarcontra.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.checkmostrarcontra.ForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
			this.checkmostrarcontra.Location = new System.Drawing.Point(61, 232);
			this.checkmostrarcontra.Name = "checkmostrarcontra";
			this.checkmostrarcontra.Size = new System.Drawing.Size(187, 31);
			this.checkmostrarcontra.TabIndex = 11;
			this.checkmostrarcontra.Text = "Mostrar Contraseña";
			this.checkmostrarcontra.UseVisualStyleBackColor = false;
			this.checkmostrarcontra.CheckedChanged += new System.EventHandler(this.CheckmostrarcontraCheckedChanged);
			// 
			// error1
			// 
			this.error1.ContainerControl = this;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(-1, -2);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(387, 377);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 12;
			this.pictureBox1.TabStop = false;
			// 
			// FormLogin
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.BackColor = System.Drawing.SystemColors.InactiveBorder;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(385, 376);
			this.Controls.Add(this.checkmostrarcontra);
			this.Controls.Add(this.btnlogin);
			this.Controls.Add(this.txtClave);
			this.Controls.Add(this.txtUsuario);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.usuario);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.pictureBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FormLogin";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Plataforma Educativa";
			((System.ComponentModel.ISupportInitialize)(this.error1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.ErrorProvider error1;
		private System.Windows.Forms.CheckBox checkmostrarcontra;
		private System.Windows.Forms.Button btnlogin;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label usuario;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtClave;
		private System.Windows.Forms.TextBox txtUsuario;
	}
}
