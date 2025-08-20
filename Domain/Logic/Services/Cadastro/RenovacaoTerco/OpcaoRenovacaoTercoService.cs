namespace Domain.Logic.Services.Cadastro.RenovacaoTerco
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Cadastro.RenovacaoTerco;
    using Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.RenovacaoTerco;
    using System.Transactions;

    public class OpcaoRenovacaoTercoService : BaseService<OpcaoProfissionalRenovacaoTerco>, IOpcaoRenovacaoTercoService
    {
        private new readonly IOpcaoProfissionalRenovacaoTercoRepository _repository;
        private readonly IProtocoloService _protocoloService;
        private readonly ICalendarioRenovacaoTercoRepository _calendarioRepository;
        private readonly IEntidadeClasseCalendarioRenovacaoTercoRepository _entidadeClasseCalendarioRenovacaoTercoRepository;
        private readonly IProfissionalTituloRenovacaoTercoRepository _profissionalTituloRenovacaoTercoRepository;

        public OpcaoRenovacaoTercoService(IOpcaoProfissionalRenovacaoTercoRepository repository, IProtocoloService protocoloService, ICalendarioRenovacaoTercoRepository calendarioRepository,
            IEntidadeClasseCalendarioRenovacaoTercoRepository entidadeClasseCalendarioRenovacaoTercoRepository, IProfissionalTituloRenovacaoTercoRepository profissionalTituloRenovacaoTercoRepository) : base(repository)
        {
            _repository = repository;
            _protocoloService = protocoloService;
            _calendarioRepository = calendarioRepository;
            _entidadeClasseCalendarioRenovacaoTercoRepository = entidadeClasseCalendarioRenovacaoTercoRepository;
            _profissionalTituloRenovacaoTercoRepository = profissionalTituloRenovacaoTercoRepository;
        }

        public OpcaoProfissionalRenovacaoTerco SalvarOpcao(OpcaoProfissionalRenovacaoTerco opcaoTela, UsuarioLogado usuarioLogado)
        {
            var calendarioRenovacaoTerco = ObterCalendario(opcaoTela.CalendarioRenovacaoTercoID);
            if (!calendarioRenovacaoTerco.EhValido)
            {
                opcaoTela.AdicionarQuebrasDeRegra(calendarioRenovacaoTerco.ObterMensagens());
                return opcaoTela;
            }

            OpcaoProfissionalRenovacaoTerco opcao;
            if (calendarioRenovacaoTerco.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE)
            {
                opcao = new OpcaoProfissionalRenovacaoTerco(calendarioRenovacaoTerco, opcaoTela.EntidadeClasseCalendarioRenovacaoTercoID.HasValue ? _entidadeClasseCalendarioRenovacaoTercoRepository.ObterPorID(opcaoTela.EntidadeClasseCalendarioRenovacaoTercoID.Value) : null, usuarioLogado.PessoaID);
                opcao.EstadoValidoEntidadeClasse();
                if (!opcao.EhValido) return opcao;
            }
            else
            {
                opcao = new OpcaoProfissionalRenovacaoTerco(calendarioRenovacaoTerco, opcaoTela.ProfissionalTituloRenovacaoTercoID.HasValue ? _profissionalTituloRenovacaoTercoRepository.ObterPorID(opcaoTela.ProfissionalTituloRenovacaoTercoID.Value) : null, usuarioLogado.PessoaID);
                opcao.EstadoValidoTitulo();
                if (!opcao.EhValido) return opcao;
            }

            return SalvarOpcao(opcao, opcaoTela.OpcaoProfissionalRenovacaoTercoID > 0 ? _repository.ObterPorID(opcaoTela.OpcaoProfissionalRenovacaoTercoID) : null);
        }

        public OpcaoProfissionalRenovacaoTerco NaoOptar(OpcaoProfissionalRenovacaoTerco opcaoTela, UsuarioLogado usuarioLogado)
        {
            var calendarioRenovacaoTerco = ObterCalendario(opcaoTela.CalendarioRenovacaoTercoID);
            if (!calendarioRenovacaoTerco.EhValido)
            {
                opcaoTela.AdicionarQuebrasDeRegra(calendarioRenovacaoTerco.ObterMensagens());
                return opcaoTela;
            }

            var tipoNaoOptar = calendarioRenovacaoTerco.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE ? ETipoNaoOptouRenovacaoTerco.Entidade_de_Classe : ETipoNaoOptouRenovacaoTerco.Título;
            var opcao = new OpcaoProfissionalRenovacaoTerco(calendarioRenovacaoTerco, tipoNaoOptar, usuarioLogado.PessoaID);
            opcao.EstadoValidoNaoOptar();
            return !opcao.EhValido ? opcao : SalvarOpcao(opcao, opcaoTela.OpcaoProfissionalRenovacaoTercoID > 0 ? _repository.ObterPorID(opcaoTela.OpcaoProfissionalRenovacaoTercoID) : null);
        }

        public OpcaoProfissionalRenovacaoTerco ObterParaAlterarOpcao(int opcaoProfissionalRenovacaoTercoID, UsuarioLogado usuarioLogado)
        {
            var opcao = _repository.ObterPorID(opcaoProfissionalRenovacaoTercoID);
            if (opcao == null)
            {
                opcao = new OpcaoProfissionalRenovacaoTerco();
                opcao.AdicionarQuebraDeRegra("Não foi possível localizar a opção!");
                return opcao;
            }

            opcao.VerificaSePodeSerAlterada(usuarioLogado.PessoaID);
            return opcao;
        }

        private OpcaoProfissionalRenovacaoTerco SalvarOpcao(OpcaoProfissionalRenovacaoTerco opcao, OpcaoProfissionalRenovacaoTerco opcaoAnterior)
        {
            if (opcaoAnterior != null)
            {
                opcaoAnterior.VerificaSePodeSerAlterada(opcao.ProfissionalSistemaID);
                if (!opcaoAnterior.EhValido) return opcaoAnterior;

                opcaoAnterior.Cancelar();
            }

            using (var transacao = new TransactionScope())
            {
                if (opcaoAnterior != null && !_repository.Atualizar(opcaoAnterior))
                    opcao.EhValido = false;

                if (opcao.EhValido)
                {
                    opcao.Protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Pessoa_Física);
                    if (!opcao.Protocolo.EhValido)
                    {
                        opcao.AdicionarQuebrasDeRegra(opcao.Protocolo.ObterMensagens());
                        return opcao;
                    }
                }

                var tipoMsgOpcao = opcao.Calendario.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO ? "do título!" : "de entidade de classe";
                if (opcao.EhValido && _repository.Inserir(opcao))
                {
                    opcao.AdicionarMensagemDeSucesso($"Opção {tipoMsgOpcao} realizada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    opcao.AdicionarQuebraDeRegra($"Não foi possível realizar a opção {tipoMsgOpcao}!");
                    transacao.Dispose();
                }
            }

            return opcao;
        }
        private CalendarioRenovacaoTerco ObterCalendario(int calendarioRenovacaoTercoID)
        {
            var calendarioRenovacaoTerco = _calendarioRepository.ObterPorID(calendarioRenovacaoTercoID);
            if (calendarioRenovacaoTerco != null) return calendarioRenovacaoTerco;

            calendarioRenovacaoTerco = new CalendarioRenovacaoTerco();
            calendarioRenovacaoTerco.AdicionarQuebraDeRegra("Não foi possível obter o calendário!");
            return calendarioRenovacaoTerco;
        }
    }
}