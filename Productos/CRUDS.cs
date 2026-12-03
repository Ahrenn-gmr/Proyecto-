/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 03/12/2026
 * Hora: 07:35 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of CRUDS.
	/// </summary>
	public partial class CRUDS : Form
	{
		public CRUDS()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnProductosClick(object sender, EventArgs e)
		{
			MessageBox.Show("Estamos bajo mantenimiento :( . Vuelve a intentarlo una vez hayamos hecho algo bien.", "En mantenimiento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			this.Close();
			Application.Exit();
			// PRODUCTOS productosscreen = new PRODUCTOS();
			// productosscreen.Show();
			// this.Hide();
		}
	}
}
