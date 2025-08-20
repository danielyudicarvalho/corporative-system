namespace Application.Logic.Processo.Administrativo.ConsultaPublica
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.ConsultaPublica;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.ConsultaPublica;
    using ViewModel.Processo.Administrativo.Manutencao;

    public class ConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication : BasePaginacaoPredicadoApplication<ConsultaPublicaTipoPublicacaoProcessoAdmViewModel, ProcessoAdministrativo>, IConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication
    {
        private readonly IProcessoAdministrativoRepository _repository;

        public ConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication(IProcessoAdministrativoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaPublicaTipoPublicacaoProcessoAdmViewModel ConsultarPaginacao(ConsultaPublicaTipoPublicacaoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ProcessosAdministrativos = Mapper.Map<IEnumerable<ResultadoConsultaProcessoAdministrativoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAdministrativoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaPublicaTipoPublicacaoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            Predicado = Predicado.And(x => x.TipoPublicacoes.Any(t => t.TipoPublicacaoProcessoAdmID == viewModel.TipoPublicacaoProcessoAdmID));

            if (!string.IsNullOrWhiteSpace(viewModel.Assunto))
                Predicado = Predicado.And(x => x.Assunto.Contains(viewModel.Assunto));

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicial.Value);

            if (viewModel.DataFinal.HasValue)
            {
                var datafinal = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataCadastro < datafinal);
            }

        }
    }
}
