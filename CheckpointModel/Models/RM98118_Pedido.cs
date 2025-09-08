using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckpointData.Models
{
    public class RM98118_Pedido
    {
        public int idPedido { get; set; }
        public DateTime dataPedido { get; set; }
        public decimal valorTotal { get; set; }
    }
}
