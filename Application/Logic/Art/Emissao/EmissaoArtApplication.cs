namespace Application.Logic.Art.Emissao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using Interfaces.Modules.Cadastro;
    using System.Linq;
    using ViewModel.Art;
    using ViewModel.Art.CargoFuncao;
    using ViewModel.Art.Emissao;
    using ViewModel.Art.Emissao.AtividadeTecnica;
    using ViewModel.Art.Visualizar;
    using ViewModel.SistemaLegado;

    public partial class EmissaoArtApplication : BaseApplication<Art>, IEmissaoArtApplication
    {
        private readonly IEmissaoArtService _service;
        private readonly IArtRepository _repository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly IMunicipioApplication _municipioApp;

        public EmissaoArtApplication(IEmissaoArtService service, IArtRepository repository, IPessoaRepository pessoaRepository, IMunicipioApplication municipioApp)
        {
            _service = service;
            _repository = repository;
            _pessoaRepository = pessoaRepository;
            _municipioApp = municipioApp;
        }

        public CabecalhoArtViewModel ObterCabecalhoArt(int artID)
        {
            return Mapper.Map<CabecalhoArtViewModel>(_repository.ObterPorID(artID)) ?? new CabecalhoArtViewModel();
        }

        public EmissaoArtMenuViewModel ObterPassosParaMenu(int artID)
        {
            return Mapper.Map<EmissaoArtMenuViewModel>(_repository.ObterPorID(artID)) ?? new EmissaoArtMenuViewModel { ArtID = artID };
        }

        public BaseArtViewModel EmitirArt(ETipoArt tipoArt, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EmitirArt(tipoArt, usuarioLogado);

            var viewModel = Mapper.Map<BaseArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public BaseArtViewModel EmitirSubstituicaoArtLegado(string numeroArtLegado, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SubstituirArtLegado(numeroArtLegado, usuarioLogado);

            var viewModel = Mapper.Map<BaseArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtLegadoViewModel ObterArtLegadoParaSubstituir(string numero, UsuarioLogado usuarioLogado)
        {
            var art = _service.ObterArtLegadoParaSubstituir(numero, usuarioLogado);
            var viewModel = Mapper.Map<ArtLegadoViewModel>(art);
            viewModel.AdicionarMensagens(art.ObterMensagens());

            return viewModel;
        }

        public AprovacaoSubstituicaoArtLegadoViewModel DeferirIndeferirSubstituicaoLegado(AprovacaoSubstituicaoArtLegadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.DeferirIndeferirSubstituicaoLegado(viewModel.ArtID ?? 0, viewModel.ESituacaoAprovacaoSubstituicaoARTLegado ?? 0, viewModel.MotivoIndeferimentoSubstituicao, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public EmpresaContratadaArtViewModel ObterParaInformarEmpresaContratada(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<EmpresaContratadaArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmpresaContratadaArtViewModel InformarEmpresaContratada(EmpresaContratadaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarEmpresaContratada(Mapper.Map<Art>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public ContratanteArtViewModel ObterParaInformarDadosContratante(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (Entidade.EhValido) return Entidade.Contratantes.Any() ? Mapper.Map<ContratanteArtViewModel>(Entidade.Contratantes.First()) : Mapper.Map<ContratanteArtViewModel>(Entidade);

            var viewModel = new ContratanteArtViewModel { EhValido = false };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ContratanteArtViewModel InformarDadosContratante(ContratanteArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDadosContratante(Mapper.Map<ContratanteArt>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAtividadeTecnicaArtViewModel ObterParaInformarAtividadeTecnica(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<NovaAtividadeTecnicaArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAtividadeTecnicaArtViewModel InserirAtividadeTecnica(NovaAtividadeTecnicaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarAtividade(Mapper.Map<AtividadeTecnicaArt>(viewModel), usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAtividadeTecnicaArtViewModel EditarAtividadeTecnica(NovaAtividadeTecnicaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EditarAtividade(Mapper.Map<AtividadeTecnicaArt>(viewModel), usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAtividadeTecnicaArtViewModel ExcluirAtividadeTecnica(int artID, int atividadeTecnicaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ExcluirAtividade(artID, atividadeTecnicaID, usuarioLogado);
            var viewModel = Mapper.Map<NovaAtividadeTecnicaArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAtividadeTecnicaArtViewModel ValidarAtividadeTecnica(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ValidarAtividadeTecnica(artID, usuarioLogado);

            var viewModel = Mapper.Map<NovaAtividadeTecnicaArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DeclaracoesEntidadeClasseLeiViewModel ObterParaInformarDeclaracoesEntidadeClasseLei(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<DeclaracoesEntidadeClasseLeiViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DeclaracoesEntidadeClasseLeiViewModel InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDeclaracoesEntidadeClasseLei(Mapper.Map<Art>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarArtViewModel SalvarRascunho(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarRascunho(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VinculoContratualViewModel ObterParaInformarVinculoContratualCargoFuncao(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<VinculoContratualViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VinculoContratualViewModel InformarVinculoContratualCargoFuncao(VinculoContratualViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarVinculoContratualCargoFuncao(viewModel.ArtID, Mapper.Map<VinculoContratual>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EnderecoArtViewModel ValidarEnderecoArt(EnderecoArtViewModel viewModel)
        {
            var endereco = _service.ValidarEnderecoArt(Mapper.Map<EnderecoArt>(viewModel));
            if (endereco.EhValido) return viewModel;

            viewModel.EhValido = false;
            viewModel.AdicionarMensagens(endereco.ObterMensagens());
            return viewModel;
        }

        public EnderecoArtViewModel ObterEConfigurarEnderecoArtContratante(int artID, UsuarioLogado usuarioLogado)
        {
            EnderecoArtViewModel viewModel;

            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (Entidade.EhValido)
                Entidade.VerificaSeContratantePossuiEndereco();

            if (!Entidade.EhValido)
            {
                viewModel = new EnderecoArtViewModel();
                viewModel.AdicionarQuebraDeRegra(Entidade.ObterMensagensPorExtenso());
                return viewModel;
            }

            viewModel = Mapper.Map<EnderecoArtViewModel>(Entidade.Contratantes.First().EnderecoArt);
            viewModel.Municipios = _municipioApp.ObterPorUF(viewModel.UnidadeFederativaID ?? 0).ToList();

            return viewModel;
        }

        public EnderecoArtViewModel ObterEnderecoArtContratante(int artID)
        {
            return Mapper.Map<EnderecoArtViewModel>(_repository.ObterUltimo(x => x.ArtID == artID)?.Contratantes.FirstOrDefault()?.EnderecoArt);
        }

        public VisualizarArtViewModel ObterParaConfirmacaoEmissao(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarArtViewModel ConfirmarEmissao(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ConfirmarEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarArtViewModel Substituir(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Substituir(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarArtViewModel Copiar(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Copiar(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}