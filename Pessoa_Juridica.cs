using System;

namespace Atividade
{
    public class Pessoa_Juridica : Clientes
    {
        public string Cnpj { get; set; } = null!;
        public string Ie { get; set; } = null!;

        public override void PagarImposto(float v)
        {
            this.Valor = v;
            this.ValorImposto = this.Valor * 0.20f; // Imposto de 20% para PJ
            this.Total = this.Valor + this.ValorImposto;
        }

        public void ExibirDados()
        {
            Console.WriteLine($"\n--- Dados da Pessoa Jurídica ---");
            Console.WriteLine($"Nome: {this.Nome}");
            Console.WriteLine($"Endereço: {this.Endereco}");
            Console.WriteLine($"CNPJ: {this.Cnpj}");
            Console.WriteLine($"IE: {this.Ie}");
            Console.WriteLine($"Valor da Compra: R${this.Valor:F2}");
            Console.WriteLine($"Imposto a ser Pago: R${this.ValorImposto:F2}");
            Console.WriteLine($"Valor Total: R${this.Total:F2}");
        }
    }
}