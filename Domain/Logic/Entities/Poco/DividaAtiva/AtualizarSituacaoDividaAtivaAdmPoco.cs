namespace Domain.Logic.Entities.Poco.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.DividaAtiva;
    using System.Collections.Generic;
    public class AtualizarSituacaoDividaAtivaAdmPoco
    {
        public List<DividaAtiva> Dividas { get; set; } = new List<DividaAtiva>();
        public int Processados { get; private set; }
        public int QtdCDAGerada { get; private set; }
        public int QtdCADIN { get; private set; }
        public int QtdTermo { get; private set; }
        public int QtdPago { get; private set; }
        public int QtdDataVencimentoCartaCobranca { get; private set; }
        public int QtdAnuidadePagaEmCartorio { get;  private set; }
        public int QtdDataPrevisaoInscricaoEmDivida { get; private set; }
        public string MensagemRetorno { get; internal set; }

        internal void AtualizarContadoresNovaSituacao(ESituacaoDividaAtiva situacaoValorID)
        {
            switch (situacaoValorID)
            {
                case ESituacaoDividaAtiva.CDA_GERADA:
                    QtdCDAGerada++;
                    break;
                case ESituacaoDividaAtiva.CADIN:
                    QtdCADIN++;
                    break;
                case ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO:
                    QtdTermo++;
                    break;
            }

        }

        internal void AtualizarProcessados()
        {
            Processados++;
        }

        internal void AtualizarContadoresSituacaoPagamentoQuite()
        {
            QtdPago++;
            
        }

        internal void AtualizarContadoresDataVencimentoCartaCobranca()
        {
            QtdDataVencimentoCartaCobranca++;
            
        }

        internal void AtualizarContadoresAnuidadePagaEmCartorio()
        {
            QtdAnuidadePagaEmCartorio++;
            
        }

        internal void AtualizarContadorDataPrevisaoInscricaoDivida()
        {
            QtdDataPrevisaoInscricaoEmDivida++;
        }

        internal void EscreverMensagemRetorno()
        {
            MensagemRetorno = string.Empty;

            if (QtdCDAGerada > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdCDAGerada, ESituacaoDividaAtiva.CDA_GERADA.Descricao());

            if (QtdCADIN > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdCADIN, ESituacaoDividaAtiva.CADIN.Descricao());

            if (QtdTermo > 0)
                MensagemRetorno += EscreverMensagemRetornoNovaSituacaoPorTipo(QtdTermo, ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO.Descricao());

            if (QtdPago > 0)
                MensagemRetorno += EscreverMensagemRetornoSituacaoPagamentoQuite();

            if (QtdDataVencimentoCartaCobranca > 0)
                MensagemRetorno += EscreverMensagemRetornoDataVencimentoCartaCobranca();

            if (QtdAnuidadePagaEmCartorio > 0)
                MensagemRetorno += EscreverMensagemRetornoAnuidadePagaEmCartorio();

            if (QtdDataPrevisaoInscricaoEmDivida > 0)
                MensagemRetorno += EscreverMensagemRetornoDataPrevisaoInscricaoDivida();

            if (string.IsNullOrEmpty(MensagemRetorno))
                MensagemRetorno = "Nenhuma Dívida Ativa foi atualizada!";
        }

        private string EscreverMensagemRetornoNovaSituacaoPorTipo(int qtd, string situacao)
        {
            return $"{EscreverMensagemRetorno(qtd)} sua situação atualizada para {situacao}.<br/>";
        }
        private string EscreverMensagemRetornoSituacaoPagamentoQuite()
        {
            return $"{EscreverMensagemRetorno(QtdPago)} sua situação de pagamento atualizada para {ESituacaoPagamentoDividaAtivaCobranca.PAGO.Descricao()}.<br/>";
        }
        private string EscreverMensagemRetornoDataVencimentoCartaCobranca()
        {
            return $"{EscreverMensagemRetorno(QtdDataVencimentoCartaCobranca)} sua data de vencimento da carta de cobrança atualizada.<br/>";
        }
        private string EscreverMensagemRetornoAnuidadePagaEmCartorio()
        {
            return $"{EscreverMensagemRetorno(QtdAnuidadePagaEmCartorio)} suas parcelas de anuidade atualizadas para {ESituacaoBaixaAnuidade.BAIXADO_MANUAL.Descricao()}.<br/>";
        }
        private string EscreverMensagemRetornoDataPrevisaoInscricaoDivida()
        {
            return $"{EscreverMensagemRetorno(QtdDataPrevisaoInscricaoEmDivida)} a data de previsão para inscrição em dívida atualizada!";
        }

        private string EscreverMensagemRetorno(int qtd)
        {
            return
                $"{qtd} {(qtd > 1 ? "Dívidas Ativas" : "Dívida Ativa")} {(qtd > 1 ? "tiveram" : "teve")}";
        }
    }
}