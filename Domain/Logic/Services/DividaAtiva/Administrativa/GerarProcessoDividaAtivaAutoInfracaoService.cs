namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.AutoInfracao;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class GerarProcessoDividaAtivaAutoInfracaoService : BaseDividaAtivaAdmService, IGerarProcessoDividaAtivaAutoInfracaoService
    {
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdministrativoService;
        private readonly IProcessoAutoInfracaoService _processoAutoInfracaoService;
        private readonly IProcessoAutoInfracaoRepository _processoAutoInfracaoRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;

        public GerarProcessoDividaAtivaAutoInfracaoService(IDividaAtivaRepository repository,
            IFeriadoRepository feriadoRepository,
            IINPCService inpcService,
            IReceberProcessoAdministrativoService receberProcessoAdministrativoService,
            IProcessoAutoInfracaoService processoAutoInfracaoService,
            IProcessoAutoInfracaoRepository processoAutoInfracaoRepository,
            ICriterioCobrancaRepository criterioCobrancaRepository,
            IRestricaoRepository restricaoRepository,
            ICalculoDataTermoInicialDividaAtivaAIService calculoDataTermoInicialDividaAtivaAIService)
            : base(repository, feriadoRepository, inpcService, restricaoRepository, calculoDataTermoInicialDividaAtivaAIService)
        {
            _receberProcessoAdministrativoService = receberProcessoAdministrativoService;
            _processoAutoInfracaoService = processoAutoInfracaoService;
            _processoAutoInfracaoRepository = processoAutoInfracaoRepository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public ProcessoAutoInfracao ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterProcessoAutoInfracaoPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeGerarProcessoDividaAtivaOuDevolverParaInstrucao();
            return processoAutoInfracao;
        }

        public DateTime CalcularDataTermoInicialDividaAtiva(DateTime data)
        {
            return _calculoDataTermoInicialDividaAtivaAIService.CalcularDataTermoInicialDividaAtivaAI(data);
        }

        public DividaAtivaAI ValoresDataPrescricaoDividaAtiva(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta)
        {
            var dividaAtivaAI = new DividaAtivaAI();
            if (dataTermoInicial != MinValue && dataAutuacao != MinValue && valorMulta > 0)
            {
                dividaAtivaAI.DataPrescricao = dataTermoInicial.CalcularPrazoPrescricional();
                dividaAtivaAI.DataInicioJuros = dividaAtivaAI.GerarDataInicioJuros(dataTermoInicial);
                dividaAtivaAI.ValorDevido = CalcularValorAtualizadoMultaAI(dataTermoInicial, dataAutuacao, valorMulta);
                return dividaAtivaAI;
            }

            dividaAtivaAI.AdicionarQuebraDeRegra("Obrigatório informar a Data do Termo Inicial, Data da Autuação e o Valor da Multa!");
            return dividaAtivaAI;
        }

        public DividaAtiva Gerar(int processoAutoInfracaoID, DateTime dataTermoInicial, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = new DividaAtiva();
            dividaAtiva = ObterParaGerarProcessoDividaAtiva(processoAutoInfracaoID, dividaAtiva);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva = VerificaSePodeGerarProcessoDividaAtiva(dividaAtiva);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva = VerificaSeDataTermoInicilaEhDiaUtilEPossuiExpedienteNoConselho(dividaAtiva, dataTermoInicial);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var valorMulta = ObterValorMulta(dividaAtiva);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                if (!dividaAtiva.ProcessoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue)
                {
                    dividaAtiva = ReceberProcessoAdministrativo(dividaAtiva, usuarioLogado);
                    if (!dividaAtiva.EhValido) return dividaAtiva;
                }

                dividaAtiva = AtualizarSituacaoProcessoAutoInfracao(dividaAtiva, usuarioLogado);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                dividaAtiva = CancelarGuiasBoletosTituloFincaneiroProcessoAutoInfracao(dividaAtiva, usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                dividaAtiva = new DividaAtiva(dividaAtiva.ProcessoAutoInfracao, dataTermoInicial, valorMulta, CalcularValorAtualizadoMultaAI(dataTermoInicial, dividaAtiva.ProcessoAutoInfracao.DataAutuacao, valorMulta), usuarioLogado.UsuarioID);
                dividaAtiva.EstadoValidoGerarDividaAutoInfracao(dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial());
                if (!dividaAtiva.EhValido) return dividaAtiva;

                dividaAtiva.EhValido = _repository.Inserir(dividaAtiva);
                if (dividaAtiva.EhValido) transacao.Complete();
            }

            if (dividaAtiva.EhValido)
                dividaAtiva.AdicionarMensagemDeSucesso("Dívida Ativa gerada com sucesso!");
            else
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível gerar a Dívida Ativa!");

            return dividaAtiva;
        }

        public decimal ObterValorMulta(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterProcessoAutoInfracaoPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return 0;

            return ObterValorMulta(new DividaAtiva { ProcessoAutoInfracao = processoAutoInfracao });
        }

        private DividaAtiva VerificaSePodeGerarProcessoDividaAtiva(DividaAtiva dividaAtiva)
        {
            dividaAtiva.ProcessoAutoInfracao.VerificaSePodeGerarProcessoDividaAtiva();
            if (dividaAtiva.ProcessoAutoInfracao.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAutoInfracao.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva ObterParaGerarProcessoDividaAtiva(int processoAutoInfracaoID, DividaAtiva dividaAtiva)
        {
            dividaAtiva.ProcessoAutoInfracao = ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(processoAutoInfracaoID);
            if (dividaAtiva.ProcessoAutoInfracao.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAutoInfracao.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva CancelarGuiasBoletosTituloFincaneiroProcessoAutoInfracao(DividaAtiva dividaAtiva, int usuarioID)
        {
            var confissaoDivida = dividaAtiva.ProcessoAutoInfracao.ObterUltimaConfissaoDeDividaAtivaValidaComPagamentoEComParcelasEmAberto();
            if (confissaoDivida != null)
            {
                dividaAtiva = CancelarGuiasBoletosTituloFincaneiroConfissaoDividaProcessoAutoInfracao(dividaAtiva, usuarioID);
                return dividaAtiva;
            }

            if (dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.Titulo == null) return dividaAtiva;

            dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.CancelarGuiasSemPagamento(usuarioID);
            if (dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva CancelarGuiasBoletosTituloFincaneiroConfissaoDividaProcessoAutoInfracao(DividaAtiva dividaAtiva, int usuarioID)
        {
            foreach (var parcela in dividaAtiva.ProcessoAutoInfracao.ObterUltimaConfissaoDeDividaAtivaValidaComPagamentoEComParcelasEmAberto().ParcelasAtivas)
            {
                foreach (var guia in parcela.Guias)
                {
                    guia.Cancelar(usuarioID);
                    if (guia.EhValido) continue;

                    dividaAtiva.AdicionarQuebrasDeRegra(guia.ObterMensagens());
                    return dividaAtiva;
                }
            }

            return dividaAtiva;
        }
        private DividaAtiva ReceberProcessoAdministrativo(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = _receberProcessoAdministrativoService.Receber(dividaAtiva.ProcessoAutoInfracao.ProcessoAdministrativoID, usuarioLogado);
            if (processoAdministrativo.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva AtualizarSituacaoProcessoAutoInfracao(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var processoAutInfracaoAtualizarSituacao = new ProcessoAutoInfracao
            {
                ProcessoAutoInfracaoID = dividaAtiva.ProcessoAutoInfracao.ProcessoAutoInfracaoID,
                SituacaoValorID = ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA
            };
            processoAutInfracaoAtualizarSituacao = _processoAutoInfracaoService.AtualizarSituacao(processoAutInfracaoAtualizarSituacao, usuarioLogado);
            if (processoAutInfracaoAtualizarSituacao.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(processoAutInfracaoAtualizarSituacao.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva VerificaSeDataTermoInicilaEhDiaUtilEPossuiExpedienteNoConselho(DividaAtiva dividaAtiva, DateTime dataTermoInicial)
        {
            if (dataTermoInicial == MinValue)
            {
                dividaAtiva.AdicionarQuebraDeRegra("Obrigatório informar a Data do Termo Inicial!");
                return dividaAtiva;
            }

            var restricao = _restricaoRepository.ObterRestricaoInterrompePrazoProcessualFinalizada(dataTermoInicial);
            if (restricao != null)
            {
                dividaAtiva.AdicionarQuebraDeRegra($"A data do termo inicial não pode estar entre o período {restricao.DataInicio.DateToStr()} e {restricao.DataFinal.DateToStr()} de interrupção de prazo processual!");
                return dividaAtiva;
            }

            if (_feriadoRepository.PossuiExpediente(dataTermoInicial)) return dividaAtiva;

            dividaAtiva.AdicionarQuebraDeRegra("A Data do Termo Inicial deve ser um dia útil!");
            return dividaAtiva;
        }
        private decimal ObterValorMulta(DividaAtiva dividaAtiva)
        {
            var confissaoDivida = dividaAtiva.ProcessoAutoInfracao.ObterUltimaConfissaoDeDividaAtiva();
            if (confissaoDivida != null && confissaoDivida.TotalParcelaPaga > 0) return confissaoDivida.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).Sum(p => p.Valor);

            var tipoCriterioCobrancaAutoInfracao = dividaAtiva.ProcessoAutoInfracao.IrregularidadeFiscalizada.Penalidade.ObterTipoCriterioCobrancaProcessoAutoInfracao(dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID ?? 0, dividaAtiva.ProcessoAutoInfracao.ObterAutuado().TipoPessoa);
            if (!tipoCriterioCobrancaAutoInfracao.HasValue)
            {
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível obter o tipo de critério de cobrança!");
                return 0;
            }

            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)tipoCriterioCobrancaAutoInfracao, dividaAtiva.ProcessoAutoInfracao.DataAutuacao.Year);
            if (criterioCobranca == null)
            {
                dividaAtiva.AdicionarQuebraDeRegra($"Não foi possível obter o critério de cobrança do tipo {tipoCriterioCobrancaAutoInfracao.Descricao()} para o exercício {dividaAtiva.ProcessoAutoInfracao.DataAutuacao.Year}!");
                return 0;
            }

            criterioCobranca.VerificaSePossuiValor();
            if (criterioCobranca.EhValido) return criterioCobranca.Valor ?? 0;

            dividaAtiva.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
            return 0;
        }
        private ProcessoAutoInfracao ObterProcessoAutoInfracaoPorID(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = _processoAutoInfracaoRepository.ObterPorID(processoAutoInfracaoID);
            if (processoAutoInfracao != null) return processoAutoInfracao;

            processoAutoInfracao = new ProcessoAutoInfracao();
            processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível obter o Processo de Auto de Infração!");
            return processoAutoInfracao;
        }
    }
}