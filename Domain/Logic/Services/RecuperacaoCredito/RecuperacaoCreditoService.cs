namespace Domain.Logic.Services.RecuperacaoCredito
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.RecuperacaoCredito;

    public partial class RecuperacaoCreditoService : BaseRecuperacaoCreditoService, IRecuperacaoCreditoService
    {
        private readonly IRecuperacaoCreditoCalendarioRepository _calendarioRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly INovoProcessoAdministrativoService _novoProcessoAdmService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IDocumentoService _documentoService;
        private readonly ITramitarProcessoAdministrativoService _tramitarProcessoAdmService;

        public RecuperacaoCreditoService(IRecuperacaoCreditoRepository repository, IRecuperacaoCreditoCalendarioRepository recuperacaoCreditoCalendarioRepository, IPessoaRepository pessoaRepository, INovoProcessoAdministrativoService novoProcessoAdmService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService, ITramitarProcessoAdministrativoService tramitarProcessoAdmService) : base(repository)
        {
            _calendarioRepository = recuperacaoCreditoCalendarioRepository;
            _pessoaRepository = pessoaRepository;
            _novoProcessoAdmService = novoProcessoAdmService;
            _documentoProcessoAdmService = documentoProcessoAdmService;
            _documentoService = documentoService;
            _tramitarProcessoAdmService = tramitarProcessoAdmService;
        }

        public int ObterQuantidadeMaximaParcelamento()
        {
            return _calendarioRepository.ObterCalendarioVigente()?.QuantidadeMaximaParcelas ?? 0;
        }

        public RecuperacaoCredito VerificaSePossuiCalendarioVigente()
        {
            var recuperacaoCredito = new RecuperacaoCredito();

            if (!_calendarioRepository.ExisteCalendarioVigente())
                recuperacaoCredito.AdicionarQuebraDeRegra("Não existe Calendário Vigente para o Programa de Recuperação de Crédito!");

            return recuperacaoCredito;
        }

        public RecuperacaoCredito ObterPorIDValidandoPasso(int recuperacaoCreditoID, EPassoRecuperacaoCredito passo)
        {
            var recuperacao = ObterPorID(recuperacaoCreditoID);

            if (recuperacao.EhValido)
                recuperacao.VerificaSePodeSalvarDadosDoPasso(passo);

            return recuperacao;
        }

        public RecuperacaoCredito ObterParaVisualizarVerificandoSePodeAcessarInformacao(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.VerificaSePodeAcessarInformacao(usuarioLogado, recuperacaoCredito.PessoaID);
            return recuperacaoCredito;
        }
    }
}