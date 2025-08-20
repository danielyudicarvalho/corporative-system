namespace Application.Logic.Cadastro.Noticia
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Noticia;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Noticia;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Noticia;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Cadastro.Noticia;

    public class NoticiaApplication : BaseApplication<Domain.Logic.Entities.Cadastro.Noticia.Noticia>, INoticiaApplication
    {
        private readonly INoticiaService _noticiaService;
        private readonly INoticiaRepository _repository;
        private readonly ISumarioAnexoRepository _sumarioAnexoRepository;

        public NoticiaApplication(INoticiaService noticiaService, INoticiaRepository repository, ISumarioAnexoRepository sumarioAnexoRepository)
        {
            _noticiaService = noticiaService;
            _repository = repository;
            _sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public void Inserir(NoticiaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = Mapper.Map<Domain.Logic.Entities.Cadastro.Noticia.Noticia>(viewModel);
            _noticiaService.CadastrarNoticia(Entidade, nomeBanco, usuarioLogado);
        }

        public void Atualizar(NoticiaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = Mapper.Map<Domain.Logic.Entities.Cadastro.Noticia.Noticia>(viewModel);
            _noticiaService.AtualizarNoticia(Entidade, nomeBanco, usuarioLogado);
        }

        public void Ativar(AtivarNoticiaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _noticiaService.AtivarNoticia(viewModel.NoticiaID, viewModel.Grupos, usuarioLogado);
        }

        public void Cancelar(int noticiaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _noticiaService.CancelarNoticia(noticiaID, usuarioLogado);
        }

        public AtivarNoticiaViewModel ObterNoticiaParaAtivar(int id)
        {
            return Mapper.Map<AtivarNoticiaViewModel>(_repository.ObterNoticiaPendente(id));
        }

        public NoticiaViewModel ObterERegistrarLeitura(int id, UsuarioLogado usuarioLogado)
        {
            var viewModel = Mapper.Map<NoticiaViewModel>(_noticiaService.RegistrarLeitura(id, usuarioLogado));
            if (viewModel.NoticiaID != 0)
            {
                viewModel.Anexo = Mapper.Map<NovoAnexoViewModel>(
                    _sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(viewModel.NoticiaID, typeof(Domain.Logic.Entities.Cadastro.Noticia.Noticia).FullName));
            }

            return viewModel;
        }
    }
}