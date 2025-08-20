namespace Test.Logic.Builders.Financeiro.Anuidade.Empresa
{
    using Boleto;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class AnuidadeEmpresaBuilder
    {
        private int _anuidadeEmpresaID;
        private int _empresaSistemaID;
        private int _ano;
        private DateTime? _dataPagamento;
        private bool _ehParcelamento;
        private int _totalParcelas;
        private int? _totalParcelasPagas;
        private int _tituloID;
        private ETipoAnuidade _tipoAnuidadeValorID;
        private ESituacaoAnuidade _situacaoValorID;
        private int _faixaCriterioCobrancaID;
        private EmpresaSistema _empresaSistema;
        private Titulo _titulo;
        private FaixaCriterioCobranca _faixaCriterioCobranca;
        private readonly List<AnuidadeEmpresaParcela> _parcelas = new List<AnuidadeEmpresaParcela>();
        private readonly List<DividaAtivaAnuidade> _dividasAtiva = new List<DividaAtivaAnuidade>();

        internal static AnuidadeEmpresaBuilder CriarUmaNovaAnuidadeEmpresa()
        {
            return new AnuidadeEmpresaBuilder();
        }

        internal AnuidadeEmpresaBuilder ComAnuidadeEmpresaID(int anuidadeEmpresaID)
        {
            _anuidadeEmpresaID = anuidadeEmpresaID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComEmpresaSistemaID(int empresaSistemaID)
        {
            _empresaSistemaID = empresaSistemaID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComEmpresaSistema(EmpresaSistema empresaSistema)
        {
            _empresaSistema = empresaSistema;
            _empresaSistemaID = empresaSistema.PessoaID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComAno(int ano)
        {
            _ano = ano;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComDataDePagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal AnuidadeEmpresaBuilder SendoDeParcelamento()
        {
            _ehParcelamento = true;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComTotalDeParcelas(int totalParcelas)
        {
            _totalParcelas = totalParcelas;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComTotalDeParcelasPagas(int totalParcelasPagas)
        {
            _totalParcelasPagas = totalParcelasPagas;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComTipoAnuidade(ETipoAnuidade tipoAnuidadeValorID)
        {
            _tipoAnuidadeValorID = tipoAnuidadeValorID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComSituacao(ESituacaoAnuidade situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AnuidadeEmpresaBuilder EmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(new DateTime(exercicioAnuidade, (int)EMes.MARÇO, 1).LastDayOfMonth())
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(valorAnuidade)
                .ComDataVencimento(new DateTime(exercicioAnuidade, (int)EMes.MARÇO, 1).LastDayOfMonth())
                .Criar();
            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeEmpresaBuilder Quite(decimal valorAnuidade)
        {
            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComValorPago(valorAnuidade)
                .ComDataPagamento(Today)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();

            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeEmpresaBuilder QuiteManualmente(decimal valorAnuidade, DateTime dataBaixa)
        {
            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComValorPago(valorAnuidade)
                .ComDataPagamento(Today)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComSituacaoBaixa(ESituacaoBaixaAnuidade.BAIXADO_MANUAL)
                .ComDataPagamentoBaixaManual(dataBaixa)
                .ComDataValidadePagamentoBaixaManual(dataBaixa.AddDays(5))
                .Criar();

            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeEmpresaBuilder ComPagamentoIniciadoEmAberto(DateTime data)
        {
            var guia1 = GuiaBuilder.CriarUmaGuia()
                .ComValor(10)
                .ComGuiaID(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(1)
                .ComPagamento(10)
                .Criar();

            guia1.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .AdicionarGuia(guia1)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();

            var guia2 = GuiaBuilder.CriarUmaGuia()
                .ComValor(10)
                .ComGuiaID(2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComNumeroDeParcela(2)
                .Criar();

            guia2.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .AdicionarGuia(guia1)
                .Criar();

            _parcelas.Add(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(data)
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComDataPagamento(Today)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComValorPago(10)
                .AdicionarGuia(guia1)
                .ComBoleto(guia1.Boleto)
                .Criar());

            _parcelas.Add(AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(data.AddDays(30))
                .ComNumeroParcela(2)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(2)
                .AdicionarGuia(guia2)
                .ComBoleto(guia2.Boleto)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar());

            return this;
        }

        internal AnuidadeEmpresaBuilder DeRenegociacaoComDuasAnuidadesRenegociadas(int exercicioAnuidade, decimal valorAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPessoaID(1)
                .ComTituloID(100)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
                .ComDuasAnuidadesRenegociadasDeEmpresa(exercicioAnuidade, valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComBoletoID(5).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComSituacao(ESituacaoBoleto.PENDENTE).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeEmpresaBuilder DeRenegociacaoCargaInicial(int exercicioAnuidade, decimal valorAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPessoaID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
                .ComDuasAnuidadesRenegociadasDeEmpresaCargaInicial(exercicioAnuidade, valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComSituacao(ESituacaoBoleto.PENDENTE).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeEmpresaBuilder EmAbertoSemBoleto()
        {
            var parcela = AnuidadeEmpresaParcelaBuilder
                .CriarUmaNovaAnuidadeEmpresaParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeEmpresaID(1)
                .ComAnuidadeEmpresaParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeEmpresaBuilder AdicionarDividaAtivaAnuidade(DividaAtivaAnuidade dividaAtivaAnuidade)
        {
            _dividasAtiva.Add(dividaAtivaAnuidade);
            return this;
        }

        internal AnuidadeEmpresaBuilder AdicionarParcela(AnuidadeEmpresaParcela parcela)
        {
            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeEmpresaBuilder ComFaixaCriterioCobrancaID(int faixaCriterioCobrancaID)
        {
            _faixaCriterioCobrancaID = faixaCriterioCobrancaID;
            return this;
        }

        internal AnuidadeEmpresaBuilder ComFaixaCriterioCobranca(FaixaCriterioCobranca faixaCriterioCobranca)
        {
            _faixaCriterioCobranca = faixaCriterioCobranca;
            _faixaCriterioCobrancaID = faixaCriterioCobranca.FaixaCriterioCobrancaID;
            return this;
        }

        internal AnuidadeEmpresa Criar()
        {
            var anuidadeEmpresa = new AnuidadeEmpresa
            {
                AnuidadeEmpresaID = _anuidadeEmpresaID,
                EmpresaSistemaID = _empresaSistemaID,
                EmpresaSistema = _empresaSistema,
                Ano = _ano,
                DataPagamento = _dataPagamento,
                EhParcelamento = _ehParcelamento,
                TotalParcelas = _totalParcelas,
                TotalParcelasPagas = _totalParcelasPagas,
                TituloID = _tituloID,
                TipoAnuidadeValorID = _tipoAnuidadeValorID,
                SituacaoValorID = _situacaoValorID,
                Titulo = _titulo ?? new Titulo
                {
                    DataVencimento = new DateTime(_ano == 0 ? Today.Year : _ano, (int)EMes.MARÇO, 1).LastDayOfMonth(),
                    Pessoa = new Pessoa { PessoaID = 1, Nome = "Teste" },
                    Guias = new List<Guia>
                    {
                        new Guia
                        {
                            CriterioCobranca = CriterioCobrancaBuilder
                                .CriarUmNovoCriterio()
                                .ComAnoReferencia(_ano)
                                .Criar(),
                            Exercicio = _ano,
                            SituacaoValorID = ESituacaoGuia.ATIVO
                        }
                    }
                },
                Parcelas = _parcelas,
                DividasAtiva = _dividasAtiva,
                FaixaCriterioCobrancaID = _faixaCriterioCobrancaID,
                FaixaCriterioCobranca = _faixaCriterioCobranca
            };

            return anuidadeEmpresa;
        }
    }
}