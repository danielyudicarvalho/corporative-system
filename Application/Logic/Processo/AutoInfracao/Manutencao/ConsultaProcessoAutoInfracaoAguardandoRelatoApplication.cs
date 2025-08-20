namespace Application.Logic.Processo.AutoInfracao.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Processo.AutoInfracao.Manutencao;

    public partial class ConsultaProcessoAutoInfracaoApplication
    {
        public ConsultaProcessoAutoInfracaoViewModel ConsultarProcessosAguardandoRelatoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaAguardandoRelato(viewModel, usuarioLogado.PessoaID);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ProcessosAutoInfracao = Mapper.Map<List<ResultadoConsultaProcessoAutoInfracaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAutoInfracaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        private void PrepararParametrosDaConsultaAguardandoRelato(ConsultaProcessoAutoInfracaoViewModel viewModel, int relatorPessoaID)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && x.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO
                && x.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.RelatorPessoaID == relatorPessoaID);

            PrepararParametrosDaConsultaOuConsultaAguardandoRelatoOuConsultaAguardandoInstrucaoTecnica(viewModel);
        }
    }
}