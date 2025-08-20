namespace Application.Logic.Processo.Administrativo.ControlePostagem
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.ControlePostagem;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Postagem.Vincular;

    public class ConsultaProcessoAdmVincularPostagemApplication : BasePaginacaoPredicadoApplication<VincularControlePostagemPesquisaViewModel, ProcessoAdministrativo>, IConsultaProcessoAdmVincularPostagemApplication
    {
        private readonly IProcessoAdministrativoRepository _repository;

        public ConsultaProcessoAdmVincularPostagemApplication(IProcessoAdministrativoRepository repository)
        {
            _repository = repository;
        }

        public new VincularControlePostagemPesquisaViewModel ConsultarPaginacao(VincularControlePostagemPesquisaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<List<ResultadoPesquisaVincularControlePostagemViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAdministrativoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(VincularControlePostagemPesquisaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.NumeroProtocolo.Equals(soNumeros));
            }

            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpjInteressado)));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.Interessados.Any(i => i.Nome.ToLower().Contains(viewModel.NomeInteressado.ToLower())));

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(x => x.ServicoID == viewModel.ServicoID);

            if (viewModel.AreaAtualID.HasValue)
                Predicado = Predicado.And(x => x.AreaAtualID == viewModel.AreaAtualID);

        }
    }
}