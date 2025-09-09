using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace InventarioSimple
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Configurar el DataGridView
            dataGridView1.Columns.Add("Producto", "Producto");
            dataGridView1.Columns.Add("Stock", "Stock");
            dataGridView1.Columns.Add("Precio Unidad", "Precio Unidad");
            dataGridView1.Columns.Add("Total", "Total");

            //Permitir Edición
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.CellEndEdit += DataGridView1_CellEndEdit;
        }
        //boton para agregar
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            String Producto = txtNombre.Text.Trim();

            //Validar Datos
            if (String.IsNullOrEmpty(Producto) ||
                string.IsNullOrEmpty(txtCantidadStock.Text) ||
                string.IsNullOrEmpty(txtPrecioUnitario.Text))
            {
                MessageBox.Show("Debe Completar Todos Los Datos.");
                return;
            }

            if (!int.TryParse(txtCantidadStock.Text, out int Stock) || Stock <= 0)
            {
                MessageBox.Show("Porfavor Ingrese Valores Positivos.");
                return;
            }

            if (!double.TryParse(txtPrecioUnitario.Text, out double PrecioUnitario) || PrecioUnitario <= 0)
            {
                MessageBox.Show("Porfavor Ingresa Un Precio Valido.");
                return;
            }

            //Calcular TotalProductos
            double Total = Stock * PrecioUnitario;
            
            //Agregar al DataGridView
            dataGridView1.Rows.Add(Producto, Stock, PrecioUnitario.ToString("0.00"), Total.ToString("0.00"));

            //Limpieza Datos
            txtNombre.Clear();
            txtCantidadStock.Clear();
            txtPrecioUnitario.Clear();

            ActualizarTotalInventario();
        }
        //Boton para eliminar
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow fila in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.Remove(fila);
                }
                ActualizarTotalInventario();
            
            }
            else
            {
                MessageBox.Show("Seleccione Un Producto Valido Para Eliminar.");
            }
        }
        //Boton de Guardado
        private void BtnGuardarInventario_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefile = new SaveFileDialog();
            savefile.Filter = "CSV|*.csv";
            savefile.Title = "Guardar Inventario.";

            if(savefile.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(savefile.FileName))
                {
                    sw.WriteLine("Producto, Cantidad, Precio, Total");
                    foreach (DataGridViewRow fila in dataGridView1.Rows)
                    {
                        if (!fila.IsNewRow)
                        {
                            sw.WriteLine(
                                $"{fila.Cells["Producto"].Value}," +
                                $"{fila.Cells["Stock"].Value}," +
                                $"{fila.Cells["PrecioUnitario"].Value}," +
                                $"{fila.Cells["Total"].Value},"
                                );
                        }
                    }
                }
                MessageBox.Show("Inventario Guardado Exitosamente.");
            }
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog();
            openfile.Filter = "CSV|*.csv";
            openfile.Title = "Cargar inventario.";

            if (openfile.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Clear();
                using (StreamReader sr = new StreamReader(openfile.FileName)) 
                {
                    string linea;
                    bool primera = true;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        if (primera) { primera = false; continue; }
                        var datos = linea.Split(',');
                        if (datos.Length == 4)
                        {
                            dataGridView1.Rows.Add(datos[0], datos[1], datos[2], datos[3]);
                        }
                    }
                }
                ActualizarTotalInventario();
                MessageBox.Show("Inventario Cargado Exitosamente.");
            }
        }
        // Recalcular total tras edicion de columnas
        private void DataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 || e.ColumnIndex == 2) 
            {
                var fila = dataGridView1.Rows[e.RowIndex];
                
                if (int.TryParse(fila.Cells["Stock"].Value?.ToString(), out int Stock) &&
                    double.TryParse(fila.Cells["Precio Unitario"].Value?.ToString(), out double PrecioUnitario) &&
                    Stock > 0 && PrecioUnitario > 0)
                {
                    fila.Cells["Total"].Value = (Stock * PrecioUnitario).ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Ingresa Valores Validos Porfavor.");
                    fila.Cells["Total"].Value = "0.00";
                }

                ActualizarTotalInventario();
            }
        }

        //Calcular Total
        private void ActualizarTotalInventario()
        {
            double TotalInventario = 0;
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (!fila.IsNewRow && double.TryParse(fila.Cells["Total"].Value?.ToString(), out double Total))
                {
                    TotalInventario += Total;
                }
            }
            lblTotalProductos.Text = $"Total Inventario: ${TotalInventario:0.00}";
        }
    }
}
