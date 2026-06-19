using BankSimulator.Cadastro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSimulator
{
    public class ContaCorrente
    {
        // Conjunta ou individual ou quadro de sócios
        public List<Cliente> Titulares { get; private set; } = new List<Cliente> ();
        public List<Transacao> Extrato { get; private set; } = new List<Transacao>();
        public int Agencia { get; set; }
        public int NumeroConta { get; set; }
        public int TipoConta { get; set; }
        public decimal Saldo { get; private set; } = 0;
        public ContaCorrente (Cliente titular, int agencia, int numeroConta)
        {
            Titulares.Add(titular);
            Agencia = agencia;
            NumeroConta = numeroConta;
        }

        public void Creditar(decimal valor, string operacao)
        {
            if (valor > 0)
            {
                Saldo = Saldo + valor;
                Transacao deposito = new Transacao(DateTime.Now, operacao, valor);
                Extrato.Add(deposito);
            }
        }

        public bool Debitar(decimal valor, string operacao)
        {
            if (valor <= 0) return false;
            if (valor > Saldo) return false;
            Saldo = Saldo - valor;
            Transacao saque = new Transacao(DateTime.Now, operacao, valor);
            Extrato.Add(saque);
            return true;
        }

        public bool Transferir(decimal valor, ContaCorrente favorecido)
        {        
            if (this.Debitar(valor, "Transferencia Enviada"))
            {
                favorecido.Creditar(valor, "Transferencia Recebida");
                return true;
            }
            return false;
        }
        
        public string ObterDocumentoCliente()
        {
            foreach(var titular in Titulares)
            {
                if (titular is PessoaJuridica pj) return pj.Cnpj;
                if (titular is PessoaFisica pf) return pf.Cpf;
            }


            return null;
        }
        public string ObterSocioNome()
        {
            foreach(var titular in Titulares)
            {
                if (titular is PessoaJuridica pj) return string.Join(", ", pj.Socios.Select(s => s.Nome));
            }
            return null;
        }
        public string ObterNome()
        {
            foreach (var titular in Titulares)
            {
                return titular.Nome;
            }
            return null;
        }

        public void EmitirExtrato()
        {
            Console.WriteLine($"\n***************************");
            Console.WriteLine($"Extrato de Conta Corrente");
            Console.WriteLine($"Titular: {this.ObterNome()}");
            Console.WriteLine($"Agencia: {this.Agencia} Conta: {this.NumeroConta}\n");
            foreach (var transacao in Extrato)
            {
                Console.WriteLine($"{transacao.Data} / {transacao.Descricao} / {transacao.Valor}");
            }
            Console.WriteLine($"***************************\n");
        }
    }
}
