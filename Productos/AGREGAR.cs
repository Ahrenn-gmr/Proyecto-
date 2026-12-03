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
	/// Description of AGREGAR.
	/// </summary>
	public partial class AGREGAR : Form
	{
		public string Clave { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public decimal Descuento { get; set; }
        public int Stock { get; set; }

		public AGREGAR()
		{
			InitializeComponent();
			
		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtClave.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
		    {
		        MessageBox.Show("Por favor, llena la clave y el nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        return;
		    }
		
		    decimal precioVal;
		    if (!decimal.TryParse(txtPrecio.Text, out precioVal))
		    {
		        MessageBox.Show("Precio inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        return;
		    }
		
		    decimal descuentoVal;
		    if (!decimal.TryParse(txtDescuento.Text, out descuentoVal))
		    {
		        MessageBox.Show("Descuento inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        return;
		    }
		
		    int stockVal;
		    if (!int.TryParse(txtStock.Text, out stockVal))
		    {
		        MessageBox.Show("Stock inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        return;
		    }
		
		    Clave = txtClave.Text.Trim();
		    Nombre = txtNombre.Text.Trim();
		    Precio = precioVal;
		    Descuento = descuentoVal;
		    Stock = stockVal;
		
		    this.DialogResult = DialogResult.OK;
		    this.Close();

		}
		
		void BtnCancelarClick(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
		    this.Close();
		}
	}
}
