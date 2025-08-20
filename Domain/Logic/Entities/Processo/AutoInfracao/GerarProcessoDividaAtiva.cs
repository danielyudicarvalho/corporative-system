namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo.AutoInfracao;
    using System.Linq;

    public partial class ProcessoAutoInfracao
    {
        public void VerificaSePodeGerarProcessoDividaAtivaOuDevolverParaInstrucao()
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
            if (!EhValido) return;

            VerificaSeExisteUltimoJulgamentoAtivoComPenalidadeEmGrauMaximoOuMinimo();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        public void VerificaSePodeGerarProcessoDividaAtiva()
        {
            VerificaSePodeGerarProcessoDividaAtivaOuDevolverParaInstrucao();
            if (!EhValido) return;

            if (ProcessoAIJulgamentoValido.Titulo?.PossuiPagamentoComBaixaAutomatica() ?? false)
            {
                AdicionarQuebraDeRegra($"O processo de auto de infração {ProcessoAdministrativo.NumeroProtocoloFormatado} possui título financeiro com pagamento para o julgamento ativo!");
                return;
            }

            //Não se faz necessária a validação, uma vez que o valor a ser obtido não está mais no título financeiro e sim no critério de cobrança
            //VerificaSeUltimoJulgamentoAtivoPossuiTituloFinanceiroGeradoSemPagamentoOuTermoConfissaoValidoComPagamentoEComParcelasEmAberto();

            VerificaSeUltimoJulgamentoAtivoPossuiDataRecebimentoAROuPublicacaoEmDiarioOficial();
            if (!EhValido) return;

            if (ObterAutuado().Pessoa == null || !ObterAutuado().Pessoa.PossuiRestricaoAtiva(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)) return;

            AdicionarQuebraDeRegra($"O autuado do processo de auto de infração {ProcessoAdministrativo.NumeroProtocoloFormatado} possui restrição do tipo {ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa.Descricao()}!");
        }

        private void VerificaSeExisteUltimoJulgamentoAtivoComPenalidadeEmGrauMaximoOuMinimo()
        {
            VerificaSeExisteUltimoJulgamentoAtivo();
            if (!EhValido) return;

            if (ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.HasValue && new[] { ESituacaoPenalidade.Grau_máximo, ESituacaoPenalidade.Manter_em_grau_mínimo }.Contains(ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.Value)) return;

            AdicionarQuebraDeRegra($"O Processo de Auto de Infração {ProcessoAdministrativo?.NumeroProtocoloFormatado} não possui julgamento ativo com penalidade em {ESituacaoPenalidade.Grau_máximo.Descricao()} ou {ESituacaoPenalidade.Manter_em_grau_mínimo.Descricao()}!");
        }
        private void VerificaSeUltimoJulgamentoAtivoPossuiDataRecebimentoAROuPublicacaoEmDiarioOficial()
        {
            if (ProcessoAIJulgamentoValido?.Postagem?.UltimoControlePostagem?.DataRecebimento != null || ProcessoAIJulgamentoValido?.Postagem?.DataPublicacao != null) return;

            AdicionarQuebraDeRegra($"O Processo de Auto de Infração {ProcessoAdministrativo?.NumeroProtocoloFormatado} não possui Data de Recebimento do AR ou Data da Publicação em Diário Oficial para o julgamento ativo!");
        }
    }
}