using System.Linq;

namespace Domain.Logic.Entities.Anuidade.Poco.Cobranca
{
    using Anuidade.Cobranca;
    using ConstantTypes;
    using ConstantTypes.Anuidade.Cobranca;
    using System.Collections.Generic;
    public class AtualizarAndamentoAnuidadeCobrancaPoco
    {
        public List<AnuidadeCobranca> Cobrancas { get; set; } = new List<AnuidadeCobranca>();
        public int Processados { get; set; }
        public int QtdEncerrados { get; set; }
        public int QtdEmPagamentos { get; set; }
        public int QtdEncaminhaParaDividaAtiva { get; set; }
        public int QtdAssinado { get; set; }
        public int QtdGerarAR { get; set; }
        public int QtdGerarDespachoCancelamento { get; set; }
        public int QtdNovaAcaoRemovida { get; set; }
        public string MensagemRetorno { get; internal set; }

        public void AtualizarContadoresNovaSituacao(ESituacaoAnuidadeCobranca situacaoValorID)
        {
            switch (situacaoValorID)
            {
                case ESituacaoAnuidadeCobranca.ENCERRADA:
                    QtdEncerrados++;
                    break;
                case ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA:
                    QtdEncaminhaParaDividaAtiva++;
                    break;
                case ESituacaoAnuidadeCobranca.EM_PAGAMENTO:
                    QtdEmPagamentos++;
                    break;
                case ESituacaoAnuidadeCobranca.ASSINADO:
                    QtdAssinado++;
                    break;
            }
        }

        public void AtualizarContadoresNovaAcao(ENovaAcaoAnuidadeCobranca? novaAcaoValorID)
        {
            switch (novaAcaoValorID)
            {
                case ENovaAcaoAnuidadeCobranca.GerarAR:
                    QtdGerarAR++;
                    break;
                case ENovaAcaoAnuidadeCobranca.Gerar_Despacho_de_Cancelamento:
                    QtdGerarDespachoCancelamento++;
                    break;
                default:
                    QtdNovaAcaoRemovida++;
                    break;
            }
        }

        public void EscreverMensagemRetorno()
        {
            MensagemRetorno = string.Empty;

            if (QtdEncerrados == 0 && QtdEmPagamentos == 0 && QtdEncaminhaParaDividaAtiva == 0 && QtdAssinado == 0 && QtdGerarAR == 0 && QtdGerarDespachoCancelamento == 0 && QtdNovaAcaoRemovida == 0)
            {
                MensagemRetorno = "Nenhuma cobrança de anuidade foi atualizada";
                return;
            }

            if (QtdEncerrados > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdEncerrados, "encerrada");

            if (QtdEmPagamentos > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdEmPagamentos, "em pagamento");

            if (QtdEncaminhaParaDividaAtiva > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdEncaminhaParaDividaAtiva, "encaminhar para dívida ativa");

            if (QtdAssinado > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdAssinado, "assinado");

            if (QtdGerarAR > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaAcaoPorTipo(QtdGerarAR, "Gerar AR");

            if (QtdGerarDespachoCancelamento > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaAcaoPorTipo(QtdGerarDespachoCancelamento, "Gerar Despacho de Cancelamento");

            if (QtdNovaAcaoRemovida > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaAcaoRemovida(QtdNovaAcaoRemovida);
        }

        public void EscreverMensagemDoDominio()
        {
            MensagemRetorno += $"<br/> {string.Join("<br/>", Cobrancas.Select(x => x.ObterMensagensPorExtenso()))}";
        }

        private string EscreverMensagemRetornoNovaSituacaoPorTipo(int qtd, string situacao)
        {
            return $"{EscreverMensagemRetorno(qtd)} sua situação atualizada para {situacao}.<br/>";
        }
        private string EscreverMensagemRetornoNovaAcaoPorTipo(int qtd, string novaAcao)
        {
            return $"{EscreverMensagemRetorno(qtd)} sua nova ação atualizada para {novaAcao}.<br/>";
        }
        private string EscreverMensagemRetornoNovaAcaoRemovida(int qtd)
        {
            return $"{EscreverMensagemRetorno(qtd)} sua nova ação removida.<br/>";
        }
        private string EscreverMensagemRetorno(int qtd)
        {
            return
                $"{qtd} {(qtd > 1 ? "cobranças" : "cobrança")} de anuidade {(qtd > 1 ? "tiveram" : "teve")}";
        }
    }
}