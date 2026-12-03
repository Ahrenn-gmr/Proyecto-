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
	/// Description of PRODUCTOS.
	/// </summary>
	public partial class PRODUCTOS : Form
	{
		public PRODUCTOS()
		{
			InitializeComponent();
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			using (EDITAR frm = new EDITAR())
		    {
		        frm.EsEdicion = false; 
		
		        // Abre el formulario EDITAR 
		        if (frm.ShowDialog() == DialogResult.OK)
		        {
		            // Agrega los datos a la tabla
		            dgvProductos.Rows.Add(
		                frm.Clave,
		                frm.Nombre,
		                frm.Precio,
		                frm.Descuento,
		                frm.Stock
		            );
		        }
		    }

		}
		
		void PRODUCTOSLoad(object sender, EventArgs e)
		{
			// Configurar columnas 
            if (dgvProductos.Columns.Count == 0)
            {
                dgvProductos.Columns.Add("Clave", "Clave");
                dgvProductos.Columns.Add("Nombre", "Nombre");
                dgvProductos.Columns.Add("Precio", "Precio");
                dgvProductos.Columns.Add("Descuento", "Descuento");
                dgvProductos.Columns.Add("Stock", "Stock");
            }

            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.AllowUserToAddRows = false;

		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			// Validar que el usuario haya seleccionado una fila
		    if (dgvProductos.SelectedRows.Count == 0)
		    {
		        MessageBox.Show("Por favor, selecciona una fila para editar.", 
		                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
		        return;
		    }
		
		    DataGridViewRow fila = dgvProductos.SelectedRows[0];
		
		    using (EDITAR frm = new EDITAR())
		    {
		        frm.EsEdicion = true; 
		
		        // Pasamos los datos actuales al formulario EDITAR
		        frm.Clave = fila.Cells[0].Value.ToString();
		        frm.Nombre = fila.Cells[1].Value.ToString();
		        frm.Precio = Convert.ToDecimal(fila.Cells[2].Value);
		        frm.Descuento = Convert.ToDecimal(fila.Cells[3].Value);
		        frm.Stock = Convert.ToInt32(fila.Cells[4].Value);
		
		        // Si el usuario da Guardar, actualizamos la tabla
		        if (frm.ShowDialog() == DialogResult.OK)
		        {
		            fila.Cells[0].Value = frm.Clave;
		            fila.Cells[1].Value = frm.Nombre;
		            fila.Cells[2].Value = frm.Precio;
		            fila.Cells[3].Value = frm.Descuento;
		            fila.Cells[4].Value = frm.Stock;
		        }
		    }

		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if (dgvProductos.SelectedRows.Count == 0)
		    {
		        MessageBox.Show("Por favor, selecciona la fila que deseas eliminar.", 
		                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
		        return;
		    }
		
		    DialogResult confirmacion = MessageBox.Show(
		        "¿Estás seguro de que deseas eliminar este producto?",
		        "Confirmar eliminación",
		        MessageBoxButtons.YesNo,
		        MessageBoxIcon.Question
		    );
		
		    if (confirmacion == DialogResult.Yes)
		    {
		        dgvProductos.Rows.RemoveAt(dgvProductos.SelectedRows[0].Index);
		    }

		}
		
		void RegresarToolStripMenuItemClick(object sender, EventArgs e)
		{
			CRUDS_cs c = new CRUDS_cs();
			c.Show();
			this.Hide();

		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
