namespace Application.Logic.Cadastro.Noticia
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Noticia;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Noticia;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Cadastro.Noticia;
    public class ConsultaNoticiaHomeApplication : BasePaginacaoPredicadoApplication<ConsultaNoticiaViewModel, Domain.Logic.Entities.Cadastro.Noticia.Noticia>, IConsultaNoticiaHomeApplication
    {
        private readonly INoticiaRepository _repository;
        private readonly ISumarioAnexoRepository _sumarioAnexoRepository;

        public ConsultaNoticiaHomeApplication(INoticiaRepository repository, ISumarioAnexoRepository sumarioAnexoRepository)
        {
            _repository = repository;
            _sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public new ConsultaNoticiaViewModel ConsultarPaginacao(ConsultaNoticiaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            QuantidadePorPagina = (int)ELimite.MINIMO_POR_PAGINA;
            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Noticias = Mapper.Map<IEnumerable<NoticiaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.NoticiaID, viewModel.InicioPesquisa, QuantidadePorPagina));

            foreach (var noticia in viewModel.Noticias)
                noticia.Anexo = Mapper.Map<NovoAnexoViewModel>(_sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(noticia.NoticiaID, typeof(Domain.Logic.Entities.Cadastro.Noticia.Noticia).FullName));

            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaNoticiaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoNoticia.ATIVO);
            Predicado = Predicado.And(x => x.Perfis.Any(p => p.PerfilID == usuarioLogado.PerfilID));
        }
    }
}