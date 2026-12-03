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
	/// Description of EDITAR.
	/// </summary>
	public partial class EDITAR : Form
	{
		public string Clave { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public decimal Descuento { get; set; }
        public int Stock { get; set; }
        
        public bool EsEdicion { get; set; }

		public EDITAR()
		{
			InitializeComponent();
		}
		
		void EDITARLoad(object sender, EventArgs e)
		{
			if (EsEdicion)
            {
                this.Text = "EDITAR PRODUCTO";
                // Llenamos las cajas de texto con los datos que llegaron de la fila seleccionada
                txtClave.Text = Clave;
                txtNombre.Text = Nombre;
                txtPrecio.Text = Precio.ToString();
                txtDescuento.Text = Descuento.ToString();
                txtStock.Text = Stock.ToString();
            }
            else
            {
                this.Text = "AGREGAR PRODUCTO";
            }
		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			decimal precioVal;
		    decimal descuentoVal;
		    int stockVal;
		
		    if (string.IsNullOrWhiteSpace(txtClave.Text) || 
		        string.IsNullOrWhiteSpace(txtNombre.Text) ||
		        !decimal.TryParse(txtPrecio.Text, out precioVal) ||
		        !decimal.TryParse(txtDescuento.Text, out descuentoVal) ||
		        !int.TryParse(txtStock.Text, out stockVal))
		    {
		        MessageBox.Show("Por favor, llena todos los campos correctamente con valores válidos.", 
		                        "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
