using System;

namespace projTransporte
{
    // Linha do relatório de encerramento da jornada (uma por veículo).
    internal class ResumoVeiculo
    {
        private Veiculo veiculo;
        private int qtdeViagens;
        private int passageiros;

        public Veiculo Veiculo { get => veiculo; }
        public int QtdeViagens { get => qtdeViagens; }
        public int Passageiros { get => passageiros; }

        public ResumoVeiculo(Veiculo veiculo, int qtdeViagens, int passageiros)
        {
            this.veiculo = veiculo;
            this.qtdeViagens = qtdeViagens;
            this.passageiros = passageiros;
        }

        public override string ToString()
        {
            return string.Format("Van {0}: {1} viagem(ns), {2} passageiros transportados",
                veiculo.Numero, qtdeViagens, passageiros);
        }
    }
}
