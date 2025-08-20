namespace Application.Logic.Receiturario.Bloco
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Bloco;
    using ViewModel.Receituario.BlocoReceitaAgronomica;

    public class BlocoReceitaAgronomicaApplication : BaseApplication<BlocoReceitaAgronomica>, IBlocoReceitaAgronomicaApplication
    {
        private readonly IBlocoReceitaAgronomicaRepository _repository;
        private readonly IBlocoReceitaAgronomicaService _service;

        public BlocoReceitaAgronomicaApplication(IBlocoReceitaAgronomicaService service, IBlocoReceitaAgronomicaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public bool ExisteRelatorio(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            return _repository.EstaAtivoParaImpressao(blocoReceitaAgronomicaID, usuarioLogado);
        }

        public EmissorDeRelatorio EmitirRelatorio(int blocoReceitaAgronomicaID)
        {
            const string _urlRelatorio = "Receituario/BlocoReceitaAgronomica";

            var relatorio = new EmissorDeRelatorio(_urlRelatorio);
            relatorio.AdicionarParametro("id", blocoReceitaAgronomicaID.ToString());
            return relatorio;
        }

        public VisualizarBlocoReceitaAgronomicaViewModel ObterParaVisualizar(int blocoReceitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizar(blocoReceitaAgronomicaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarBlocoReceitaAgronomicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InserirBlocoReceitaAgronomicaViewModel Gerar(InserirBlocoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Gerar(Mapper.Map<BlocoReceitaAgronomica>(viewModel), usuarioLogado);

            viewModel.BlocoReceitaAgronomicaID = Entidade.BlocoReceitaAgronomicaID;
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}