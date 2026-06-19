using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSimulator
{
    public class Transacao
    {
        public DateTime Data { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }

        public Transacao (DateTime data, string descricao, decimal valor )
        {
            Data = data;
            Descricao = descricao;
            Valor = valor;
        }
    }
}
