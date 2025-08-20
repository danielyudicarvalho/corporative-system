namespace Application.Logic.Cadastro.Noticia
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Noticia;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Noticia;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Cadastro.Noticia;

    public class ConsultaNoticiaApplication : BasePaginacaoPredicadoApplication<ConsultaNoticiaViewModel, Domain.Logic.Entities.Cadastro.Noticia.Noticia>, IConsultaNoticiaApplication
    {
        private readonly INoticiaRepository _repository;
        private readonly ISumarioAnexoRepository _sumarioAnexoRepository;

        public ConsultaNoticiaApplication(INoticiaRepository repository, ISumarioAnexoRepository sumarioAnexoRepository)
        {
            _repository = repository;
            _sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public new ConsultaNoticiaViewModel ConsultarPaginacao(ConsultaNoticiaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Noticias = Mapper.Map<IEnumerable<NoticiaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.NoticiaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public NoticiaViewModel ObterPorID(int noticiaID)
        {
            var viewModel = Mapper.Map<NoticiaViewModel>(_repository.ObterPorID(noticiaID));

            if (viewModel != null)
                viewModel.Anexo = Mapper.Map<NovoAnexoViewModel>(_sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(viewModel.NoticiaID, typeof(Domain.Logic.Entities.Cadastro.Noticia.Noticia).FullName));

            return viewModel;
        }

        public IEnumerable<ApresentacaoNoticiaViewModel> ObterNoticiasParaApresentacaoPorPerfilID(int perfilID)
        {
            var noticias = Mapper.Map<IEnumerable<ApresentacaoNoticiaViewModel>>(_repository.ObterNoticiasParaApresentacaoPorPerfilID(perfilID));
            if (noticias == null) return null;

            foreach (var noticia in noticias)
                noticia.PossuiImagem = _sumarioAnexoRepository.PossuiAnexo(noticia.NoticiaID, typeof(Domain.Logic.Entities.Cadastro.Noticia.Noticia).FullName);

            return noticias;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaNoticiaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrEmpty(viewModel?.Titulo))
                Predicado = Predicado.And(x => x.Titulo.Contains(viewModel.Titulo));

            if (!string.IsNullOrEmpty(viewModel?.Descricao))
                Predicado = Predicado.And(x => x.Descricao.Contains(viewModel.Descricao));

            if (viewModel?.SituacaoValorID != null)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel?.DataInicial != null)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicial);

            if (viewModel?.DataFinal != null)
            {
                var dataFinal = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataCadastro < dataFinal);
            }
        }
    }
}