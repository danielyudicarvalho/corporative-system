namespace Application.Logic.GestaoDocumento.ProcedimentoOuManual
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoDocumento;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.GestaoDocumento;
    using ViewModel.GestaoDocumento.Manutencao;

    public class ConsultaProcedimentoOuManualApplication : BasePaginacaoPredicadoApplication<ConsultaGeDocViewModel, GeDoc>, IConsultaProcedimentoOuManualApplication
    {
        private readonly IGeDocRepository _repository;

        public ConsultaProcedimentoOuManualApplication(IGeDocRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaGeDocViewModel ConsultarPaginacao(ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Docs = Mapper.Map<List<ResultadoConsultaGeDocViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DataAtualizacao.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public List<ProcedimentoOuManualAcessoRapidoViewModel> ObterProcedimentosOuManuaisPorServicoParaExibicaoDeAjuda(int servicoID, UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<List<ProcedimentoOuManualAcessoRapidoViewModel>>(_repository.ObterProcedimentosOuManuaisPorServicoParaExibicaoDeAjuda(servicoID, usuarioLogado));
        }

        protected override void PrepararParametrosDaConsulta(ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(d => d.SituacaoValorID == ESituacaoGeDoc.ATIVO);
            Predicado = Predicado.And(d => d.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO && !n.PerfilID.HasValue && n.GrupoPerfilValorID == usuarioLogado.GrupoPerfilID)
                || d.Niveis.Any(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO && n.PerfilID.HasValue && n.GrupoPerfilValorID == usuarioLogado.GrupoPerfilID && n.PerfilID == usuarioLogado.PerfilID));

            if (viewModel == null) return;

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(d => d.AreaID == viewModel.AreaID);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(d => d.ServicoID == viewModel.ServicoID);

            if (!string.IsNullOrWhiteSpace(viewModel.PalavraChave))
                Predicado = Predicado.And(d => d.Palavras.Any(p => p.SituacaoValorID == ESituacaoGeDocPalavra.ATIVA && p.PalavraChave.Descricao.Contains(viewModel.PalavraChave)));

            if (viewModel.Versao.HasValue)
                Predicado = Predicado.And(ds => ds.Versao == viewModel.Versao);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(ds => ds.DataProximaRevisao.HasValue && DbFunctions.TruncateTime(ds.DataProximaRevisao).Value >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
                Predicado = Predicado.And(ds => ds.DataProximaRevisao.HasValue && DbFunctions.TruncateTime(ds.DataProximaRevisao).Value <= viewModel.DataFim);

            if (!string.IsNullOrWhiteSpace(viewModel.Descricao))
                Predicado = Predicado.And(ds => ds.Descricao.Contains(viewModel.Descricao));
        }
    }
}