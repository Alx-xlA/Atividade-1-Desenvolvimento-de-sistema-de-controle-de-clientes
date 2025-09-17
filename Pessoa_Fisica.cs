using System;

namespace Atividade
{
    public class Pessoa_Fisica : Clientes
    {
        public string Cpf { get; set; } = null!;
        public string Rg { get; set; } = null!;

        public override void PagarImposto(float v)
        {
            this.Valor = v;
            this.ValorImposto = this.Valor * 0.10f; // Imposto de 10% para PF
            this.Total = this.Valor + this.ValorImposto;
        }

        public void ExibirDados()
        {
            Console.WriteLine($"\n--- Dados da Pessoa Física ---");
            Console.WriteLine($"Nome: {this.Nome}");
            Console.WriteLine($"Endereço: {this.Endereco}");
            Console.WriteLine($"CPF: {this.Cpf}");
            Console.WriteLine($"RG: {this.Rg}");
            Console.WriteLine($"Valor da Compra: R${this.Valor:F2}");
            Console.WriteLine($"Imposto a ser Pago: R${this.ValorImposto:F2}");
            Console.WriteLine($"Valor Total: R${this.Total:F2}");
        }
    }
}