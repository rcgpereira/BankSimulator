using BankSimulator.Cadastro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSimulator
{
    public class Banco
    {
        public string Nome { get; private set; }
        public int Codigo { get; private set; }
        public int Agencia { get; set; }
        public List<ContaCorrente> Correntistas { get; private set; } = new List<ContaCorrente>();
        public List<PessoaFisica> CadastroPF { get; set; } = new List<PessoaFisica> { };
        public List<PessoaJuridica> CadastroPJ { get; set; } = new List<PessoaJuridica> { };
        public List<int> RegistroNumeroDeContas { get; set; } = new List<int> { };

        public Banco(string nome, int codigo, int agencia)
        {
            Nome = nome;
            Codigo = codigo;
            Agencia = agencia;
        }

        public void AbrirConta()
        {            
            Console.WriteLine("Abertura de Contas:\n");
            // Conta fisica ou juridica
            Console.WriteLine("Cliente é pessoa Física ou Jurídica?");
            string tipoConta = Console.ReadLine();

            // faz o cadastro do titular ou socio
            Console.WriteLine("Digite o nome completo do titular da conta:");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite o número do CPF:");
            string cpf = Console.ReadLine();
            Console.WriteLine("Digite a data de nascimento:");
            string dtNascimento = Console.ReadLine();
            Console.WriteLine("Digite um número de telefone:");
            string telefone = Console.ReadLine();
            Console.WriteLine("Digite o endereço:");
            string endereco = Console.ReadLine();

            var cliente = new PessoaFisica(nome, cpf, dtNascimento, telefone, endereco);
            CadastroPF.Add(cliente);

            
            int numeroConta = GerarNumeroConta();            
            var contacorrente = new ContaCorrente(cliente, Agencia, numeroConta);
            Correntistas.Add(contacorrente);
        }

        
        public int GerarNumeroConta()
        {
            return Correntistas.Count + 1;
        }
    }
}
