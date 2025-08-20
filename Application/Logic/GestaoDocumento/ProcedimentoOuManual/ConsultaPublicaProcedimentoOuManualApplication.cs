namespace Application.Logic.GestaoDocumento.ProcedimentoOuManual
{
    using System.Collections.Generic;
    using System.Linq;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using LinqKit;
    using Architecture;
    using Application.Interfaces.Modules.GestaoDocumento;
    using Application.ViewModel.GestaoDocumento.ConsultaPublica;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;

    public class ConsultaPublicaProcedimentoOuManualApplication : BasePaginacaoPredicadoApplication<ConsultaPublicaGeDocViewModel, GeDoc>, IConsultaPublicaProcedimentoOuManualApplication
    {
        private readonly IGeDocRepository repository;

        public ConsultaPublicaProcedimentoOuManualApplication(IGeDocRepository repository)
        {
            this.repository = repository;
        }


        public new ConsultaPublicaGeDocViewModel ConsultarPaginacao(ConsultaPublicaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.EstadoValidoConsulta();
            if (!viewModel.EhValido) return viewModel;

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Documentos = Mapper.Map<List<ResultadoConsultaPublicaGeDocViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DataAtualizacao.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaPublicaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(d => d.SituacaoValorID == ESituacaoGeDoc.ATIVO && d.PermiteConsultaExterna);

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(d => d.AreaID == viewModel.AreaID);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(d => d.ServicoID == viewModel.ServicoID);

            if (!string.IsNullOrWhiteSpace(viewModel.PalavraChave))
                Predicado = Predicado.And(d => d.Palavras.Any(p => p.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA && p.PalavraChave.Descricao.Contains(viewModel.PalavraChave)));

        }
    }
}
