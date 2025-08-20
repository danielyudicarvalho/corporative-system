namespace Domain.Logic.Entities.Poco.Processo.AutoInfracao
{
    using System.Collections.Generic;

    public class AtualizarProcessoAIPoco
    {
        public int QtdTotalProcessos { get; set; }
        public int QtdProcessados { get; set; }
        public int TotalProcessos { get; set; }
        public int TotalProcessosAtualizados { get; set; }

        public List<string> Mensagens { get; set; } = new List<string>();

        public void AtribuirTotalProcessosLimpandoTotalAtualizados(int total)
        {
            TotalProcessos = total;
            TotalProcessosAtualizados = 0;
        }
    }
}