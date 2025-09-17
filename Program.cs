using System;

namespace Atividade
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite 'f' para Pessoa Física ou 'j' para Pessoa Jurídica:");
            string tipoPessoa = Console.ReadLine()!;

            if (tipoPessoa.ToLower() == "f")
            {
                Pessoa_Fisica pessoaFisica = new Pessoa_Fisica();
                Console.WriteLine("Digite o nome do cliente:");
                pessoaFisica.Nome = Console.ReadLine()!;
                Console.WriteLine("Digite o endereço:");
                pessoaFisica.Endereco = Console.ReadLine()!;
                Console.WriteLine("Digite o CPF:");
                pessoaFisica.Cpf = Console.ReadLine()!;
                Console.WriteLine("Digite o RG:");
                pessoaFisica.Rg = Console.ReadLine()!;
                Console.WriteLine("Digite o valor da compra:");
                float valor = float.Parse(Console.ReadLine()!);
                
                pessoaFisica.PagarImposto(valor);
                pessoaFisica.ExibirDados();
            }
            else if (tipoPessoa.ToLower() == "j")
            {
                Pessoa_Juridica pessoaJuridica = new Pessoa_Juridica();
                Console.WriteLine("Digite o nome do cliente:");
                pessoaJuridica.Nome = Console.ReadLine()!;
                Console.WriteLine("Digite o endereço:");
                pessoaJuridica.Endereco = Console.ReadLine()!;
                Console.WriteLine("Digite o CNPJ:");
                pessoaJuridica.Cnpj = Console.ReadLine()!;
                Console.WriteLine("Digite a Inscrição Estadual:");
                pessoaJuridica.Ie = Console.ReadLine()!;
                Console.WriteLine("Digite o valor da compra:");
                float valor = float.Parse(Console.ReadLine()!);
                
                pessoaJuridica.PagarImposto(valor);
                pessoaJuridica.ExibirDados();
            }
            else
            {
                Console.WriteLine("Opção inválida. Por favor, digite 'f' ou 'j'.");
            }
        }
    }
}