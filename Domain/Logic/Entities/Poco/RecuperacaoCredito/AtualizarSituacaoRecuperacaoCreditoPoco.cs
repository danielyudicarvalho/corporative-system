namespace Domain.Logic.Entities.Poco.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;

    internal class AtualizarSituacaoRecuperacaoCreditoPoco
    {
        internal int QtdTotalRecuperacoes { get; set; }
        internal int Processados { get; set; }
        internal int QtdAtivada { get; set; }
        internal int QtdEmAtraso { get; set; }
        internal string MensagemRetorno { get; set; }

        internal void AtualizarContadorAtivada()
        {
            QtdAtivada++;
        }

        internal void AtualizarContadorEmAtraso()
        {
            QtdEmAtraso++;
        }

        internal void EscreverMensagemRetorno()
        {
            MensagemRetorno = string.Empty;
            if (QtdAtivada == 0 && QtdEmAtraso == 0)
            {
                MensagemRetorno = "Nenhuma Recuperação de Crédito foi atualizada!";
                return;
            }

            if(QtdAtivada > 0)
                MensagemRetorno = $"{QtdAtivada} {(QtdAtivada > 1 ? "Recuperações de Créditos" : "Recuperação de Crédito")} {(QtdAtivada > 1 ? "tiveram" : "teve")} sua situação atualizada para {ESituacaoRecuperacaoCredito.ATIVA.Descricao()}.";

            if(QtdEmAtraso > 0)
                MensagemRetorno += $"</br> {QtdEmAtraso} {(QtdEmAtraso > 1 ? "Recuperações de Créditos" : "Recuperação de Crédito")} {(QtdAtivada > 1 ? "tiveram" : "teve")} sua situação do pagamento atualizada para {ESituacaoPagamentoRecuperacaoCredito.INADIMPLENTE.Descricao()}.";
        }
       
    }
}