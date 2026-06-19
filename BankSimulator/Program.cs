// See https://aka.ms/new-console-template for more information
using BankSimulator;
using BankSimulator.Cadastro;

Banco meuBanco = new Banco("DevBank", 123, 4567);
meuBanco.AbrirConta();

Console.WriteLine(meuBanco.Correntistas[0].Saldo);

meuBanco.Correntistas[0].Creditar(1000, "Depósito Inicial");
meuBanco.Correntistas[0].Debitar(200, "Saque para teste");
meuBanco.Correntistas[0].EmitirExtrato();






//// Cadastrando cliente
//var clie1 = new PessoaFisica("Renato", "123-11", "12/20/1988", "12341234", "Rua Delfim");
//var clie2 = new PessoaFisica("Yasmim", "321-22", "12/20/1997", "43214321", "Rua Ilha");
//var clie3 = new PessoaFisica("Gil Brother", "111-22", "01/10/1953", "(11)1231-4321", "Rua Guaporé");
//var clie4 = new PessoaJuridica(clie3, "PadariaGil", "1234/0001-11", "17/02/2026", "42424242", "Rua Ubiraci");


//// Abrindo conta nova
//ContaCorrente conta1 = new ContaCorrente(clie1, 1234, 5678);
//ContaCorrente conta2 = new ContaCorrente(clie2, 1234, 9876);
//ContaCorrente conta3 = new ContaCorrente(clie4, 1234, 9920);

//// Testando depósito
//conta1.Creditar(500, "Depósito");
//Console.WriteLine($"Saldo do titular {conta1.ObterNome()}: R${conta1.Saldo}");

//// Testando saque válido
//bool saque1 = conta1.Debitar(300, "Saque");
//Console.WriteLine($"Saque de R$300,00 foi aprovado? {saque1}");
//Console.WriteLine($"Saldo do titular {conta1.ObterNome()}: R${conta1.Saldo}");

//// Testando saque inválido
//bool saque2 = conta1.Debitar(600, "Saque");
//Console.WriteLine($"Saque de R$600,00 foi aprovado? {saque2}");
//Console.WriteLine($"Saldo do titular {conta1.ObterNome()}: R${conta1.Saldo}");

//// Testando transferencia
//Console.WriteLine("\n\n");
//Console.WriteLine($"Saldo do titular {conta1.ObterNome()}: R${conta1.Saldo}");
//Console.WriteLine($"Saldo do titular {conta2.ObterNome()}: R${conta2.Saldo}");
//bool transferencia1 = conta1.Transferir(100, conta2);
//Console.WriteLine($"Transferencia de R$100,00 foi aprovado? {transferencia1}");
//Console.WriteLine($"Saldo do titular {conta1.ObterNome()}: R${conta1.Saldo}");
//Console.WriteLine($"Saldo do titular {conta2.ObterNome()}: R${conta2.Saldo}");

//Console.WriteLine("\n\n");
//Console.WriteLine($"CNPJ da empresa {clie4.Nome} = {clie4.Cnpj}");
//Console.WriteLine($"O CNPJ da conta3 = {conta3.ObterDocumentoCliente()}");
//Console.WriteLine($"O sócio da empresa {conta3.ObterNome()} é {conta3.ObterSocioNome()}");

//// Adiciona um socio a empresa e lista
//clie4.Socios.Add(clie1);
//Console.WriteLine($"Os sócios da empresa {conta3.ObterNome()} são {conta3.ObterSocioNome()}");

//// Emissao de extrato
//conta1.EmitirExtrato();