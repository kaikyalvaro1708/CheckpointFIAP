using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckpointData.Models
{
    public class RM98118_Fornecedor
    {
        public int idFornecedor { get; set; }
        public required string nrCEP { get; set; }
        public required string dsEndereco { get; set; }
        public required string Estado { get; set; }
        public required string Cidade { get; set; }
    }
}
