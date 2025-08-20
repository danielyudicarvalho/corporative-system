namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using System;
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.DividaAtiva.Executiva;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Calendario;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaTermoConfissaoNovoServiceTest : BaseDividaAtivaTermoConfissaoServiceTest
    {
        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Nenhuma_Dívida_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.IdsProcessos.Clear();

            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Nao_Exista_Calendario_Para_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { DividaTermoRecuperacao() }.AsQueryable());
            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>()));
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_O_Calendario_Nao_Esteja_Ativo_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { DividaTermoRecuperacao() }.AsQueryable());

            var calendarioBD = CalendarioValido();
            calendarioBD.SituacaoValorID = ESituacaoCalendario.PENDENTE;

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(calendarioBD);
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_O_Calendario_Nao_Esteja_Valido_Para_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { DividaTermoRecuperacao() }.AsQueryable());

            var calendarioBD = CalendarioValido();
            calendarioBD.DataInicio = Today.AddDays(1);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(calendarioBD);
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Seja_Informado_Processos_Em_Fases_Diferentes_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(591)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            var dividaAtivaCartaCobranca = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(dividaAtivaCobrancaCarta)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(10)
                .AdicionarCertidao(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaExecucao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(591)
                .ComFase(EFaseDividaAtiva.Executiva)
                .ComExecucaoFiscal(execucaoFiscal)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            certidaoDividaAtiva.Cobrancas.Add(dividaAtivaCobrancaExecucao);
            execucaoFiscal.DividaAtivaCobranca = dividaAtivaCobrancaExecucao;
            var dividaAtivaExecucaoFiscal = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(20)
                .ComFase(EFaseDividaAtiva.Executiva)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                .ComDividaAtivaCobrancaValida(dividaAtivaCobrancaExecucao)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            dividaAtivaCobrancaExecucao.Dividas.Add(dividaAtivaExecucaoFiscal);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca, dividaAtivaExecucaoFiscal }.AsQueryable());
            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Seja_Informado_Mais_De_Um_Processo_Em_Fase_Executiva_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(10)
                .Criar();
            var dividaAtivaCobrancaExecucao = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(591)
                .ComFase(EFaseDividaAtiva.Executiva)
                .ComExecucaoFiscal(execucaoFiscal)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            var dividaAtivaExecucaoFiscal = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(20)
                .ComFase(EFaseDividaAtiva.Executiva)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                .ComDividaAtivaCobrancaValida(dividaAtivaCobrancaExecucao)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            var execucaoFiscal2 = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobrancaExecucaoFiscalID(102)
                .Criar();
            var dividaAtivaCobrancaExecucao2 = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(5912)
                .ComFase(EFaseDividaAtiva.Executiva)
                .ComExecucaoFiscal(execucaoFiscal2)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            var dividaAtivaExecucaoFiscal2 = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(200)
                .ComFase(EFaseDividaAtiva.Executiva)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)
                .ComDividaAtivaCobrancaValida(dividaAtivaCobrancaExecucao2)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal, dividaAtivaExecucaoFiscal2 }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Tenha_Informado_Mais_De_Uma_Dívida_E_Os_Interessados_Sejam_Diferentes_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            var processoAdministrativo = ProcessoAdministrativo();
            processoAdministrativo.Interessados.ToList().ForEach(i => i.CpfCnpj = "99999999999");
            var dividaAtivaCartaCobranca2 = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(20)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca, dividaAtivaCartaCobranca2 }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Tenha_Informado_Mais_De_Uma_Dívida_E_Os_Tipos_Sejam_Diferentes_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            var dividaAtivaCartaCobranca2 = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(20)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca, dividaAtivaCartaCobranca2 }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Fase_Administratifa_E_A_Data_Do_Termo_Inicial_For_Menor_Que_Dois_Anos_Da_Data_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                    .ComDataTermoInicial(Today.AddMonths(-23))
                    .Criar())
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            var dividaAtivaCADIN = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(20)
                .ComSituacao(ESituacaoDividaAtiva.CADIN)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaAI(DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                    .ComDataTermoInicial(Today.AddMonths(-22))
                    .Criar())
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca, dividaAtivaCADIN }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Tenha_Informado_Uma_Dívida_Com_A_Situação_Diferente_Das_Permitidas_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Tenha_Informado_Uma_Dívida_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
            dividaAtivaCartaCobranca.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Tenha_Informado_Uma_Dívida_Que_Possua_Termo_De_Confissão_Com_A_Situação_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobrancaTermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(10)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaTermoConfissao(dividaAtivaCartaCobrancaTermoConfissao)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComControlePagamento(controlePagamento)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            var dividaAtivaCartaCobranca = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .ComDividaAtivaCobrancaValida(dividaAtivaCobranca)
                .AdicionarCobranca(dividaAtivaCobranca)
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_E_Não_For_Possível_Gerar_Memoria_De_Calculo_Para_Cobranca_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(new DividaAtivaMemoriaCalculo { EhValido = false });
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_E_Não_For_Possível_Gerar_Titulo_Financeiro_Do_Termo_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo { EhValido = false });
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Na_Fase_Executiva_Que_Não_Possua_Memoria_Para_Pagamento_Para_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .AdicionarCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .AdicionarCertidao(certidaoDividaAtiva)
                .Criar();

            dividaAtivaExecucaoFiscal.DividaAtivaAI = DividaAtivaAIBuilder.CriarUmaNovaDividaAtivaAI()
                .ComDataTermoInicial(Today.AddMonths(-24))
                .Criar();

            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ExecucaoFiscal = execucaoFiscal;
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(),It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_A_Divida_Nao_Possua_CDA_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaCartaCobranca.Cobrancas.Clear();
            dividaAtivaCartaCobranca.Cobrancas.Add(dividaAtivaCartaCobranca.DividaAtivaCobrancaValida);


            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Possuir_Processo_Administrativo_Gerado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.ProcessoAdministrativo);
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Possuir_Um_Vinculo_Com_Calendario()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.CalendarioID);
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.CalendarioRecuperacaoCredito);
        }


        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Possuir_Valor_Percentual_Da_Multa_Por_Descumprimento()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.CalendarioID);
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.PercentualMultaDescumprimento);
        }


        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Possuir_Valor_Percentual_De_Desconto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.ObterPorcentagemDescontoPorParcela(It.IsAny<int>())).Returns(10);

            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.CalendarioID);
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.PercentualDesconto);
        }


        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Número_Do_Termo_Deve_Estar_PReenchido_E_Deve_Corresponder_Ao_Protocolo_Do_Processo_Adiministrativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissao.ProcessoAdministrativo.NumeroProtocoloFormatado, dividaAtivaTermoConfissao.Numero);
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_A_Situação_Do_Mesmo_Deve_Ser_AGUARDANDO_ASSINATURA()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA, dividaAtivaTermoConfissao.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_A_Quantidade_De_Parcelas_Ativas_Deve_Ser_A_Mesma_Da_Solicitada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.QuantidadeParcelas, dividaAtivaTermoConfissao.ParcelasAtivas.Count());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_As_Parcelas_Ativas_Devem_Possuir_Guias()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();


            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());


            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.Any()));
        }


        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Valor_Do_Desconto_Da_Parcela_Deve_Ser_Igual_A_Somatoria_Dos_Descontos_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();


            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            var tituloGerado = TituloParcelamentoTeste();
            tituloGerado.GuiasAtivas.ToList().ForEach(g => g.ValorDesconto = 10);


            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(tituloGerado);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.Any()));
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(p=>p.ValorDesconto == p.Guias.Sum(x=>x.ValorDesconto ?? 0)));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Valor_Da_Parcela_Deve_Ser_Igual_A_Somatoria_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();


            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Valor == x.Guias.Sum(g => g.Valor)));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_A_Data_De_Vencimento_Da_Parcela_Deve_Ser_Igual_A_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.All(g => g.DataVencimento == x.DataVencimento)));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Numero_Da_Parcela_Deve_Ser_Igual_A_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.All(g => g.NumeroParcela == x.Numero)));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Possuir_Um_Histórico_Com_A_Acao_Novo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.All(x => x.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Novo));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Estar_Relacionado_Com_A_Cobranca_Da_Divida_E_Sua_Respectiva_Memoria_De_Calculo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Pagamentos.All(x => x.ControlesDePagamentos.All(c => c.MemoriaCalculo != null && c.Cobranca != null)));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_As_Dívidas_Devem_Possuir_O_Último_Histórico_A_Acao_Termo_de_Confissão_de_Dívida_Gerado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado, dividaAtivaCartaCobranca.Historicos.Last().AcaoValorID);
        }
        
        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_O_Mesmo_Deve_Possuir_Memória_De_Cálculo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();

            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.MemoriaCalculo);
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            var tituloPagamento = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(300)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(tituloPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.ControlesDePagamentos.Add(controlePagamento);
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_De_Processo_Executivo_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .AdicionarCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .Criar();

            dividaAtivaExecucaoFiscal.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            var memoriaCalculoAcao = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .ComCalculo("Cálculo")
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(usuarioLogado.UsuarioID)
                .Criar();
            var ultimaMemoriaPagamento = DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .ComDividaAtivaCobrancaExecFiscMemoriaPagID(10)
                .ComMemoriaCalculoAcao(memoriaCalculoAcao)
                .ComMemoriaCalculoFinal(memoriaCalculoAcao)
                .ComDataCadastro(Now)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .AdicionarCertidao(certidaoDividaAtiva)
                .AdicionarMemoriaCalculoPagamento(ultimaMemoriaPagamento)
                .ComUltimaMemoriaCalculoPagamento(ultimaMemoriaPagamento)
                .Criar();
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ExecucaoFiscal = execucaoFiscal;
            var tituloPagamento = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(300)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(tituloPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ControlesDePagamentos.Add(controlePagamento);
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaRecuperacaoDeCredito(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Ao_Gerar_Um_Termo_De_Recuperacao_De_Credito_De_Processo_Executivo_O_TermoID_Deve_Ser_Vinculado_Na_Cobranca_Executiva()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .AdicionarCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .Criar();

            dividaAtivaExecucaoFiscal.Anuidades.Add(DividaAtivaAnuidadeBuilder.CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComExercicio(Today.AddYears(-3).Year)
                .Criar());

            var memoriaCalculoAcao = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .ComCalculo("Cálculo")
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(usuarioLogado.UsuarioID)
                .Criar();
            var ultimaMemoriaPagamento = DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .ComDividaAtivaCobrancaExecFiscMemoriaPagID(10)
                .ComMemoriaCalculoAcao(memoriaCalculoAcao)
                .ComMemoriaCalculoFinal(memoriaCalculoAcao)
                .ComDataCadastro(Now)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .AdicionarCertidao(certidaoDividaAtiva)
                .AdicionarMemoriaCalculoPagamento(ultimaMemoriaPagamento)
                .ComUltimaMemoriaCalculoPagamento(ultimaMemoriaPagamento)
                .Criar();
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ExecucaoFiscal = execucaoFiscal;
            var tituloPagamento = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(300)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(tituloPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ControlesDePagamentos.Add(controlePagamento);
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            //dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.GerarRecuperacaoCredito(It.IsAny<List<DividaAtivaMemoriaCalculo>>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            calendarioRepository.Setup(x => x.ObterValidoPorTipo(It.IsAny<ETipoCalendario>())).Returns(CalendarioValido());
            var dividaAtivaTermoConfissao = service.GerarRecuperacaoCredito(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaExecucaoFiscal.Cobrancas.First(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal).ExecucaoFiscal.UltimoDividaAtivaTermoConfissaoID.HasValue);
            Assert.True(dividaAtivaExecucaoFiscal.Cobrancas.First(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal).ExecucaoFiscal.UltimaMemoriaCalculoPagamento.DividaAtivaTermoConfissaoID.HasValue);
        }

        Calendario CalendarioValido()
        {
            return CalendarioBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioID(10)
                .ComSituacaoValorID(ESituacaoCalendario.ATIVO)
                .ComDataInicio(Today.AddDays(-1))
                .ComDataFim(Today.AddMonths(1))
                .ComTipoCalendarioValorID(ETipoCalendario.Recuperação_de_Crédito)
                .Criar();
        }

        DividaAtiva DividaTermoRecuperacao()
        {
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();
        }
    }
}