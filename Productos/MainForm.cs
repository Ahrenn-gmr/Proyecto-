/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 03/12/2026
 * Hora: 07:34 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnIniciarSesionClick(object sender, EventArgs e)
		{
			string usuario, clave;
			usuario = "cbtis";
			clave = "217";
			if (txtUsuario.Text == usuario && txtClave.Text == Convert.ToString(clave)) 
			{
				MessageBox.Show("Bienvenid@, " + usuario, "Sesion Iniciada Correctamente :)", MessageBoxButtons.OK, MessageBoxIcon.Information);
				CRUDS form1 = new CRUDS();
				form1.Show();
				this.Hide();
			}
			else if(txtUsuario.Text == "" && txtClave.Text == "")
			{
				MessageBox.Show("No puede haber campos vacios. Intenta otra vez.", "Campos vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtUsuario.Focus();
			}
			else
			{
				MessageBox.Show("Los datos introducidos NO son correctos o los escribiste mal.", "Error de Validacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtUsuario.Clear();
				txtClave.Clear();
				txtUsuario.Focus();
			}
		}
	}
}
