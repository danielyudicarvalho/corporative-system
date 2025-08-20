namespace Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao
{
    public class AtualizarSituacaoTermoConfissaoDividaAtivaPoco
    {
        public int TotalTermos { get; set; }
        public int Processados { get; set; }
        public int QtdAssinado { get; set; }
        public int QtdParcelamentoAtualizado { get; set; }
        public string MensagemRetorno { get; internal set; }

        public void EscreverMensagemRetorno()
        {
            MensagemRetorno = string.Empty;
            if (QtdAssinado == 0 && QtdParcelamentoAtualizado == 0)
            {
                MensagemRetorno = "Nenhum Termo de Confissão de Dívida Ativa foi atualizado!";
                return;
            }

            if (QtdAssinado > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdAssinado);

            if (QtdParcelamentoAtualizado > 0)
                MensagemRetorno += EscreverMensagemRetornoParcelamentoAtualizado(QtdParcelamentoAtualizado);
        }

        private string EscreverMensagemRetornoNovaSituacaoPorTipo(int qtd)
        {
            return $"{EscreverMensagemRetorno(qtd)} sua situação atualizada para ativo.<br/>";
        }
        private string EscreverMensagemRetornoParcelamentoAtualizado(int qtd)
        {
            return $"{EscreverMensagemRetorno(qtd)} seus parcelamentos atualizados.<br/>";
        }
        private string EscreverMensagemRetorno(int qtd)
        {
            return
                $"{qtd} Termo{(qtd > 1 ? "s" : string.Empty)} de Confissão de Dívida Ativa {(qtd > 1 ? "tiveram" : "teve")}";
        }
    }
}