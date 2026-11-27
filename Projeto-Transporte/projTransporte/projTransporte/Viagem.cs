using System;

namespace projTransporte
{
    internal class Viagem
    {
        private Garagem origem;
        private Garagem destino;
        private Veiculo veiculo;
        private int passageiros;
        private DateTime dataHora;

        public Garagem Origem { get => origem; }
        public Garagem Destino { get => destino; }
        public Veiculo Veiculo { get => veiculo; }
        public int Passageiros { get => passageiros; }
        public DateTime DataHora { get => dataHora; }

        // A van só sai com a lotação completa: passageiros = capacidade.
        public Viagem(Garagem origem, Garagem destino, Veiculo veiculo)
        {
            this.origem = origem;
            this.destino = destino;
            this.veiculo = veiculo;
            this.passageiros = veiculo.Capacidade;
            this.dataHora = DateTime.Now;
        }

        public override string ToString()
        {
            return string.Format("{0:dd/MM/yyyy HH:mm:ss} - Van {1}: {2} -> {3} - {4} passageiros",
                dataHora, veiculo.Numero, origem.Nome, destino.Nome, passageiros);
        }
    }
}
