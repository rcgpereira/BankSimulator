using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSimulator.Cadastro
{
    public class PessoaJuridica : Cliente
    {
        public List<PessoaFisica> Socios { get; set; } = new List<PessoaFisica>();
        public string Cnpj { get; set; }
        public string DataConstituicao { get; set; }

        public PessoaJuridica(PessoaFisica socio, string nome, string cnpj, string dataConstituicao, string telefone, string endereco) : base(nome, endereco, telefone)
        {
            Socios.Add(socio);
            Cnpj = cnpj;
            DataConstituicao = dataConstituicao;
        }
    }
}
