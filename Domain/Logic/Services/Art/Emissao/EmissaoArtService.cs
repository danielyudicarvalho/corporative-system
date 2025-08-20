namespace Domain.Logic.Services.Art.Emissao
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Financeiro;
    using Entities.Art;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.Art.Cub;
    using Interfaces.Repository.Modules.Art.Tos;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.SistemaLegado.Art;
    using Interfaces.Service.Modules.Art;
    using Interfaces.Service.Modules.Financeiro;
    using static System.DateTime;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    public partial class EmissaoArtService : BaseService<Art>, IEmissaoArtService
    {
        private new readonly IArtRepository _repository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IFinalidadeArtRepository _finalidadeArtRepository;
        private readonly IConvenioRepository _convenioRepository;
        private readonly ICubAtividadeTipoObraServicoArtRepository cubRepository;
        private readonly ITipoObraServicoArtRepository tipoObraServicoArtRepository;
        private readonly IReferenciaCalculoCubRepository referenciaCalculoCubRepository;
        private readonly IEntidadeClasseRepository _entidadeClasseRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly IUnidadeAtividadeArtRepository unidadeAtividadeArtRepository;
        private readonly IAtividadeArtRepository atividadeArtRepository;
        private readonly INivelOperacaoArtRepository nivelOperacaoArtRepository;
        private readonly INumeroArtRaRepository _numeroArtRaRepository;
        private readonly IArtSubstituicaoService _artSubstituicaoService;
        private readonly ITituloFinanceiroArtService _gerarTituloFinanceiroArtService;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IArtSistemaLegadoRepository artSistemaLegadoRepository;
        private readonly IConfiguracaoModuloRepository configuracaoModuloRepository;

        public EmissaoArtService(IArtRepository repository, IProfissionalSistemaRepository profissionalSistemaRepository, IFinalidadeArtRepository finalidadeArtRepository,
             IConvenioRepository convenioRepository, ICubAtividadeTipoObraServicoArtRepository cubRepository, ITipoObraServicoArtRepository tipoObraServicoArtRepository,
             IReferenciaCalculoCubRepository referenciaCalculoCubRepository, IEntidadeClasseRepository entidadeClasseRepository, IPessoaRepository pessoaRepository,
             IUnidadeAtividadeArtRepository unidadeAtividadeArtRepository, IAtividadeArtRepository atividadeArtRepository, INivelOperacaoArtRepository nivelOperacaoArtRepository,
             INumeroArtRaRepository numeroArtRaRepository, IArtSubstituicaoService artSubstituicaoService, ITituloFinanceiroArtService gerarTituloFinanceiroArtService, ICriterioCobrancaRepository criterioCobrancaRepository, IArtSistemaLegadoRepository artSistemaLegadoRepository, IConfiguracaoModuloRepository configuracaoModuloRepository) : base(repository)
        {
            _repository = repository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _finalidadeArtRepository = finalidadeArtRepository;
            _convenioRepository = convenioRepository;
            this.cubRepository = cubRepository;
            this.tipoObraServicoArtRepository = tipoObraServicoArtRepository;
            this.referenciaCalculoCubRepository = referenciaCalculoCubRepository;
            _entidadeClasseRepository = entidadeClasseRepository;
            _pessoaRepository = pessoaRepository;
            this.unidadeAtividadeArtRepository = unidadeAtividadeArtRepository;
            this.atividadeArtRepository = atividadeArtRepository;
            this.nivelOperacaoArtRepository = nivelOperacaoArtRepository;
            _numeroArtRaRepository = numeroArtRaRepository;
            _artSubstituicaoService = artSubstituicaoService;
            _gerarTituloFinanceiroArtService = gerarTituloFinanceiroArtService;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.artSistemaLegadoRepository = artSistemaLegadoRepository;
            this.configuracaoModuloRepository = configuracaoModuloRepository;
        }

        public Art EmitirArt(ETipoArt tipoArt, UsuarioLogado usuarioLogado)
        {
            return EmitirArt(tipoArt, null, usuarioLogado);
        }

        private Art EmitirArt(ETipoArt tipoArt, string numeroArtLegado, UsuarioLogado usuarioLogado)
        {
            var art = !string.IsNullOrEmpty(numeroArtLegado) ?
                new Art(tipoArt, numeroArtLegado, _profissionalSistemaRepository.ObterPorID(usuarioLogado.PessoaID)) :
                new Art(tipoArt, _profissionalSistemaRepository.ObterPorID(usuarioLogado.PessoaID));

            art.EstadoValidoEmitir();
            if (!art.EhValido) return art;

            if (_repository.Inserir(art))
                art.AdicionarMensagemDeSucesso("ART inserida com sucesso!");
            else
                art.AdicionarQuebraDeRegra("Não foi possível inserir a ART!");

            return art;
        }

        public Art SalvarRascunho(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.SalvarRascunho(usuarioLogado);
            if (!art.EhValido) return art;

            if (_repository.Atualizar(art))
                art.AdicionarMensagemDeSucesso("Rascunho salvo com sucesso!");
            else
                art.AdicionarQuebraDeRegra("Não foi possível salvar o rascunho!");

            return art;
        }

        public EnderecoArt ValidarEnderecoArt(EnderecoArt endereco)
        {
            endereco = endereco ?? new EnderecoArt();
            endereco.EstadoValido();
            return endereco;
        }

        public Art ObterArtPendenteParaEmissao(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            return art;
        }

        private void Atualizar(Art art)
        {
            if (!art.EhValido) return;

            if (_repository.Atualizar(art))
                art.AdicionarMensagemDeSucesso($"{art.PassoAtualDescricao} informado com sucesso!");
            else
                art.AdicionarQuebraDeRegra($"Não foi possível informar {art.PassoAtualDescricao}!");
        }
        private Art ObterPorID(int artID, UsuarioLogado usuarioLogado)
        {
            var art = _repository.ObterPorID(artID);
            if (art != null) return art;

            art = new Art();
            art.AdicionarQuebraDeRegra($"Art do profissional {usuarioLogado?.Nome} não encontrada!");
            return art;
        }
        public Art ObterArtValida(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return null;

            if (art.SituacaoValorID != ESituacaoART.SUBSTITUÍDA) return art;

            art = ObterArtSubstituta(art.ArtID);
            return ObterArtValida(art.ArtID, usuarioLogado);
        }

        public Art ConfigurarFaixaArt(Art art)
        {
            //var tipoCriterioCobranca = new TipoCriterioCobranca().ObterTipoCriterioCobracaART(art.TipoArtValorID, art.TipoParticipacaoTecnicaValorID ?? 0);
            //Somente obter este critério, pois nele contém as 3 faixas necessárias para realizar a obtenção da faixa
            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.ART_Obra_ou_Serviço, (art.DataConclusao ?? Today).Year);
            if (criterioCobranca == null)
            {
                art.AdicionarQuebraDeRegra("Não foi possível obter o critério para configurar a faixa!");
                return art;
            }

            var valorContrato = art.ObterValorContrato();
            if (art.TipoArtValorID != ETipoArt.CARGO__FUNÇÃO && valorContrato <= 0)
            {
                art.AdicionarQuebraDeRegra("Não foi possível obter o valor do contrato!");
                return art;
            }

            var valor = criterioCobranca.ObterValorPelaFaixa(valorContrato);
            art.FaixaContrato = criterioCobranca.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(valor);
            art.FaixaCriterioCobrancaID = criterioCobranca.ObterFaixaCriterioCobrancaIDArtPeloValor(valorContrato);

            if (!art.FaixaCriterioCobrancaID.HasValue || art.FaixaContrato <= 0)
                art.AdicionarQuebraDeRegra("Não foi possível configurar a faixa!");

            return art;
        }

        public Art ConfigurarFaixaPagamentoArt(Art art, int criterioCobrancaID, decimal valor)
        {
            if (art.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL) return art;

            if (art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO)
            {
                art.FaixaPagamento = 1;
                return art;
            }

            var criterioCobranca = criterioCobrancaRepository.ObterPorID(criterioCobrancaID);
            if (criterioCobranca == null)
            {
                art.AdicionarQuebraDeRegra("Não foi possível obter o critério para configurar a faixa de pagamento!");
                return art;
            }

            art.FaixaPagamento = criterioCobranca.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(valor);

            if (art.FaixaPagamento <= 0) art.AdicionarQuebraDeRegra("Não foi possível configurar a faixa de pagamento!");

            return art;
        }

    }
}