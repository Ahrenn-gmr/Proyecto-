/*
 * Creado por SharpDevelop.
 * Usuario: iadrd
 * Fecha: 03/12/2026
 * Hora: 05:19 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of Prod.
	/// </summary>
	public partial class Prod : Form
	{
		public Prod()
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
		            dgvProguctos.Rows.Add(
		                frm.Clave,
		                frm.Nombre,
		                frm.Precio,
		                frm.Descuento,
		                frm.Stock
		            );
		        }
		    }
		}
		
		void ProdLoad(object sender, EventArgs e)
		{
			// Configurar columnas 
            if (dgvProguctos.Columns.Count == 0)
            {
                dgvProguctos.Columns.Add("Clave", "Clave");
                dgvProguctos.Columns.Add("Nombre", "Nombre");
                dgvProguctos.Columns.Add("Precio", "Precio");
                dgvProguctos.Columns.Add("Descuento", "Descuento");
                dgvProguctos.Columns.Add("Stock", "Stock");
            }

            dgvProguctos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProguctos.MultiSelect = false;
            dgvProguctos.AllowUserToAddRows = false;
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			// Validar que el usuario haya seleccionado una fila
		    if (dgvProguctos.SelectedRows.Count == 0)
		    {
		        MessageBox.Show("Por favor, selecciona una fila para editar.", 
		                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
		        return;
		    }
		
		    DataGridViewRow fila = dgvProguctos.SelectedRows[0];
		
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
			if (dgvProguctos.SelectedRows.Count == 0)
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
		        dgvProguctos.Rows.RemoveAt(dgvProguctos.SelectedRows[0].Index);
		    }
		}
		
		void RegresarToolStripMenuItemClick(object sender, EventArgs e)
		{
			CRUDS c = new CRUDS();
			c.Show();
			this.Hide();
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
