namespace Application.Logic.Postagem.DiarioOficial
{
    using Application.Architecture;
    using Application.Interfaces.Modules.Postagem.DiarioOficial;
    using Application.ViewModel.Postagem.DiarioOficial;
    using Application.ViewModel.Postagem.DiarioOficial.Visualizar;
    using global::AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Postagem;
    using Domain.Logic.Interfaces.Service.Modules.Postagem;
    public class PublicacaoDiarioOficialApplication : BaseApplication<PublicacaoDiarioOficial>, IPublicacaoDiarioOficialApplication
    {
        private readonly IPublicacaoDiarioOficialRepository repository;
        private readonly IPublicacaoDiarioOficialService service;

        public PublicacaoDiarioOficialApplication(IPublicacaoDiarioOficialService service, IPublicacaoDiarioOficialRepository repository)
        {
            this.repository = repository;
            this.service = service;
        }

        public InserirPublicacaoDiarioOficialViewModel Inserir(InserirPublicacaoDiarioOficialViewModel viewModel, string nomeBancoArquivo, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<PublicacaoDiarioOficial>(viewModel), Mapper.Map<Anexo>(viewModel.Anexo), nomeBancoArquivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.Id = Entidade.PublicacaoDiarioOficialID;

            return viewModel;
        }

        public VincularAIPublicacaoDiarioOficialViewModel ObterParaVincularAI(int publicacaoDiarioOficialID)
        {
            Entidade = service.ObterParaVincularAutoDeInfracao(publicacaoDiarioOficialID);

            var viewModel = Mapper.Map<VincularAIPublicacaoDiarioOficialViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public VisualizarPublicacaoDiarioOficialViewModel ObterParaVisualizar(int publicacaoDiarioOficialID)
        {
            return Mapper.Map<VisualizarPublicacaoDiarioOficialViewModel>(repository.ObterPorID(publicacaoDiarioOficialID));
        }

        public VincularAIPublicacaoDiarioOficialViewModel VincularAutoInfracao(VincularAIPublicacaoDiarioOficialViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.VincularAutoDeInfracao(viewModel.PublicacaoDiarioOficialID, viewModel.AutosSelecionados, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }
    }
}
