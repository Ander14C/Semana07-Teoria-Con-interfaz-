using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PedidosApp
{
    public partial class Inicio : Form
    {
        Cola cola = new Cola();
        public Inicio()
        {
            InitializeComponent();
        }

        private void btnAgregarPedido_Click(object sender, EventArgs e)
        {
            Pedido p = new Pedido();

            p.nom = nombre.Text;
            p.dir = direccion.Text;
            p.des = descripcion.Text;
            p.precio = float.Parse(precio.Text);

            nombre.Clear();
            direccion.Clear();
            descripcion.Clear();
            precio.Clear();
            nombre.Focus();

            cola.Encolar(p);

            MessageBox.Show("Pedido agregado");
        }

        private void btnAtenderPedido_Click(object sender, EventArgs e)
        {
            Pedido p = cola.Desencolar();

            if (p != null)
            {
                MessageBox.Show("Atendiendo:\n" + p);

                // Actualizar la lista después de atender
                lstPedidos.Items.Clear();

                Nodo temp = cola.frente;

                while (temp != null)
                {
                    lstPedidos.Items.Add(temp.dato);
                    temp = temp.sig;
                }
            }
            else
            {
                MessageBox.Show("No hay pedidos en la cola");
            }
        }

        private void btnMostrarPedidos_Click(object sender, EventArgs e)
        {
            lstPedidos.Items.Clear();

            if (cola.frente == null)
            {
                MessageBox.Show("No hay pedidos");
                return;
            }

            Nodo temp = cola.frente;

            while (temp != null)
            {
                lstPedidos.Items.Add(temp.dato);
                temp = temp.sig;
            }
        }

        private void btnEliminarTodo_Click(object sender, EventArgs e)
        {
            cola.Destruir();
            lstPedidos.Items.Clear();

            MessageBox.Show("Todos los pedidos fueron eliminados");
        }
    }
}
