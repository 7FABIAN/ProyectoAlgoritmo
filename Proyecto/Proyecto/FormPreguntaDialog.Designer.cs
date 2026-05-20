﻿using System;
using System.Windows.Forms;

namespace Proyecto
{
    partial class FormPreguntaDialog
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
        	System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPreguntaDialog));
        	this.cmbModulo = new System.Windows.Forms.ComboBox();
        	this.txtTextoEs = new System.Windows.Forms.TextBox();
        	this.txtTextoEn = new System.Windows.Forms.TextBox();
        	this.txtImagenUrl = new System.Windows.Forms.TextBox();
        	this.dgvOpciones = new System.Windows.Forms.DataGridView();
        	this.btnAceptar = new System.Windows.Forms.Button();
        	this.btnCancelar = new System.Windows.Forms.Button();
        	this.label1 = new System.Windows.Forms.Label();
        	this.label2 = new System.Windows.Forms.Label();
        	this.label3 = new System.Windows.Forms.Label();
        	this.label4 = new System.Windows.Forms.Label();
        	this.label5 = new System.Windows.Forms.Label();
        	this.pictureBox1 = new System.Windows.Forms.PictureBox();
        	((System.ComponentModel.ISupportInitialize)(this.dgvOpciones)).BeginInit();
        	((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
        	this.SuspendLayout();
        	// 
        	// cmbModulo
        	// 
        	this.cmbModulo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        	this.cmbModulo.Location = new System.Drawing.Point(120, 30);
        	this.cmbModulo.Name = "cmbModulo";
        	this.cmbModulo.Size = new System.Drawing.Size(200, 21);
        	this.cmbModulo.TabIndex = 0;
        	// 
        	// txtTextoEs
        	// 
        	this.txtTextoEs.Location = new System.Drawing.Point(120, 70);
        	this.txtTextoEs.Name = "txtTextoEs";
        	this.txtTextoEs.Size = new System.Drawing.Size(300, 20);
        	this.txtTextoEs.TabIndex = 1;
        	// 
        	// txtTextoEn
        	// 
        	this.txtTextoEn.Location = new System.Drawing.Point(120, 110);
        	this.txtTextoEn.Name = "txtTextoEn";
        	this.txtTextoEn.Size = new System.Drawing.Size(300, 20);
        	this.txtTextoEn.TabIndex = 2;
        	// 
        	// txtImagenUrl
        	// 
        	this.txtImagenUrl.Location = new System.Drawing.Point(120, 150);
        	this.txtImagenUrl.Name = "txtImagenUrl";
        	this.txtImagenUrl.Size = new System.Drawing.Size(300, 20);
        	this.txtImagenUrl.TabIndex = 3;
        	// 
        	// dgvOpciones
        	// 
        	this.dgvOpciones.AllowUserToAddRows = false;
        	this.dgvOpciones.AllowUserToDeleteRows = false;
        	this.dgvOpciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        	this.dgvOpciones.Location = new System.Drawing.Point(20, 200);
        	this.dgvOpciones.Name = "dgvOpciones";
        	this.dgvOpciones.RowHeadersVisible = false;
        	this.dgvOpciones.Size = new System.Drawing.Size(550, 150);
        	this.dgvOpciones.TabIndex = 4;
        	// 
        	// btnAceptar
        	// 
        	this.btnAceptar.Location = new System.Drawing.Point(380, 370);
        	this.btnAceptar.Name = "btnAceptar";
        	this.btnAceptar.Size = new System.Drawing.Size(80, 30);
        	this.btnAceptar.TabIndex = 5;
        	this.btnAceptar.Text = "Aceptar";
        	this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
        	// 
        	// btnCancelar
        	// 
        	this.btnCancelar.Location = new System.Drawing.Point(470, 370);
        	this.btnCancelar.Name = "btnCancelar";
        	this.btnCancelar.Size = new System.Drawing.Size(80, 30);
        	this.btnCancelar.TabIndex = 6;
        	this.btnCancelar.Text = "Cancelar";
        	this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
        	// 
        	// label1
        	// 
        	this.label1.BackColor = System.Drawing.Color.Transparent;
        	this.label1.Location = new System.Drawing.Point(30, 33);
        	this.label1.Name = "label1";
        	this.label1.Size = new System.Drawing.Size(100, 23);
        	this.label1.TabIndex = 7;
        	this.label1.Text = "Módulo:";
        	// 
        	// label2
        	// 
        	this.label2.BackColor = System.Drawing.Color.Transparent;
        	this.label2.Location = new System.Drawing.Point(30, 73);
        	this.label2.Name = "label2";
        	this.label2.Size = new System.Drawing.Size(100, 23);
        	this.label2.TabIndex = 8;
        	this.label2.Text = "Pregunta (Español):";
        	// 
        	// label3
        	// 
        	this.label3.BackColor = System.Drawing.Color.Transparent;
        	this.label3.Location = new System.Drawing.Point(30, 113);
        	this.label3.Name = "label3";
        	this.label3.Size = new System.Drawing.Size(100, 23);
        	this.label3.TabIndex = 9;
        	this.label3.Text = "Pregunta (English):";
        	// 
        	// label4
        	// 
        	this.label4.BackColor = System.Drawing.Color.Transparent;
        	this.label4.Location = new System.Drawing.Point(30, 153);
        	this.label4.Name = "label4";
        	this.label4.Size = new System.Drawing.Size(100, 23);
        	this.label4.TabIndex = 10;
        	this.label4.Text = "URL Imagen (opcional):";
        	// 
        	// label5
        	// 
        	this.label5.BackColor = System.Drawing.Color.Transparent;
        	this.label5.Location = new System.Drawing.Point(30, 183);
        	this.label5.Name = "label5";
        	this.label5.Size = new System.Drawing.Size(100, 23);
        	this.label5.TabIndex = 11;
        	this.label5.Text = "Opciones (4):";
        	// 
        	// pictureBox1
        	// 
        	this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
        	this.pictureBox1.Location = new System.Drawing.Point(1, 1);
        	this.pictureBox1.Name = "pictureBox1";
        	this.pictureBox1.Size = new System.Drawing.Size(583, 419);
        	this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        	this.pictureBox1.TabIndex = 12;
        	this.pictureBox1.TabStop = false;
        	// 
        	// FormPreguntaDialog
        	// 
        	this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
        	this.ClientSize = new System.Drawing.Size(584, 421);
        	this.Controls.Add(this.cmbModulo);
        	this.Controls.Add(this.txtTextoEs);
        	this.Controls.Add(this.txtTextoEn);
        	this.Controls.Add(this.txtImagenUrl);
        	this.Controls.Add(this.dgvOpciones);
        	this.Controls.Add(this.btnAceptar);
        	this.Controls.Add(this.btnCancelar);
        	this.Controls.Add(this.label1);
        	this.Controls.Add(this.label2);
        	this.Controls.Add(this.label3);
        	this.Controls.Add(this.label4);
        	this.Controls.Add(this.label5);
        	this.Controls.Add(this.pictureBox1);
        	this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        	this.MaximizeBox = false;
        	this.MinimizeBox = false;
        	this.Name = "FormPreguntaDialog";
        	this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        	this.Text = "Nueva Pregunta";
        	((System.ComponentModel.ISupportInitialize)(this.dgvOpciones)).EndInit();
        	((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
        	this.ResumeLayout(false);
        	this.PerformLayout();
        }
        private System.Windows.Forms.PictureBox pictureBox1;

        private System.Windows.Forms.ComboBox cmbModulo;
        private System.Windows.Forms.TextBox txtTextoEs, txtTextoEn, txtImagenUrl;
        private System.Windows.Forms.DataGridView dgvOpciones;
        private System.Windows.Forms.Button btnAceptar, btnCancelar;
        private System.Windows.Forms.Label label1, label2, label3, label4, label5;
    }
}