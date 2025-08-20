namespace Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional
{
    using Boleto;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class AnuidadeProfissionalBuilder
    {
        private int _anuidadeProfissionalID;
        private int _profissionalSistemaID;
        private int _ano;
        private DateTime? _dataPagamento;
        private ETipoCriterioCobrancaAnuidadeProfissional _tipoCriterioCobrancaID;
        private bool _ehParcelamento;
        private int _totalParcelas;
        private int? _totalParcelasPagas;
        private int _tituloID;
        private DateTime? _dataEnvioRecebimento;
        private ESituacaoEnvioRecebimento _situacaoEnvioRecebimentoValorID;
        private ESituacaoPagamento? _situacaoPagamentoValorID;
        private EConselhoRegional? _codigoCreaPagamento;
        private ETipoAnuidade _tipoAnuidadeValorID;
        private ESituacaoAnuidade _situacaoValorID;
        private int? _solicitacaoBaixaAnuidadeID;
        private int? quantidadeDuodecimo;
        private DateTime? dataSolicitacao;


        private ProfissionalSistema _profissionalSistema;
        private Titulo _titulo;
        private readonly List<AnuidadeProfissionalParcela> _parcelas = new List<AnuidadeProfissionalParcela>();
        private readonly List<DividaAtivaAnuidade> _dividasAtiva = new List<DividaAtivaAnuidade>();

        internal static AnuidadeProfissionalBuilder CriarUmaNovaAnuidadeProfissional()
        {
            return new AnuidadeProfissionalBuilder();
        }

        internal AnuidadeProfissionalBuilder ComAnuidadeProfissionalID(int anuidadeProfissionalID)
        {
            _anuidadeProfissionalID = anuidadeProfissionalID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComAno(int ano)
        {
            _ano = ano;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComDataDePagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaID)
        {
            _tipoCriterioCobrancaID = tipoCriterioCobrancaID;
            return this;
        }

        internal AnuidadeProfissionalBuilder SendoDeParcelamento()
        {
            _ehParcelamento = true;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComTotalDeParcelas(int totalParcelas)
        {
            _totalParcelas = totalParcelas;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComTotalDeParcelasPagas(int totalParcelasPagas)
        {
            _totalParcelasPagas = totalParcelasPagas;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComDataEnvioRecebimento(DateTime dataEnvioRecebimento)
        {
            _dataEnvioRecebimento = dataEnvioRecebimento;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento situacaoEnvioRecebimentoValorID)
        {
            _situacaoEnvioRecebimentoValorID = situacaoEnvioRecebimentoValorID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComSituacaoPagamento(ESituacaoPagamento situacaoPagamentoValorID)
        {
            _situacaoPagamentoValorID = situacaoPagamentoValorID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComCodigoCreaPagamento(EConselhoRegional codigoCreaPagamento)
        {
            _codigoCreaPagamento = codigoCreaPagamento;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComTipoAnuidade(ETipoAnuidade tipoAnuidadeValorID)
        {
            _tipoAnuidadeValorID = tipoAnuidadeValorID;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComQuantidadeDuodecimo(int quantidadeDuodecimo)
        {
            this.quantidadeDuodecimo = quantidadeDuodecimo;
            return this;
        }
        internal AnuidadeProfissionalBuilder ComDataSolicitacao(DateTime dataSolicitacao)
        {
            this.dataSolicitacao = dataSolicitacao;
            return this;
        }

        internal AnuidadeProfissionalBuilder ComSituacao(ESituacaoAnuidade situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AnuidadeProfissionalBuilder EmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(new DateTime(exercicioAnuidade, (int)EMes.MARÇO, 1).LastDayOfMonth())
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(valorAnuidade)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder ComPagamentoIniciadoEmAberto(DateTime data)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(data.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComDataPagamento(data)
                .ComValorPago(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();
            _parcelas.Add(parcela);

            parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(data.AddDays(10))
                .ComNumeroParcela(2)
                .ComAnuidadeProfissionalID(2)
                .ComAnuidadeProfissionalParcelaID(2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            parcela.Boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(10)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(int exercicioAnuidade, decimal valorAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(valorAnuidade)
                .ComDataVencimento(Today)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior)
                .ComDuasAnuidadesRenegociadasDeProfissional(exercicioAnuidade, valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComBoletoID(5).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade - 1).Criar()).ComExercicio(exercicioAnuidade - 1).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).ComSituacao(ESituacaoBoleto.PENDENTE).Criar()).Criar())
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComBoletoID(5).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).ComSituacao(ESituacaoBoleto.PENDENTE).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder DeNivelSuperior(decimal valorAnuidade, int exercicioAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today)
                .ComValor(valorAnuidade)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Anuidade_PF________Nível_Superior)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComBoletoID(5).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder DeRenegociacaoNivelTecnicoComDuasAnuidadesRenegociadas(int exercicioAnuidade, decimal valorAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today)
                .ComValor(valorAnuidade)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico)
                .ComDuasAnuidadesRenegociadasDeProfissional(exercicioAnuidade, valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComBoletoID(5).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade - 1).Criar()).ComExercicio(exercicioAnuidade - 1).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).Criar()).Criar())
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComBoletoID(5).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder DeNivelTecnico(decimal valorAnuidade, int exercicioAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today)
                .ComValor(valorAnuidade)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder Quite(decimal valorAnuidade, int exercicioAnuidade)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataPagamento(Today)
                .ComValorPago(valorAnuidade)
                .Criar();
            parcela.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(valorAnuidade)
                .Criar();

            _parcelas.Add(parcela);
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComSituacao(ESituacaoGuia.ATIVO).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).Criar())
                .Criar();
            return this;
        }

        internal AnuidadeProfissionalBuilder QuiteManual(decimal valorAnuidade, DateTime dataBaixa)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComSituacaoBaixa(ESituacaoBaixaAnuidade.BAIXADO_MANUAL)
                .ComDataPagamentoBaixaManual(dataBaixa)
                .ComDataValidadePagamentoBaixaManual(dataBaixa.AddDays(5))
                .ComDataPagamento(Today)
                .ComValorPago(valorAnuidade)
                .Criar();
            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeProfissionalBuilder DeRenegociacaoNivelSuperiorCargaInicial(int exercicioAnuidade, decimal valorAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today)
                .ComValor(valorAnuidade)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior)
                .ComDuasAnuidadesRenegociadasDeProfissionalCargaInicial(exercicioAnuidade, valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade - 1).Criar()).ComExercicio(exercicioAnuidade - 1).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).Criar()).Criar())
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().ComValor(valorAnuidade).Criar()).Criar())
                .Criar();

            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder DeRenegociacaoNivelTecnicoCargaInicial(int exercicioAnuidade, decimal valorAnuidade)
        {
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(Today)
                .ComValor(valorAnuidade)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico)
                .ComDuasAnuidadesRenegociadasDeProfissionalCargaInicial(exercicioAnuidade, valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade - 1).Criar()).ComExercicio(exercicioAnuidade - 1).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().Criar()).Criar())
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).ComBoleto(BoletoBuilder.CriarUmNovoBoleto().Criar()).Criar())
                .Criar();

            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder QuiteConfea(decimal valorAnuidade)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComDataPagamento(Today)
                .ComValorPago(valorAnuidade)
                .ComSituacaoEnvioRecebimento(ESituacaoEnvioRecebimento.Recebida)
                .Criar();
            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeProfissionalBuilder EmAbertoSemBoleto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today)
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder EmAbertoComNossoNumero(decimal valorAnuidade, int exercicioAnuidade)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today.AddDays(-5))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComNossoNumero("000000000000000000")
                .Criar();
            _parcelas.Add(parcela);

            return this;
        }

        internal AnuidadeProfissionalBuilder ComSolicitacaoBaixaAnuidadeID(int solicitacaoBaixaAnuidadeID)
        {
            _solicitacaoBaixaAnuidadeID = solicitacaoBaixaAnuidadeID;
            return this;
        }

        internal AnuidadeProfissionalBuilder QuiteAutomatico(decimal valorAnuidade, int exercicioAnuidade)
        {
            var parcela = AnuidadeProfissionalParcelaBuilder
                .CriarUmaNovaAnuidadeProfissionalParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComAnuidadeProfissionalID(1)
                .ComAnuidadeProfissionalParcelaID(1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComSituacaoBaixa(ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)
                .ComDataPagamento(Today)
                .ComValorPago(valorAnuidade)
                .Criar();
            parcela.Boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComValor(valorAnuidade)
                .Criar();
            _parcelas.Add(parcela);
            _titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(valorAnuidade)
                .AdicionarGuia(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComValor(valorAnuidade).ComCriterioCobranca(CriterioCobrancaBuilder.CriarUmNovoCriterio().ComAnoReferencia(exercicioAnuidade).Criar()).ComExercicio(exercicioAnuidade).Criar())
                .Criar();
            return this;
        }

        internal AnuidadeProfissionalBuilder AdicionarDividaAtivaAnuidade(DividaAtivaAnuidade dividaAtivaAnuidade)
        {
            _dividasAtiva.Add(dividaAtivaAnuidade);
            return this;
        }

        internal AnuidadeProfissionalBuilder AdicionarParcela(AnuidadeProfissionalParcela parcela)
        {
            _parcelas.Add(parcela);
            return this;
        }

        internal AnuidadeProfissional Criar()
        {
            var anuidadeProfissional = new AnuidadeProfissional
            {
                AnuidadeProfissionalID = _anuidadeProfissionalID,
                ProfissionalSistemaID = _profissionalSistemaID,
                ProfissionalSistema = _profissionalSistema,
                Ano = _ano,
                DataPagamento = _dataPagamento,
                TipoCriterioCobrancaID = _tipoCriterioCobrancaID,
                EhParcelamento = _ehParcelamento,
                TotalParcelas = _totalParcelas,
                TotalParcelasPagas = _totalParcelasPagas,
                TituloID = _tituloID,
                DataEnvioRecebimento = _dataEnvioRecebimento,
                SituacaoEnvioRecebimentoValorID = _situacaoEnvioRecebimentoValorID,
                SituacaoPagamentoValorID = _situacaoPagamentoValorID,
                CodigoCreaPagamento = _codigoCreaPagamento,
                TipoAnuidadeValorID = _tipoAnuidadeValorID,
                SituacaoValorID = _situacaoValorID,
                SolicitacaoBaixaAnuidadeID = _solicitacaoBaixaAnuidadeID,
                DataSolicitacao = dataSolicitacao,
                QuantidadeDuodecimo = quantidadeDuodecimo,
                Titulo = _titulo ?? new Titulo
                {
                    DataVencimento = new DateTime(_ano == 0 ? Today.Year : _ano, (int)EMes.MARÇO, 1).LastDayOfMonth(),
                    Guias = new List<Guia>
                    {
                        new Guia
                        {
                            CriterioCobranca = CriterioCobrancaBuilder
                            .CriarUmNovoCriterio()
                            .ComAnoReferencia(_ano)
                            .Criar(),
                            SituacaoValorID = ESituacaoGuia.ATIVO,
                            Exercicio = _ano
                        }
                    }
                },
                Parcelas = _parcelas,
                DividasAtiva = _dividasAtiva
            };

            return anuidadeProfissional;
        }
    }
}