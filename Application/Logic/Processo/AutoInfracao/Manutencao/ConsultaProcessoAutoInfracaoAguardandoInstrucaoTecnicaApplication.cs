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
        public ConsultaProcessoAutoInfracaoViewModel ConsultarProcessosAguardandoInstrucaoTecnicaPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaAguardandoInstrucaoTecnica(viewModel, usuarioLogado.PessoaID);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ProcessosAutoInfracao = Mapper.Map<List<ResultadoConsultaProcessoAutoInfracaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAutoInfracaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        private void PrepararParametrosDaConsultaAguardandoInstrucaoTecnica(ConsultaProcessoAutoInfracaoViewModel viewModel, int analistaTecnicoPessoaID)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && x.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO
                && x.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID == analistaTecnicoPessoaID);

            PrepararParametrosDaConsultaOuConsultaAguardandoRelatoOuConsultaAguardandoInstrucaoTecnica(viewModel);
        }
    }
}