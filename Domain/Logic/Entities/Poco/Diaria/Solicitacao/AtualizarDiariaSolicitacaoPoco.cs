namespace Domain.Logic.Entities.Poco.Diaria.Solicitacao
{
    using System.Collections.Generic;

    public class AtualizarDiariaSolicitacaoPoco
    {
        public int QtdTotal { get; set; }
        public int QtdProcessados { get; set; }
        public int Total { get; set; }
        public int TotalAtualizados { get; set; }
        public List<string> Mensagens { get; set; } = new List<string>();

        public void AdicionarMensagem(string mensagem, bool foiAtualizado)
        {
            Mensagens.Add(mensagem);
            if (foiAtualizado)
                TotalAtualizados++;
        }

        public void AtribuirTotalLimpandoTotalAtualizados(int total)
        {
            Total = total;
            TotalAtualizados = 0;
        }
    }
}