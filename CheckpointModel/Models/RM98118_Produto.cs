using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckpointData.Models
{
    public class RM98118_Produto
    {
        public int idProduto { get; set; }
        public required string nmProduto { get; set; }
        public decimal preco { get; set; }
    }
}
