using System;

namespace projTransporte
{
    internal class Veiculo
    {
        private int numero;
        private int capacidade;

        public int Numero { get => numero; set => numero = value; }
        public int Capacidade { get => capacidade; set => capacidade = value; }

        public Veiculo(int numero, int capacidade)
        {
            this.numero = numero;
            this.capacidade = capacidade;
        }

        public Veiculo() : this(0, 0)
        { }

        public override string ToString()
        {
            return "Van " + numero + " (capacidade: " + capacidade + ")";
        }

        // Compara pelo número da van.
        public override bool Equals(object obj)
        {
            Veiculo outro = obj as Veiculo;
            return outro != null && this.numero == outro.numero;
        }

        public override int GetHashCode()
        {
            return numero.GetHashCode();
        }
    }
}
