using System;

namespace Atividade
{
    public abstract class Clientes
    {
        // Encapsulamento: Propriedades que protegem o acesso direto aos dados
        public string Nome { get; set; } = null!;
        public string Endereco { get; set; } = null!;
        
        // Atributos privados para o cálculo do imposto
        private float _valor;
        private float _valorImposto = 0f;
        private float _total = 0f;

        // Propriedades públicas que controlam o acesso aos atributos privados
        public float Valor
        {
            get => _valor;
            set
            {
                if (value >= 0)
                {
                    _valor = value;
                }
                else
                {
                    Console.WriteLine("O valor da compra não pode ser negativo.");
                }
            }
        }

        public float ValorImposto
        {
            get => _valorImposto;
            protected set => _valorImposto = value;
        }

        public float Total
        {
            get => _total;
            protected set => _total = value;
        }

        public virtual void PagarImposto(float v)
        {
            this.Valor = v;
            this.ValorImposto = this.Valor * 0.10f; // Imposto padrão de 10%
            this.Total = this.Valor + this.ValorImposto;
        }
    }
}