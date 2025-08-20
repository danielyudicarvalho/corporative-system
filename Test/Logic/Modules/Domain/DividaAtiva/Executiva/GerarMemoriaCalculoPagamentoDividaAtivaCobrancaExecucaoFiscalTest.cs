namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.DividaAtiva.Executiva;
    using Builders.DividaAtiva.Executiva.Acompanhamento;
    using Builders.Financeiro;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.Financeiro;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_A_Situação_Da_Execução_Fiscal_Não_Seja_Execução_Fiscal_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            dividaAtivaCobrancaExecucaoFiscal.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;

            dividaAtivaCobrancaExecucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_A_Situação_Do_Processo_Administrativo_Não_Seja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            dividaAtivaCobrancaExecucaoFiscal.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;

            dividaAtivaCobrancaExecucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_A_Execução_Fiscal_Possua_Controle_De_Pagamento_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido = controlePagamento;

            dividaAtivaCobrancaExecucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_A_Execução_Fiscal_Possua_Pagamento_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComUsuarioCadastroID(1)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO)
                .Criar();
            dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido = controlePagamento;

            dividaAtivaCobrancaExecucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_A_Execução_Fiscal_Possua_Controle_De_Pagamento_De_Termo_De_Confissão_Não_Cancelado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(200)
                .ComSaldo(200)
                .ComDataVencimento(Today.AddDays(-10))
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComUsuarioCadastroID(1)
                .ComTitulo(titulo)
                .ComDividaAtivaTermoConfissao(dividaAtivaCartaCobrancaTermoConfissao)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.CANCELADO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO)
                .Criar();
            dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido = controlePagamento;

            dividaAtivaCobrancaExecucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_A_Execução_Fiscal_Possua_Controle_De_Pagamento_Com_Pagamento_Da_Ação_Por_Retorno_Automático_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComValor(100)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(200)
                .ComSaldo(200)
                .ComDataVencimento(Today.AddDays(-10))
                .AdicionarMovimento(movimento)
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComUsuarioCadastroID(1)
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.CANCELADO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO)
                .Criar();
            dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido = controlePagamento;

            dividaAtivaCobrancaExecucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_O_Critério_De_Cobrança_De_Honorário_De_Sucumbência_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(MemoriaCalculoPagamento(), null, _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_O_Critério_De_Cobrança_Não_Seja_De_Honorário_De_Sucumbência_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var criterioCobranca = CriterioCobrancaHonorarioSucumbencia();
            criterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.ART_Cargo_ou_Função;

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(MemoriaCalculoPagamento(), criterioCobranca, _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_O_Percentual_Do_Honorário_De_Sucumbência_Não_Seja_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var criterioCobranca = CriterioCobrancaHonorarioSucumbencia();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            memoriaCalculoPagamento.PercentualHonorarioSucumbencia = (int)(criterioCobranca.Faixas.Last().Fim ?? 0) + 1;

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, criterioCobranca, _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_O_Memória_De_Cálculo_Da_Ação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            memoriaCalculoPagamento.MemoriaCalculoAcao = null;

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_O_Memória_De_Cálculo_Final_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            memoriaCalculoPagamento.MemoriaCalculoFinal = null;

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_O_Percentual_Do_Honorário_De_Sucumbência_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            memoriaCalculoPagamento.PercentualHonorarioSucumbencia = 0;

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_Tenha_Sido_Informado_Desconto_E_O_Valor_De_Desconto_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            var motivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarAcaoDividaAtivaCobrancaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal.Memória_de_cálculo_para_pagamento_gerada)
                .Criar();
            var itemDesconto = DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                .ComJustificativa("Justificativa")
                .ComMotivo(motivo)
                .ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto)
                .Criar();
            memoriaCalculoPagamento.Itens.Add(itemDesconto);

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_Tenha_Sido_Informado_Desconto_E_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            var motivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarAcaoDividaAtivaCobrancaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal.Memória_de_cálculo_para_pagamento_gerada)
                .Criar();
            var itemDesconto = DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                .ComMotivo(motivo)
                .ComValorDesconto(10)
                .ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto)
                .Criar();
            memoriaCalculoPagamento.Itens.Add(itemDesconto);

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Em_Que_Tenha_Sido_Informado_Desconto_E_O_Motivo_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            var itemDesconto = DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                .ComJustificativa("Justificativa")
                .ComValorDesconto(10)
                .ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto)
                .Criar();
            memoriaCalculoPagamento.Itens.Add(itemDesconto);

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.False(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Realizado_A_Execução_Deve_Possuir_Memórias_De_Pagamentos_Geradas()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(MemoriaCalculoPagamento(), CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaCobrancaExecucaoFiscal.MemoriasDeCalculoPagamento.Any());
            Assert.AreEqual(dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento, dividaAtivaCobrancaExecucaoFiscal.MemoriasDeCalculoPagamento.Last());
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Realizado_O_Valor_Atualizado_Sem_Desconto_Deve_Ser_A_Soma_Do_Valor_Atualizado_Da_Acao_Com_O_Valor_Atualizado_Dos_Acompanhamentos()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            var valorAtualizadoSemDesconto = decimal.Round(memoriaCalculoPagamento.MemoriaCalculoAcao.ValorAtualizado + memoriaCalculoPagamento.ItensAcompanhamento.Sum(ia => ia.MemoriaCalculoAcompanhamento.ValorAtualizado), 2);

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento.ValorAtualizadoSemDesconto);
            Assert.AreEqual(valorAtualizadoSemDesconto, dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento.ValorAtualizadoSemDesconto);
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Realizado_Em_Que_Tenha_Sido_Informado_Desconto_O_Valor_De_Desconto_Deve_Ser_A_Soma_Dos_Descontos_Informados()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            var motivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarAcaoDividaAtivaCobrancaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal.Memória_de_cálculo_para_pagamento_gerada)
                .Criar();
            var itemDesconto = DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                .ComJustificativa("Justificativa")
                .ComValorDesconto(10)
                .ComMotivo(motivo)
                .ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto)
                .Criar();
            memoriaCalculoPagamento.Itens.Add(itemDesconto);
            var valorDesconto = memoriaCalculoPagamento.ItensDeDesconto.Sum(id => id.ValorDesconto ?? 0);

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento.ValorDesconto);
            Assert.AreEqual(valorDesconto, dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento.ValorDesconto);
        }

        [Test]
        public void Dado_Gerar_Memória_De_Cálculo_Para_Pagamento_Realizado_O_Valor_Do_Honorário_De_Sucumbência_Deve_Ser_A_Percentual_Informado_Do_Valor_Atualizado_Da_Memória_De_Cálculo_Da_Ação()
        {
            var dividaAtivaCobrancaExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento();
            var memoriaCalculoPagamento = MemoriaCalculoPagamento();
            var valorHonorarioSucumbencia = decimal.Round(memoriaCalculoPagamento.MemoriaCalculoAcao.ValorAtualizado / 100 * memoriaCalculoPagamento.PercentualHonorarioSucumbencia, 2);

            dividaAtivaCobrancaExecucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, CriterioCobrancaHonorarioSucumbencia(), _usuarioLogado.UsuarioID);

            Assert.True(dividaAtivaCobrancaExecucaoFiscal.EhValido, dividaAtivaCobrancaExecucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento.ValorHonorarioSucumbencia);
            Assert.AreEqual(valorHonorarioSucumbencia, dividaAtivaCobrancaExecucaoFiscal.UltimaMemoriaCalculoPagamento.ValorHonorarioSucumbencia);
        }

        private CriterioCobranca CriterioCobrancaHonorarioSucumbencia()
        {
            var faixa = FaixaCriterioCobrancaBuilder
                .CriarUmaNovaFaixaDeCriterio()
                .ComInicio(5)
                .ComFim(20)
                .Criar();
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .AdicionarFaixa(faixa)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Honorários_de_Sucumbência_PF)
                .Criar();
        }
        private DividaAtivaCobrancaExecFiscMemoriaPag MemoriaCalculoPagamento()
        {
            var acrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComAcrescimoDecrescimoID(10)
                .Criar();
            var inpc = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComAcrescimoDecrescimo(acrescimoINPC)
                .ComValor(100)
                .Criar();
            var memoriaCalculoAcao = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .AdicionarAcrescimo(inpc)
                .Criar();
            var memoriaCalculoAcompanhamento = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .AdicionarAcrescimo(inpc)
                .Criar();
            var itemAcompanhamento = DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                .ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Acompanhamento)
                .ComMemoriaCalculoAcompanhamento(memoriaCalculoAcompanhamento)
                .Criar();
            var memoriaCalculoFinal = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(memoriaCalculoAcao.ValorOriginal + memoriaCalculoAcompanhamento.ValorOriginal)
                .ComValorAtualizado(memoriaCalculoAcao.ValorAtualizado + memoriaCalculoAcompanhamento.ValorAtualizado)
                .Criar();
            return DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .ComMemoriaCalculoAcao(memoriaCalculoAcao)
                .ComMemoriaCalculoFinal(memoriaCalculoFinal)
                .ComPercentualHonorarioSucumbencia(5)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .AdicionarItem(itemAcompanhamento)
                .Criar();
        }
        private DividaAtivaCobrancaExecucaoFiscal DividaAtivaCobrancaExecucaoFiscalValidaParaGerarMemoriaCalculoPagamento()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var itemAcompanhamento = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComDividaAtivaExecucaoFiscalAcompanhamentoItemID(20)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComDataCadastro(Now.AddDays(-30))
                .ComValor(100)
                .Criar();
            var acompanhamento = DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComDividaAtivaExecucaoFiscalAcompanhamentoID(10)
                .ComDataCadastro(Now.AddDays(-30))
                .ComJustificativa("Teste")
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .AdicionarItem(itemAcompanhamento)
                .Criar();
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComDividaAtivaMemoriaCalculoID(50)
                .ComValorOriginal(500)
                .ComValorAtualizado(600)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Execução_Fiscal)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComValor(100)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDataDistribuicao(Now.AddDays(-60))
                .ComDividaAtivaMemoriaCalculo(memoriaCalculo)
                .ComDividaAtivaCobranca(cobranca)
                .AdicionarAcompanhamento(acompanhamento)
                .Criar();
            cobranca.ExecucaoFiscal = execucaoFiscal;
            return execucaoFiscal;
        }
    }
}