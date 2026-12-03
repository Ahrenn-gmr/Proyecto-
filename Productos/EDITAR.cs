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
	}
}
