namespace Domain.Logic.Services.Anuidade.Empresa
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using System;
    public partial class GeraAnuidadeEmpresaService : BaseService<Titulo>, IGeraAnuidadeEmpresaService, IGeraAnuidadeEmpresaServiceTest
    {
        private readonly ITituloFinanceiroRepository repository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IFeriadoRepository feriadoRepository;
        private readonly IAnuidadeEmpresaService anuidadeEmpresaService;
        private readonly IRenegociacaoAnuidadeService renegociacaoAnuidadeService;
        private readonly IEmpresaSistemaRepository empresaSistemaRepository;
        private const int ParcelaUnica = 1;

        public GeraAnuidadeEmpresaService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IFeriadoRepository feriadoRepository,
            IAnuidadeEmpresaService anuidadeEmpresaService, IRenegociacaoAnuidadeService renegociacaoAnuidadeService, IEmpresaSistemaRepository empresaSistemaRepository) : base(repository)
        {
            this.repository = repository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.feriadoRepository = feriadoRepository;
            this.anuidadeEmpresaService = anuidadeEmpresaService;
            this.renegociacaoAnuidadeService = renegociacaoAnuidadeService;
            this.empresaSistemaRepository = empresaSistemaRepository;
        }

        public Titulo GerarDividaAnuidade(EmpresaSistema empresaSistema, int exercicioDivida, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();

            empresaSistema.VerificaSePodeGerarDividaAnuidade(exercicioDivida);
            if (!empresaSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                return titulo;
            }

            titulo = anuidadeEmpresaService.MontarDivida(empresaSistema, exercicioDivida, usuarioLogado);

            if (titulo == null || !titulo.EhValido || !repository.Inserir(titulo))
            {
                titulo = titulo ?? new Titulo();
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a dívida do exercício {exercicioDivida} para {empresaSistema.RazaoSocial ?? empresaSistema.Nome}!");
            }
            else
                titulo.AdicionarMensagemDeSucesso($"Dívida do exercício {exercicioDivida} cadastrada com sucesso para {empresaSistema.RazaoSocial ?? empresaSistema.Nome}!");

            return titulo;
        }

        public Titulo GerarDividaAnuidadeProporcional(EmpresaSistema empresaSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();

            empresaSistema.VerificaSePodeGerarDividaAnuidade(ano);
            if (!empresaSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                return titulo;
            }

            titulo = anuidadeEmpresaService.MontarDividaProporcional(empresaSistema, tipoAnuidade, ano, eMesRegistro, usuarioLogado);

            if (titulo == null || !titulo.EhValido || !repository.Inserir(titulo))
            {
                titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a dívida do exercício {ano} para {empresaSistema.RazaoSocial ?? empresaSistema.Nome}!");
            }
            else
                titulo.AdicionarMensagemDeSucesso($"Dívida do exercício {ano} cadastrada com sucesso para {empresaSistema.RazaoSocial ?? empresaSistema.Nome}!");

            return titulo;
        }

        public Titulo AtualizarDividaExercicio(int empresaSistemaID, int ano, UsuarioLogado usuarioLogado)
        {
            var empresaSistema = empresaSistemaRepository.ObterPorID(empresaSistemaID);
            if (empresaSistema == null)
            {
                var titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra("Não foi possível obter a empresa informada!");
                return titulo;
            }

            if (empresaSistema.PossuiAnuidadeExercicioAnteriorEmAberto(ano - 1))
            {
                var titulo = new Titulo();
                titulo.AdicionarQuebraDeRegra($"Empresa possui anuidade anterior em aberto!");
                return titulo;
            }

            empresaSistema.VerificaSePossuiDividaAtivaValidaParaExercicio(ano);
            empresaSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(ano);
            if (!empresaSistema.EhValido)
            {
                var titulo = new Titulo();
                titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                return titulo;
            }

            return GerarAnuidadeIndividual(empresaSistema, ano, usuarioLogado);
        }

        private Guia GerarGuiaMultaAnuidadeEmpresa(CriterioCobranca criterioCobranca, DateTime dataVencimento, decimal valorAnuidade, int exercicio, int usuarioID)
        {
            var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valorAnuidade);
            var acrescimo = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            var guiaMulta = new Guia(usuarioID, valorMulta, exercicio, criterioCobranca, acrescimo.NaturezaFinanceira, acrescimo, dataVencimento, ParcelaUnica, EFormaPagamento.Boleto_Bancário);
            return guiaMulta;
        }
        private void AtribuirDescontoEmJaneiroOuFevereiroNaGuia(CriterioCobranca criterioCobranca, Guia guia, DateTime dataReferencia)
        {
            if (!criterioCobranca.ExisteDescontoNoPeriodo(dataReferencia)) return;

            guia.ValorDesconto = criterioCobranca.CalculaValorDeDesconto(guia.Valor, dataReferencia);
        }
        private void ValidarEmpresa(EmpresaSistema empresaSistema, Titulo titulo)
        {
            empresaSistema.ValidarTipoEmpresaSistemaParaGerarAnuidade();
            empresaSistema.ValidarTipoEmpresaJuridicaParaGerarAnuidade();
            empresaSistema.EmpresaEstaAtiva();
            empresaSistema.ValidarCapitalSocial();
            empresaSistema.ValidarSeFilialTemMatriz();
            empresaSistema.VerificaSeDataDeValidadeEstaVencida();
            empresaSistema.VerificaSePossuiEnderecoDeCorrespondencia();

            if (empresaSistema.EhValido) return;

            titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
        }
        private void ValidaRestricao(EmpresaSistema empresaSistema, Titulo titulo)
        {

            empresaSistema.VerificaSePossuiRestricaoDeAnuidadeAtiva();
            if (empresaSistema.EhValido) return;

            titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
        }
    }
}