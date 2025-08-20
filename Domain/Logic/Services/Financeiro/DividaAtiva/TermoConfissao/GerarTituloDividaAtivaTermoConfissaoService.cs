namespace Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao
{
    using System.Collections.Generic;
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class GerarTituloDividaAtivaTermoConfissaoService : BaseService<Titulo>, IGerarTituloDividaAtivaTermoConfissaoService
    {
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IFeriadoRepository feriadoRepository;

        public GerarTituloDividaAtivaTermoConfissaoService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IFeriadoRepository feriadoRepository) : base(repository)
        {
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.feriadoRepository = feriadoRepository;
        }

        protected struct Parcela
        {
            public int  Numero { get; set; }
            public DateTime DataVencimento { get; set; }
        }

        protected struct ValorDoParcelamento
        {
            public CriterioCobranca CriterioCobranca { get; set; }
            public AcrescimoDecrescimo AcrescimoMulta { get; set; }
            public AcrescimoDecrescimo AcrescimoJuros { get; set; }
            public decimal ValorTotal { get; set; }
            public decimal ValorMulta { get; set; }
            public decimal ValorPorParcela { get; set; }
            public DateTime DataVencimento { get; set; }
            public List<Parcela> Parcelas { get; set; }
        }

        public Titulo Gerar(decimal valorInicial, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, Pessoa pessoa, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();

            var criterioCobranca = ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(faseValorID, tipoProcessoValorID, pessoa.ObterTipoPessoa(), quantidadeDeParcelas);
            if (!criterioCobranca.EhValido)
            {
                titulo.EhValido = false;
                titulo.AdicionarMensagens(criterioCobranca.ObterMensagens());
                return titulo;
            }

            if (!ValidarQuantidadeMinimaDeParcelas(titulo, quantidadeDeParcelas)) return titulo;

            var paramentros = ConfigurarValoresParaParcelamento(criterioCobranca, valorInicial, quantidadeDeParcelas,dataVencimentoPrimeiraParcela);

            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, pessoa.PessoaID, paramentros.ValorTotal, paramentros.DataVencimento, usuarioLogado.UsuarioID, null, quantidadeDeParcelas);
            ConfigurarGuiasParcelamento(paramentros, titulo, usuarioLogado);

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(paramentros.ValorTotal, paramentros.CriterioCobranca);
            titulo.ConfigurarSaldoEValorDoTitulo();
            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
            titulo.EstadoValido();
            titulo.ValidarParcelamento();

            return titulo;
        }


        private ValorDoParcelamento ConfigurarValoresParaParcelamento(CriterioCobranca criterioCobranca, decimal valorInicial, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela)
        {
            var calculo = new ValorDoParcelamento
            {
                AcrescimoMulta = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa),
                AcrescimoJuros = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros),
                CriterioCobranca = criterioCobranca,
                ValorTotal = valorInicial,
                Parcelas =  new List<Parcela>()
            };
            calculo.DataVencimento = dataVencimentoPrimeiraParcela; //?? feriadoRepository.ObterDiaUtilMaisProximo(Today.AddDays(criterioCobranca.QuantidadeDiasAVencer));
            calculo.ValorPorParcela = decimal.Round(calculo.ValorTotal / quantidadeDeParcelas, 2);

            var diaVencimentoPrimeiraParcela = calculo.DataVencimento.Day;

            for (var i = 1; i <= quantidadeDeParcelas; i++)
            {
                var dataVencimentoGuia = calculo.DataVencimento;

                if (i != 1)
                {
                    var dataVencimentoAnterior = calculo.Parcelas.First(t=>t.Numero == i - 1).DataVencimento;

                    if (diaVencimentoPrimeiraParcela != dataVencimentoAnterior.Day && diaVencimentoPrimeiraParcela <= DaysInMonth(dataVencimentoAnterior.Year, dataVencimentoAnterior.Month))
                        dataVencimentoAnterior = new DateTime(dataVencimentoAnterior.Year, dataVencimentoAnterior.Month, diaVencimentoPrimeiraParcela);

                    dataVencimentoGuia = dataVencimentoAnterior.Day > 24 ? feriadoRepository.ObterDiaUtilAnterior(dataVencimentoAnterior.AddMonths(1)) : feriadoRepository.ObterDiaUtilMaisProximo(dataVencimentoAnterior.AddMonths(1));

                }
                calculo.Parcelas.Add(new Parcela {DataVencimento = dataVencimentoGuia,Numero = i});
            }


            return calculo;
        }
        private void ConfigurarGuiasParcelamento(ValorDoParcelamento valor, Titulo titulo, UsuarioLogado usuarioLogado)
        {

            foreach (var parcela in valor.Parcelas)
            {
                // Guia do critério
                var guiaValorCriterio = new Guia(usuarioLogado.UsuarioID, valor.ValorPorParcela, valor.CriterioCobranca.AnoReferencia, valor.CriterioCobranca, valor.CriterioCobranca.NaturezaFinanceira, parcela.DataVencimento, parcela.Numero, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guiaValorCriterio);
                guiaValorCriterio.Titulo = titulo;
            }
        }

        public CriterioCobranca ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, ETipoPessoa tipoPessoa)
        {
            return ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(faseValorID, tipoProcessoValorID, tipoPessoa, null);
        }

        private CriterioCobranca ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, ETipoPessoa tipoPessoa, int? quantidadeDeParcelas)
        {
            var tipoCriterioCobranca = ObterTipoCriterioCobranca(faseValorID, tipoProcessoValorID, tipoPessoa);
            var criterioDividaAtiva = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioDividaAtiva != null)
            {
                criterioDividaAtiva.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
                criterioDividaAtiva.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros);
                if (quantidadeDeParcelas.HasValue)
                    criterioDividaAtiva.VerificaSePermiteParcelamentoEm(quantidadeDeParcelas.Value);
                return criterioDividaAtiva;
            }

            criterioDividaAtiva = new CriterioCobranca();
            criterioDividaAtiva.AdicionarQuebraDeRegra($"Não foi possível obter o critério de cobrança {tipoCriterioCobranca.Descricao()}!");
            return criterioDividaAtiva;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobranca(EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, ETipoPessoa tipoPessoa)
        {
            ETipoCriterioCobranca tipoCriterioCobranca = 0;

            if (faseValorID == EFaseDividaAtiva.Administrativa)
                return ObterTipoCriterioCobrancaFaseAdministrativa(tipoProcessoValorID, tipoPessoa, tipoCriterioCobranca);

            return ObterTipoCriterioCobrancaFaseExecutiva(tipoProcessoValorID, tipoPessoa, tipoCriterioCobranca);

        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaFaseAdministrativa(ETipoProcessoDividaAtiva tipoProcessoValorID, ETipoPessoa tipoPessoa, ETipoCriterioCobranca tipoCriterioCobranca)
        {
            switch (tipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    tipoCriterioCobranca = tipoPessoa == ETipoPessoa.FÍSICA
                        ? ETipoCriterioCobranca
                            .Termo_de_Confissão_Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________
                        : ETipoCriterioCobranca
                            .Termo_de_Confissão_Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________;
                    break;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    tipoCriterioCobranca = tipoPessoa == ETipoPessoa.FÍSICA
                        ? ETipoCriterioCobranca
                            .Termo_de_Confissão_Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________
                        : ETipoCriterioCobranca
                            .Termo_de_Confissão_Dívida_Ativa_em_Fase_Administrativa_PJ_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;
                    break;
            }

            return tipoCriterioCobranca;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaFaseExecutiva(ETipoProcessoDividaAtiva tipoProcessoValorID, ETipoPessoa tipoPessoa, ETipoCriterioCobranca tipoCriterioCobranca)
        {
            switch (tipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    break;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    tipoCriterioCobranca = tipoPessoa == ETipoPessoa.FÍSICA
                        ? ETipoCriterioCobranca
                            .Termo_de_Confissão_Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________
                        : ETipoCriterioCobranca
                            .Termo_de_Confissão_Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;
                    break;
            }

            return tipoCriterioCobranca;
        }

        private bool ValidarQuantidadeMinimaDeParcelas(Titulo titulo, int quantidadeDeParcelas)
        {
            if (quantidadeDeParcelas < (int)ELimiteParcelaConfissaoDivida.Mínimo)
                titulo.AdicionarQuebraDeRegra($"Não é permitido gerar parcelamento com nº de parcelas inferior a {(int)ELimiteParcelaConfissaoDivida.Mínimo}!");

            return titulo.EhValido;
        }

    }
}