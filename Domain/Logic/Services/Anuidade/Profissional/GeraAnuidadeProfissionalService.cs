namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using System;
    using System.Collections.Generic;
    public partial class GeraAnuidadeProfissionalService : BaseService<Titulo>, IGeraAnuidadeProfissionalService, IGeraAnuidadeProfissionalServiceTest
    {
        private new readonly ITituloFinanceiroRepository _repository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IAnuidadeProfissionalService _anuidadeProfissionalService;
        private readonly IRenegociacaoAnuidadeService _renegociacaoAnuidadeService;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IConfiguracaoModuloRepository _configuracaoModuloRepository;
        private const int ParcelaUnica = 1;

        public GeraAnuidadeProfissionalService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IFeriadoRepository feriadoRepository,
            IAnuidadeProfissionalService anuidadeProfissionalService, IRenegociacaoAnuidadeService renegociacaoAnuidadeService, IProfissionalSistemaRepository profissionalSistemaRepository,
            IConfiguracaoModuloRepository configuracaoModuloRepository) : base(repository)
        {
            _repository = repository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _feriadoRepository = feriadoRepository;
            _anuidadeProfissionalService = anuidadeProfissionalService;
            _renegociacaoAnuidadeService = renegociacaoAnuidadeService;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _configuracaoModuloRepository = configuracaoModuloRepository;
        }

        public Titulo GerarDividaAnuidade(ProfissionalSistema profissionalSistema, int exercicioDivida, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            profissionalSistema.VerificaSePodeGerarDividaAnuidade(exercicioDivida);
            if (!profissionalSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return titulo;
            }

            titulo = _anuidadeProfissionalService.MontarDivida(profissionalSistema, exercicioDivida, usuarioLogado);
            if (!titulo.EhValido || !_repository.Inserir(titulo))
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a dívida do exercício {exercicioDivida} para {profissionalSistema.Nome}!");
            else
                titulo.AdicionarMensagemDeSucesso($"Dívida do exercício {exercicioDivida} cadastrada com sucesso!");

            return titulo;
        }

        public Titulo GerarDividaAnuidadeProporcional(ProfissionalSistema profissionalSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            profissionalSistema.VerificaSePodeGerarDividaAnuidade(ano);
            if (!profissionalSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return titulo;
            }

            titulo = _anuidadeProfissionalService.MontarDividaProporcional(profissionalSistema, tipoAnuidade, ano, eMesRegistro, usuarioLogado);
            if (!titulo.EhValido || !_repository.Inserir(titulo))
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a dívida do exercício {ano} para {profissionalSistema.Nome}!");
            else
                titulo.AdicionarMensagemDeSucesso($"Dívida do exercício {ano} cadastrada com sucesso!");

            return titulo;
        }

        public bool InserirAnuidadeEmLote(List<Titulo> anuidades)
        {
            return _repository.Inserir(anuidades);
        }

        public Titulo AtualizarDividaExercicio(int profissionalSistemaID, int ano, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = _profissionalSistemaRepository.ObterPorID(profissionalSistemaID);
            if (profissionalSistema == null)
            {
                var titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Não foi possível obter o profissional informado!");
                return titulo;
            }

            if (profissionalSistema.PossuiAnuidadeExercicioAnteriorEmAberto(ano - 1))
            {
                var titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra($"Profissional possui anuidade anterior em aberto!");
                return titulo;
            }

            profissionalSistema.VerificaSePossuiDividaAtivaValidaParaExercicio(ano);
            profissionalSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(ano);
            if (!profissionalSistema.EhValido)
            {
                var titulo = new Titulo();
                titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return titulo;
            }

            return GerarAnuidadeIndividual(profissionalSistema, ano, usuarioLogado);
        }

        private void AtribuirDescontoEmJaneiroOuFevereiroNaGuia(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, CriterioCobranca criterioCobranca, Guia guia, DateTime dataGeracao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            //Descontos não são acumulativos
            if (!new AnuidadeProfissional().PodeConcederDesconto10Ou5PorCento(profissionalSistema, criterioCobranca, dataGeracao, exercicioGerarAnuidade, exercicioLimiteDescontoEmpresarioIndividual)) return;

            guia.ValorDesconto = criterioCobranca.CalculaValorDeDesconto(guia.Valor, dataGeracao);
        }
        private int? ObterExercicioLimiteDescontoEmpresarioIndividual()
        {
            return _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro;
        }
        private Titulo ValidarProfissionalSistema(ProfissionalSistema profissionalSistema, Titulo titulo, int exercicioAnuidade, bool ehGeracaoAnuidadeAutomatica)
        {
            profissionalSistema.VerificaSePossuiTitulosValidoParaGerarAnuidade(exercicioAnuidade);
            //if (ehGeracaoAnuidadeAutomatica && profissionalSistema.EhVisto) profissionalSistema.VerificaSePossuiEnderecoEmMS();

            profissionalSistema.VerificaSePossuiEnderecoDeCorrespondencia();
            profissionalSistema.VerificaSePossuiRestricaoDeAnuidadeAtiva();
            profissionalSistema.VerificaSeAnuidadeDoTipoIntegralDoExercicioNaoEstaPaga(exercicioAnuidade);

            if (profissionalSistema.EhValido) return titulo;

            titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
            return titulo;
        }
        private Titulo ValidarProfissionalSistemaAtivo(ProfissionalSistema profissionalSistema, Titulo titulo, int exercicioAnuidade, bool ehGeracaoAnuidadeAutomatica)
        {
            profissionalSistema.ProfissionalEsta(ESituacaoProfissionalSistema.ATIVO);
            return ValidarProfissionalSistema(profissionalSistema, titulo, exercicioAnuidade, ehGeracaoAnuidadeAutomatica);
        }
        private Guia GerarGuiaMultaAnuidadeProfissional(CriterioCobranca criterioCobranca, DateTime dataVencimento, decimal valorAnuidade, int exercicio, int usuarioID)
        {
            var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valorAnuidade);
            var acrescimo = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            var guiaMulta = new Guia(usuarioID, valorMulta, exercicio, criterioCobranca, acrescimo.NaturezaFinanceira, acrescimo, dataVencimento, ParcelaUnica, EFormaPagamento.Boleto_Bancário);
            return guiaMulta;
        }
        private void VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas(Titulo titulo)
        {
            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo();
            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
        }
    }
}