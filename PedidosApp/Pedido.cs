using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosApp
{
    public class Pedido
    {
        public int cod;
        public string nom;
        public string dir;
        public string des;
        public float precio;

        public Pedido()
        {
            Random r = new Random();
            cod = r.Next(100, 1000);
        }
        public override string ToString()
        {
            return $"Pedido {cod} | {nom} | {dir} | {des} | S/{precio}";
        }
    }
}
