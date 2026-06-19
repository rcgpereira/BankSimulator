using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSimulator.Cadastro
{
    public class PessoaFisica : Cliente
    {
        public string Cpf { get; set; }
        public string DataNascimento { get; set; }
        public PessoaFisica Representante { get; set; } = null;

        public PessoaFisica(string nome, string cpf, string dataNascimento, string telefone, string endereco) : base(nome, telefone, endereco)
        {
            Cpf = cpf;
            DataNascimento = dataNascimento;
        }
    }
}
