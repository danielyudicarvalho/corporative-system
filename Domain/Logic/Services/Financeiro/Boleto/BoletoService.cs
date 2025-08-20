namespace Domain.Logic.Services.Financeiro.Boleto
{
    using Architecture;
    using ConstantTypes;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.Financeiro.Poco;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class BoletoService : BaseService<Boleto>, IBoletoService
    {
        private readonly IBoletoRepository repository;
        private readonly ICaixaRepository caixaRepository;
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IINPCService _inpcService;
        private readonly ITituloFinanceiroRepository _tituloFinanceiroRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;

        public BoletoService(IBoletoRepository repository, ICaixaRepository caixaRepository, IFeriadoRepository feriadoRepository, IINPCService inpcService, ITituloFinanceiroRepository tituloFinanceiroRepository, ICriterioCobrancaRepository criterioCobrancaRepository) : base(repository)
        {
            this.repository = repository;
            this.caixaRepository = caixaRepository;
            _feriadoRepository = feriadoRepository;
            _inpcService = inpcService;
            _tituloFinanceiroRepository = tituloFinanceiroRepository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
        }

        public Boleto ObterOuGerarBoletoParaImpressao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            return ObterOuGerarBoletoParaImpressao(false, false, tituloID, numeroParcela, usuarioLogado);
        }

        public Boleto ObterOuGerarBoletoParaImpressaoBloqueandoImpressaoManutencao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            return ObterOuGerarBoletoParaImpressao(true, true, tituloID, numeroParcela, usuarioLogado);
        }

        public Boleto ObterOuGerarBoletoParaImpressaoBloqueandoSegundaViaManutencao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            return ObterOuGerarBoletoParaImpressao(false, true, tituloID, numeroParcela, usuarioLogado);
        }

        public Boleto GerarBoleto(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            return GerarBoletoParaGuias(false, false, pessoa, guias.ToList(), mensagem, mensagemCriterio, null, usuarioLogado.UsuarioID);
        }

        public Boleto GerarBoleto(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            return GerarBoletoParaGuias(false, false, pessoa, guias.ToList(), mensagem, mensagemCriterio, dataVencimento, usuarioLogado.UsuarioID);
        }

        public Boleto GerarBoletoBloqueandoImpressaoManutencao(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            return GerarBoletoParaGuias(true, true, pessoa, guias.ToList(), mensagem, mensagemCriterio, null, usuarioLogado.UsuarioID);
        }

        public Boleto GerarBoletoBloqueandoImpressaoManutencao(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            return GerarBoletoParaGuias(true, true, pessoa, guias.ToList(), mensagem, mensagemCriterio, dataVencimento, usuarioLogado.UsuarioID);
        }

        public Boleto GerarBoletoBloqueandoSegundaViaManutencao(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            var listaGuias = guias.ToList();
            return GerarBoletoParaGuias(false, true, pessoa, listaGuias, MontarMensagemGerarBoletoParaImpressao(listaGuias, listaGuias.First().Titulo), mensagemCriterio, dataVencimento, usuarioLogado.UsuarioID);
        }

        public Boleto GerarBoletoBloqueandoSegundaViaManutencao(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            return GerarBoletoParaGuias(false, true, pessoa, guias.ToList(), mensagem, mensagemCriterio, null, usuarioLogado.UsuarioID);
        }

        public Boleto GerarBoletoBloqueandoSegundaViaManutencao(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            return GerarBoletoParaGuias(false, true, pessoa, guias.ToList(), mensagem, mensagemCriterio, dataVencimento, usuarioLogado.UsuarioID);
        }

        public ConsultaBoletoBaixadoPoco PodeEmitirRelatorioBoletosBaixados(ConsultaBoletoBaixadoPoco consultaBoletoBaixado)
        {
            if (!consultaBoletoBaixado.EstadoValido()) return consultaBoletoBaixado;

            var boletos = repository.ObterBoletosBaixadosPorTiposDeCriteriosEPeriodo(consultaBoletoBaixado.TiposDeCriterioCobranca, consultaBoletoBaixado.PeriodoBaixaInicial, consultaBoletoBaixado.PeriodoBaixaFinal);
            if (boletos.Any()) return consultaBoletoBaixado;

            consultaBoletoBaixado.AdicionarQuebraDeRegra("Não existem boletos baixados para o(s) critério(s) e período informado(s)!");
            return consultaBoletoBaixado;
        }

        public Boleto ObterPorNossoNumero(string nossoNumero)
        {
            var boleto = repository.ObterPorNossoNumero(nossoNumero);
            if (boleto != null) return boleto;

            boleto = new Boleto();
            boleto.AdicionarQuebraDeRegra($"Não foi possível localizar o boleto com o nosso número {nossoNumero}!");
            return boleto;
        }

        public IQueryable<Boleto> ObterBoletosBaixadosPorRetornoOnlineParaBaixarParcelaAnuidade()
        {
            return repository.ObterBoletosBaixadosPorRetornoOnlineParaBaixarParcelaAnuidade();
        }

        public Boleto AtualizarParaRotinaExecutada(string nossoNumero, int usuarioID)
        {
            var boleto = ObterPorNossoNumero(nossoNumero);
            if (!boleto.EhValido) return boleto;

            boleto.AtribuirExecutouRotinaAposBaixa(EBoleano.SIM, usuarioID);

            if (repository.Atualizar(boleto))
                boleto.AdicionarMensagemDeSucesso($"Boleto {nossoNumero} atualizado com sucesso!");
            else
                boleto.AdicionarQuebraDeRegra($"Não foi possível atualizar o boleto {nossoNumero}!");

            return boleto;
        }

        public Boleto CancelarBaixaPorRetornoOnLine(int boletoID, UsuarioLogado usuarioLogado)
        {
            var boleto = ObterPorID(boletoID);

            if (!boleto.EhValido) return boleto;

            boleto.CancelarBaixaPorRetornoOnLine(usuarioLogado.UsuarioID);

            if (!boleto.EhValido) return boleto;

            if(repository.Atualizar(boleto))
                boleto.AdicionarMensagemDeSucesso("A baixa pelo retorno on-line foi cancelada com sucesso!");
            else
                boleto.AdicionarQuebraDeRegra("Não foi possível cancelar a baixa pelo retorno on-line!");

            return boleto;
        }

        private Boleto ObterOuGerarBoletoParaImpressao(bool bloqueiaImpressaoManutencao, bool bloqueiaSegundaViaManutencao, int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var boleto = new Boleto();

            var titulo = _tituloFinanceiroRepository.ObterPorID(tituloID);
            if (titulo == null)
            {
                boleto.AdicionarQuebraDeRegra("Não foi possível obter o título financeiro!");
                return boleto;
            }

            titulo.VerificaSePodeObterOuGerarBoletoParaImpressao(numeroParcela);
            if (!titulo.EhValido)
            {
                boleto.AdicionarQuebrasDeRegra(titulo.ObterMensagens());
                return boleto;
            }

            boleto = titulo.ObterBoletoPorParcela(numeroParcela);
            if (boleto != null) return boleto;

            //gerar boleto
            var guias = titulo.ObterGuiasAtivasPorParcela(numeroParcela).ToList();
            var mensagemBoleto = MontarMensagemGerarBoletoParaImpressao(guias, titulo);
            boleto = GerarBoletoAtribuindoGuias(bloqueiaImpressaoManutencao, bloqueiaSegundaViaManutencao, titulo.Pessoa, guias, null, mensagemBoleto, string.Empty, usuarioLogado.UsuarioID);
            if (!boleto.EhValido) return boleto;

            if (!repository.Inserir(boleto)) boleto.AdicionarQuebraDeRegra($"Não foi possível gerar o boleto para a parcela nº {numeroParcela}!");

            return boleto;
        }
        private Boleto ObterPorID(int boletoID)
        {
            var boletoAtual = repository.ObterPorID(boletoID);
            if (boletoAtual != null) return boletoAtual;

            boletoAtual = new Boleto();
            boletoAtual.AdicionarQuebraDeRegra("Boleto não encontrado!");
            return boletoAtual;
        }
        private string MontarMensagemGerarBoletoParaImpressao(List<Guia> guias, Titulo titulo)
        {
            var numeros = guias.Select(t => t.NumeroParcela).Distinct();

            var parcela = titulo.EhParcelamento && numeros.Count() > 1 ? $" - Parcelas {string.Join(", ", numeros)} de {titulo.TotalParcelas}" : titulo.EhParcelamento ? $" - Parcela {numeros.First()}/{titulo.TotalParcelas}" : string.Empty;

            var anuidade = titulo.TituloEhDeAnuidade() ? $" referente ao(s) exercício(s) {titulo.ObterExerciciosAnuidadeString()} " : string.Empty;

            return $"{guias.First(g => g.EhGuiaPrincipal).CriterioCobranca.TipoCriterioCobranca.Descricao}{anuidade}{(string.IsNullOrWhiteSpace(titulo.MensagemBoleto) ? string.Empty : $" - {titulo.MensagemBoleto}")}{parcela}";
        }
        private void GerarNossoNumero(Boleto boleto)
        {
            var sequencia = repository.RetornaSequenciaNossoNumero();
            if (sequencia == 0)
            {
                boleto.AdicionarQuebraDeRegra("Erro ao gera nosso número!");
                return;
            }

            boleto.ConfiguraNossoNumero(sequencia.ToString());
        }
        private Boleto GerarBoletoParaGuias(bool bloqueiaImpressaoManutencao, bool bloqueiaSegundaViaManutencao, Pessoa pessoa, List<Guia> guias, string mensagem, string mensagemCriterio, DateTime? dataVencimento, int usuarioID)
        {
           return GerarBoleto(bloqueiaImpressaoManutencao, bloqueiaSegundaViaManutencao, pessoa, ref guias, mensagem, mensagemCriterio, dataVencimento, usuarioID);
            
        }

        private Boleto GerarBoletoAtribuindoGuias(bool bloqueiaImpressaoManutencao, bool bloqueiaSegundaViaManutencao, Pessoa pessoa, List<Guia> novasGuias, DateTime? dataVencimento, string mensagem, string mensagemCriteriosCobranca, int usuarioID)
        {
           return GerarBoleto(bloqueiaImpressaoManutencao, bloqueiaSegundaViaManutencao, pessoa, ref novasGuias, mensagem, mensagemCriteriosCobranca, dataVencimento, usuarioID);
        }

        private Boleto GerarBoleto(bool bloqueiaImpressaoManutencao, bool bloqueiaSegundaViaManutencao, Pessoa pessoa, ref List<Guia> guias, string mensagem, string mensagemCriterio, DateTime? dataVencimento, int usuarioID)
        {
            var boleto = new Boleto();
            pessoa.VerificaSePossuiEnderecoDeCorrespondencia();
            if (!pessoa.EhValido)
            {
                boleto.AdicionarQuebrasDeRegra(pessoa.ObterMensagens());
                return boleto;
            }

            var caixa = caixaRepository.ObterCaixaAtivoBoleto();
            if (caixa == null)
            {
                boleto.AdicionarQuebraDeRegra("Não foi possível obter o caixa!");
                return boleto;
            }

            caixa.ValidarCaixaBoleto();
            if (!caixa.EhValido)
            {
                boleto.AdicionarQuebrasDeRegra(caixa.ObterMensagens());
                return boleto;
            }

            dataVencimento = dataVencimento ?? guias.First().DataVencimento;

            if (dataVencimento < Today)
            {
                dataVencimento = ObtemDataVencimento(guias.First(g => g.EhGuiaPrincipal).CriterioCobranca, null);
                GerarNovaGuiaINPCNovoBoleto(ref guias, ref boleto, usuarioID);
                if (!boleto.EhValido) return boleto;
            }
            else
                dataVencimento = ObtemDataVencimento(dataVencimento);

            var valorTotal = decimal.Round(guias.Sum(g => g.ObterValorDevido()), 2);

            var convenio = caixa.ContaBancaria.ObterConvenioPorGrupoParticionamentoID(guias.First().NaturezaFinanceira.GrupoParticionamentoID ?? 0);
            if (convenio == null)
            {
                boleto.AdicionarQuebraDeRegra("Convênio não encontrado para o grupo de particionamento!");
                return boleto;
            }

            boleto = new Boleto(convenio, valorTotal, pessoa, ESituacaoBoleto.PENDENTE, dataVencimento.Value, !string.IsNullOrWhiteSpace(mensagem) ? "<br>" + mensagem : null, mensagemCriterio + ";", bloqueiaImpressaoManutencao, bloqueiaSegundaViaManutencao);
            boleto.AdicionarGuias(guias, usuarioID);
            GerarNossoNumero(boleto);
            if (!boleto.EhValido) return boleto;

            boleto.ValidarGeracaoBoleto();
            return boleto;
        }
        private DateTime ObtemDataVencimento(DateTime? dataVencimento)
        {
            return ObtemDataVencimento(null, dataVencimento);
        }
        private DateTime ObtemDataVencimento(CriterioCobranca criterioCobranca, DateTime? dataVencimento)
        {
            var data = dataVencimento ?? Today.AddDays(criterioCobranca.QuantidadeDiasAVencer);
            if (!_feriadoRepository.EhDiaUtil(data)) data = _feriadoRepository.ObterDiaUtilMaisProximo(data);

            return data;
        }
    }
}