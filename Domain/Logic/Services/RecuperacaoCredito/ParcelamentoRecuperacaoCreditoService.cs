namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.RecuperacaoCredito;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.RecuperacaoCredito;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class ParcelamentoRecuperacaoCreditoService : BaseRecuperacaoCreditoService, IParcelamentoRecuperacaoCreditoService
    {
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IBoletoService _boletoService;

        public ParcelamentoRecuperacaoCreditoService(IRecuperacaoCreditoRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IFeriadoRepository feriadoRepository,
            IBoletoService boletoService) : base(repository)
        {
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _feriadoRepository = feriadoRepository;
            _boletoService = boletoService;
        }

        public RecuperacaoCredito ObterParaInformarDadosParcelamento(int recuperacaoCreditoID)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento);
            return recuperacaoCredito;
        }

        public RecuperacaoCredito CarregarParcelamento(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoTela.RecuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.TotalParcelas = recuperacaoCreditoTela.TotalParcelas;
            recuperacaoCredito.DataVencimentoPrimeiraParcela = recuperacaoCreditoTela.DataVencimentoPrimeiraParcela;

            var titulo = CriarTituloRecuperacaoCredito(recuperacaoCredito, usuarioLogado.UsuarioID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.Titulo = titulo;
            return recuperacaoCredito;
        }

        public RecuperacaoCredito SalvarDadosPasso3(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoTela.RecuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.TotalParcelas = recuperacaoCreditoTela.TotalParcelas;
            recuperacaoCredito.DataVencimentoPrimeiraParcela = recuperacaoCreditoTela.DataVencimentoPrimeiraParcela;

            var titulo = CriarTituloRecuperacaoCredito(recuperacaoCredito, usuarioLogado.UsuarioID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.SalvarDadosPasso3(titulo, usuarioLogado.UsuarioID);
            return !recuperacaoCredito.EhValido ? recuperacaoCredito : AtualizarRecuperacaoCreditoPasso3(recuperacaoCredito);
        }

        public RecuperacaoCredito GerarBoletoPorParcela(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            using (var transacao = new TransactionScope())
            {
                var boleto = _boletoService.ObterOuGerarBoletoParaImpressaoBloqueandoImpressaoManutencao(recuperacaoCredito.TituloID ?? 0, numeroParcela, usuarioLogado);
                if (!boleto.EhValido)
                {
                    recuperacaoCredito.EhValido = false;
                    recuperacaoCredito.AdicionarMensagens(boleto.ObterMensagens());
                    return recuperacaoCredito;
                }

                recuperacaoCredito.AtribuirBoletoBoletoPorParcela(numeroParcela, boleto, usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);

                if (recuperacaoCredito.EhValido) transacao.Complete();
            }

            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? $"O boleto da parcela {numeroParcela} foi gerado com sucesso!" : $"Não foi possívle gerar o boleto da parcela {numeroParcela}!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }

        private RecuperacaoCredito AtualizarRecuperacaoCreditoPasso3(RecuperacaoCredito recuperacaoCredito)
        {
            recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? $"{EPassoRecuperacaoCredito.Passo_3________Parcelamento.Descricao()} salvo com sucesso!" : $"Não foi possível salvar o {EPassoRecuperacaoCredito.Passo_3________Parcelamento.Descricao()}!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }
        private Titulo CriarTituloRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito, int usuarioID)
        {
            var criterioCobranca = ObterCriterioCobrancaParaGerarTituloFinanceiro(recuperacaoCredito);
            if (!recuperacaoCredito.EhValido) return null;

            recuperacaoCredito.EstadoValidoGerarTituloFinanceiro();
            if (!recuperacaoCredito.EhValido) return null;

            var valorTitulo = recuperacaoCredito.ObterValorParaGeracaoDeTituloFinanceiro();
            var totalParcelas = recuperacaoCredito.TotalParcelas ?? 0;
            var dataVencimentoPrimeiraParcela = recuperacaoCredito.DataVencimentoPrimeiraParcela ?? MinValue;
            var dataVencimento = totalParcelas == 1 ? dataVencimentoPrimeiraParcela : _feriadoRepository.ObterDiaUtilMaisProximo(dataVencimentoPrimeiraParcela.AddMonths(totalParcelas - 1));
            var titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, recuperacaoCredito.PessoaID, valorTitulo, dataVencimento, usuarioID, null, totalParcelas)
            {
                MensagemBoleto = new Boleto().ObterMensagemBoletoParaGerarTituloFinanceiroRecuperacaoCredito(recuperacaoCredito)
            };

            switch (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    titulo = GerarGuiasAnuidadeTituloRecuperacaoCredito(recuperacaoCredito, criterioCobranca, titulo, usuarioID);
                    break;
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    titulo = GerarGuiasDividaAtivaTituloRecuperacaoCredito(recuperacaoCredito, criterioCobranca, titulo, usuarioID);
                    break;
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    titulo = GerarGuiasTituloRecuperacaoCredito(recuperacaoCredito, criterioCobranca, titulo, recuperacaoCredito.ProcessoAIAno ?? 0, usuarioID);
                    break;
            }

            if (titulo.EhValido)
            {
                titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
                if (titulo.EhValido)
                {
                    recuperacaoCredito.VerificaSeValorDasParcelasDoTituloEstaoValidas(titulo);
                    return !recuperacaoCredito.EhValido ? null : titulo;
                }
            }

            recuperacaoCredito.EhValido = false;
            recuperacaoCredito.AdicionarMensagens(titulo.ObterMensagens());
            return null;
        }
        private CriterioCobranca ObterCriterioCobrancaParaGerarTituloFinanceiro(RecuperacaoCredito recuperacaoCredito)
        {
            var tipoCriterioCobranca = new TipoCriterioCobranca().ObterTipoCriterioCobrancaParaGerarTituloFinanceiro(recuperacaoCredito);
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioCobranca != null)
            {
                var acrescimoDecrescimo = recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade ? EAcrescimoDecrescimo.Multa : EAcrescimoDecrescimo.Juros;
                criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(acrescimoDecrescimo);
                if (criterioCobranca.EhValido) return criterioCobranca;

                recuperacaoCredito.EhValido = false;
                recuperacaoCredito.AdicionarMensagens(criterioCobranca.ObterMensagens());
                return null;
            }

            recuperacaoCredito.AdicionarQuebraDeRegra($"Não foi localizado o critério de cobrança {tipoCriterioCobranca.Descricao()} para o exercício {Today.Year}!");
            return null;
        }
        private Titulo GerarGuiasAnuidadeTituloRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito, CriterioCobranca criterioCobranca, Titulo titulo, int usuarioID)
        {
            foreach (var anuidade in recuperacaoCredito.AnuidadesAtivas)
            {
                var valorMulta = anuidade.ValorMulta ?? 0;
                var valorDevido = decimal.Round((anuidade.ValorTotalDevido ?? 0) - valorMulta, 2);
                var valorDevidoParcela = decimal.Round(valorDevido / titulo.TotalParcelas, 2);
                var valorMultaParcela = decimal.Round(valorMulta / titulo.TotalParcelas, 2);
                var naturezaFinanceira = anuidade.AnuidadeProfissionalID.HasValue ? criterioCobranca.NaturezaFinanceira : criterioCobranca.ObterFaixaPeloIntervalo(anuidade.AnuidadeEmpresa.EmpresaSistema.CapitalSocialAnuidade).NaturezaFinanceira;

                titulo = ParcelarTituloRecuperacaoCredito(titulo, recuperacaoCredito.DataVencimentoPrimeiraParcela ?? MinValue, criterioCobranca, naturezaFinanceira, anuidade.ObterAno(), valorDevidoParcela, valorMultaParcela, 0, EAcrescimoDecrescimo.Multa, usuarioID);
                if (!titulo.EhValido) return titulo;
            }

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(decimal.Round(recuperacaoCredito.AnuidadesAtivas.Sum(a => (a.ValorTotalDevido ?? 0) - (a.ValorMulta ?? 0)), 2), criterioCobranca);
            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(decimal.Round(recuperacaoCredito.AnuidadesAtivas.Sum(a => a.ValorMulta ?? 0), 2), criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa).Criterio);
            return titulo;
        }
        private Titulo GerarGuiasDividaAtivaTituloRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito, CriterioCobranca criterioCobranca, Titulo titulo, int usuarioID)
        {
            if (!recuperacaoCredito.ValorTermoCelebrado.HasValue)
            {
                foreach (var dividaAtiva in recuperacaoCredito.DividasAtivasValidas.GroupBy(d => d.Ano))
                {
                    var valorJurosMora = dividaAtiva.Sum(d => d.ValorJurosMora);
                    var valorDevido = dividaAtiva.Sum(d => d.ValorAtualizado);
                    var valorDevidoParcela = decimal.Round(valorDevido / titulo.TotalParcelas, 2);
                    var valorDescontoJurosMora = decimal.Round(valorJurosMora / 100 * new RecuperacaoCredito().ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(titulo.TotalParcelas), 2);
                    var valorJurosMoraParcela = decimal.Round(valorJurosMora / titulo.TotalParcelas, 2);
                    var valorDescontoJurosMoraParcela = decimal.Round(valorDescontoJurosMora / titulo.TotalParcelas, 2);

                    titulo = ParcelarTituloRecuperacaoCredito(titulo, recuperacaoCredito.DataVencimentoPrimeiraParcela ?? MinValue, criterioCobranca, criterioCobranca.NaturezaFinanceira, dividaAtiva.First().Ano, valorDevidoParcela, valorJurosMoraParcela, valorDescontoJurosMoraParcela, EAcrescimoDecrescimo.Juros, usuarioID);
                    if (!titulo.EhValido) return titulo;
                }

                titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(decimal.Round(recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorAtualizado), 2), criterioCobranca);
                titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(decimal.Round(recuperacaoCredito.DividasAtivasValidas.Sum(d => d.ValorJurosMora), 2), criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros).Criterio);
            }
            else
            {
                var exercicio = recuperacaoCredito.DividasAtivasValidas.All(d => d.Ano == recuperacaoCredito.DividasAtivasValidas.First().Ano) ? recuperacaoCredito.DividasAtivasValidas.First().Ano : criterioCobranca.AnoReferencia;
                titulo = GerarGuiasTituloRecuperacaoCredito(recuperacaoCredito, criterioCobranca, titulo, exercicio, usuarioID);
            }

            return titulo;
        }
        private Titulo GerarGuiasTituloRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito, CriterioCobranca criterioCobranca, Titulo titulo, int exercicio, int usuarioID)
        {
            var valorJurosMora = recuperacaoCredito.ValorTotalJuros ?? 0;
            var valorDevido = recuperacaoCredito.ValorDevido ?? 0;
            var valorDevidoParcela = decimal.Round(valorDevido / titulo.TotalParcelas, 2);
            var valorDescontoJurosMora = decimal.Round(valorJurosMora / 100 * new RecuperacaoCredito().ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(titulo.TotalParcelas), 2);
            var valorJurosMoraParcela = decimal.Round(valorJurosMora / titulo.TotalParcelas, 2);
            var valorDescontoJurosMoraParcela = decimal.Round(valorDescontoJurosMora / titulo.TotalParcelas, 2);

            titulo = ParcelarTituloRecuperacaoCredito(titulo, recuperacaoCredito.DataVencimentoPrimeiraParcela ?? MinValue, criterioCobranca, criterioCobranca.NaturezaFinanceira, exercicio, valorDevidoParcela, valorJurosMoraParcela, valorDescontoJurosMoraParcela, EAcrescimoDecrescimo.Juros, usuarioID);
            if (!titulo.EhValido) return titulo;

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(valorDevido, criterioCobranca);
            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(valorJurosMora, criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros).Criterio);
            return titulo;
        }
        private Titulo ParcelarTituloRecuperacaoCredito(Titulo titulo, DateTime dataVencimentoPrimeiraParcela, CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, int exercicio, decimal valorDevidoParcela, decimal valorJurosMoraOuMultaParcela, decimal valorDescontoJurosMoraParcela, EAcrescimoDecrescimo acrescimoDecrescimo, int usuarioID)
        {
            for (var numeroParcela = 1; numeroParcela <= titulo.TotalParcelas; numeroParcela++)
            {
                var dataVencimentoParcela = numeroParcela == 1 ? dataVencimentoPrimeiraParcela : _feriadoRepository.ObterDiaUtilMaisProximo(dataVencimentoPrimeiraParcela.AddMonths(numeroParcela - 1));
                var guia = new Guia(usuarioID, valorDevidoParcela, exercicio, criterioCobranca, naturezaFinanceira, dataVencimentoParcela, numeroParcela, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guia);
                if (!titulo.EhValido) return titulo;

                if (valorJurosMoraOuMultaParcela <= 0) continue;

                var acresimoJurosMoraOuMulta = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(acrescimoDecrescimo);
                var guiaJurosMora = valorDescontoJurosMoraParcela > 0 ?
                    new Guia(usuarioID, valorJurosMoraOuMultaParcela, valorDescontoJurosMoraParcela, exercicio, acresimoJurosMoraOuMulta.Criterio, acresimoJurosMoraOuMulta.NaturezaFinanceira, acresimoJurosMoraOuMulta, dataVencimentoParcela, numeroParcela, EFormaPagamento.Boleto_Bancário) :
                    new Guia(usuarioID, valorJurosMoraOuMultaParcela, exercicio, acresimoJurosMoraOuMulta.Criterio, acresimoJurosMoraOuMulta.NaturezaFinanceira, acresimoJurosMoraOuMulta, dataVencimentoParcela, numeroParcela, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guiaJurosMora);
                if (!titulo.EhValido) return titulo;
            }

            return titulo;
        }
    }
}