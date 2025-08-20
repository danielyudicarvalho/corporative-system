namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using System;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.DividaAtiva;
    using Builders.DividaAtiva.Executiva;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Poco.DividaAtiva;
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
        public void Dada_Uma_Geração_De_Termo_Em_Que_Nenhuma_Dívida_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.IdsProcessos.Clear();

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_O_Nosso_Número_E_A_Quantidade_De_Parcelas_Sejam_Ambos_Vazios_Ou_Nulos_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.NossoNumero = null;
            dividaAtivaTermoConfissaoTela.QuantidadeParcelas = null;

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_As_Dívidas_Informadas_Não_Existam_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva>().AsQueryable());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Seja_Informado_Processos_Em_Fases_Diferentes_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Seja_Informado_Mais_De_Um_Processo_Em_Fase_Executiva_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Mais_De_Uma_Dívida_E_Os_Interessados_Sejam_Diferentes_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Mais_De_Uma_Dívida_E_Os_Tipos_Sejam_Diferentes_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Mais_De_Uma_Dívida_E_As_Situações_Sejam_Diferentes_Deve_Retornar_Quebra_De_Regra()
        //{
        //    var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
        //    var dividaAtivaCartaCobranca = DividaAtivaBuilder
        //        .CriarUmaNovaDividaAtiva()
        //        .ComDividaAtivaID(10)
        //        .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
        //        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
        //        .ComFase(EFaseDividaAtiva.Administrativa)
        //        .ComProcessoAdministrativo(ProcessoAdministrativo())
        //        .Criar();
        //    var dividaAtivaCADIN = DividaAtivaBuilder
        //        .CriarUmaNovaDividaAtiva()
        //        .ComDividaAtivaID(20)
        //        .ComSituacao(ESituacaoDividaAtiva.CADIN)
        //        .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
        //        .ComFase(EFaseDividaAtiva.Administrativa)
        //        .ComProcessoAdministrativo(ProcessoAdministrativo())
        //        .Criar();
        //    dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca, dividaAtivaCADIN }.AsQueryable());

        //    var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

        //    Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Uma_Dívida_Com_A_Situação_Diferente_Das_Permitidas_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Uma_Dívida_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Uma_Dívida_Que_Possua_Termo_De_Confissão_Com_A_Situação_Ativo_Deve_Retornar_Quebra_De_Regra()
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

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_E_Não_For_Possível_Gerar_Memoria_De_Calculo_Para_Cobranca_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(new DividaAtivaMemoriaCalculo { EhValido = false });
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido);
        }

        [Test]
        public void Ao_Gerar_Um_Termo_E_Não_For_Possível_Gerar_Titulo_Financeiro_Do_Termo_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo { EhValido = false });
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Termo_Na_Fase_Executiva_Que_Não_Possua_Memoria_Para_Pagamento_Para_Data_Atual_Retornar_Quebra_De_Regra()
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
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ExecucaoFiscal = execucaoFiscal;
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(),It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Em_Que_Tenha_Informado_Mais_De_Uma_Dívida_E_As_Situações_Sejam_Diferentes_O_Mesmo_Deve_Ser_Gerado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCDA   = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var dividaAtivaCADIN = DividaAtivaValida(ESituacaoDividaAtiva.CADIN, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCDA.ObterInteressado().PessoaID ?? 0, dividaAtivaCDA.ObterInteressado().Nome, dividaAtivaCDA.ObterInteressado().CpfCnpj, dividaAtivaCDA.FaseValorID, dividaAtivaCDA.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCDA, dividaAtivaCADIN }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Gerar_Um_Termo_Fisico_Em_Que_A_Dívida_Nao_Possua_CDA_Retornar_Sucesso()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();


            var dividaAtivaCDA = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var dividaAtivaNotificacao = DividaAtivaValida(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Notificação_de_Inscrição);

            dividaAtivaNotificacao.Cobrancas.Clear();
            dividaAtivaNotificacao.Cobrancas.Add(dividaAtivaNotificacao.DividaAtivaCobrancaValida);

            var titulo = TituloDeParcelamentoValido(dividaAtivaCDA.ObterInteressado().PessoaID ?? 0, dividaAtivaCDA.ObterInteressado().Nome, dividaAtivaCDA.ObterInteressado().CpfCnpj, dividaAtivaCDA.FaseValorID, dividaAtivaCDA.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCDA, dividaAtivaNotificacao }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }





        [Test]
        public void Ao_Gerar_Um_Termo_Digital_Em_Que_A_Dívida_Nao_Possua_CDA_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.ParcelamentoJaRealizado = false;
            dividaAtivaTermoConfissaoTela.NossoNumero = null;

            var dividaAtivaCDA = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var dividaAtivaNotificacao = DividaAtivaValida(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Notificação_de_Inscrição);

            dividaAtivaNotificacao.Cobrancas.Clear();
            dividaAtivaNotificacao.Cobrancas.Add(dividaAtivaNotificacao.DividaAtivaCobrancaValida);
            
            var titulo = TituloDeParcelamentoValido(dividaAtivaCDA.ObterInteressado().PessoaID ?? 0, dividaAtivaCDA.ObterInteressado().Nome, dividaAtivaCDA.ObterInteressado().CpfCnpj, dividaAtivaCDA.FaseValorID, dividaAtivaCDA.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCDA, dividaAtivaNotificacao }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_Em_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Mesmo_Deve_Possuir_Processo_Administrativo_Gerado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.ProcessoAdministrativo);
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Número_Do_Termo_Deve_Estar_PReenchido_E_Deve_Corresponder_Ao_Protocolo_Do_Processo_Adiministrativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissao.ProcessoAdministrativo.NumeroProtocoloFormatado, dividaAtivaTermoConfissao.Numero);
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_A_Situação_Do_Mesmo_Deve_Ser_AGUARDANDO_ASSINATURA()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA, dividaAtivaTermoConfissao.SituacaoValorID);
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_A_Quantidade_De_Parcelas_Ativas_Deve_Ser_A_Mesma_Da_Solicitada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.QuantidadeParcelas, dividaAtivaTermoConfissao.ParcelasAtivas.Count());
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_As_Parcelas_Ativas_Devem_Possuir_Guias()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.Any()));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Valor_Da_Parcela_Deve_Ser_Igual_A_Somatoria_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Valor == x.Guias.Sum(g => g.Valor)));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_A_Data_De_Vencimento_Da_Parcela_Deve_Ser_Igual_A_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.All(g => g.DataVencimento == x.DataVencimento)));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Numero_Da_Parcela_Deve_Ser_Igual_A_Das_Guias_Da_Parcela()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(x => x.Guias.All(g => g.NumeroParcela == x.Numero)));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Mesmo_Deve_Possuir_Um_Histórico_Com_A_Acao_Novo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.All(x => x.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Novo));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Mesmo_Deve_Estar_Relacionado_Com_A_Cobranca_Da_Divida_E_Sua_Respectiva_Memoria_De_Calculo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Pagamentos.All(x => x.ControlesDePagamentos.All(c => c.MemoriaCalculo != null && c.Cobranca != null)));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_As_Dívidas_Devem_Possuir_O_Último_Histórico_A_Acao_Termo_de_Confissão_de_Dívida_Gerado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado, dividaAtivaCartaCobranca.Historicos.Last().AcaoValorID);
        }

        //[Test]
        //public void Dado_Gerar_Termo_De_Confissão_Realizado_Na_Fase_Executiva_O_Controle_De_Pagamento_Deve_Possuir_Um_Titulo_De_Honorarios_De_Sucumbencia()
        //{
        //    var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
        //    var dividaAtivaCDA = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.CDA);
        //    var cda = CertidaoDividaAtivaBuilder
        //        .CriarUmaNovaCertidaoDividaAtiva()
        //        .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
        //        .ComNumero("222")
        //        .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
        //        .ComDataEmissao(Today.AddYears(-1))
        //        .Criar();
        //    var memoriaCalculo = MemoriaTeste();
        //    memoriaCalculo.DividaAtiva = dividaAtivaCDA;
        //    var memoriaCalculoPagamento = DividaAtivaCobrancaExecFiscMemoriaPagBuilder
        //        .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
        //        .ComDataCadastro(Now)
        //        .ComMemoriaCalculoFinal(memoriaCalculo)
        //        .Criar();
        //    var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
        //        .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
        //        .AdicionarCertidao(cda)
        //        .ComDividaAtivaCobranca(dividaAtivaCDA.DividaAtivaCobrancaValida)
        //        .ComUltimaMemoriaCalculoPagamento(memoriaCalculoPagamento)
        //        .Criar();
        //    dividaAtivaCDA.DividaAtivaCobrancaValida.ExecucaoFiscal = execucaoFiscal;
        //    dividaAtivaCDA.DividaAtivaCobrancaValida.CertidaoDividaAtiva = cda;
        //    cda.Cobrancas.Add(dividaAtivaCDA.DividaAtivaCobrancaValida);
        //    _gerarBoletoCobrancaExecucaoFiscalService.Setup(x => x.GerarTituloFinanceiroHonorariosDeSucumbencia(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<UsuarioLogado>())).Returns(TituloBuilder.CriarUmTitulo().ComValor(150).ComTituloID(15).Criar());
        //                _novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
        //    _gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
        //    _dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCDA }.AsQueryable());
        //    _repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
        //    _repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

        //    var dividaAtivaTermoConfissao = Service.Gerar(dividaAtivaTermoConfissaoTela, UsuarioLogado);

        //    Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        //    Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Last().TituloHonorariosSucumbenciaID.HasValue);
        //}

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_O_Mesmo_Deve_Possuir_Memória_De_Cálculo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.CartaCobranca = carta;
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtivaTermoConfissao.MemoriaCalculo);
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var carta = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataEmissao(Today.AddYears(-1))
                .Criar();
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
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Dado_Gerar_Termo_De_Confissão_De_Processo_Executivo_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .AdicionarCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .Criar();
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
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Ao_Gerar_Termo_De_Confissão_De_Processo_Executivo_O_TermoID_Deve_Ser_Vinculado_Na_Cobranca_Executiva()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTelaAutomatico();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .AdicionarCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .Criar();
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
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());
            gerarTituloDividaAtivaTermoConfissaoService.Setup(x => x.Gerar(It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<EFaseDividaAtiva>(), It.IsAny<ETipoProcessoDividaAtiva>(), It.IsAny<Pessoa>(), It.IsAny<UsuarioLogado>())).Returns(TituloParcelamentoTeste());
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaExecucaoFiscal.Cobrancas.First(x=>x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal).ExecucaoFiscal.UltimoDividaAtivaTermoConfissaoID.HasValue);
            Assert.True(dividaAtivaExecucaoFiscal.Cobrancas.First(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal).ExecucaoFiscal.UltimaMemoriaCalculoPagamento.DividaAtivaTermoConfissaoID.HasValue);
        }

        private Titulo TituloParcelamentoTeste()
        {
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(500)
                .ComDataVencimento(Today.AddDays(30))
                .ComNumeroDeParcela(1)
                .ComExercicio(Today.Year)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(500)
                .ComDataVencimento(Today.AddDays(60))
                .ComNumeroDeParcela(2)
                .ComExercicio(Today.Year)
                .Criar();
            var guia3 = GuiaBuilder.CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(500)
                .ComDataVencimento(Today.AddDays(90))
                .ComNumeroDeParcela(3)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataCadastro(Today)
                .ComSaldo(1500)
                .ComValor(1500)
                .ComTotalDeParcelas(3)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .AdicionarGuia(guia3)
                .Criar();
            guia1.Titulo = titulo;
            guia2.Titulo = titulo;
            guia3.Titulo = titulo;
            return titulo;
        }
        private DividaAtivaMemoriaCalculo MemoriaTeste()
        {
            var acrescimo1 = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(15)
                .Criar();
            var acrescimoMemoria1 = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComAcrescimoDecrescimoID(4)
                .ComValor(250)
                .ComAcrescimoDecrescimo(acrescimo1)
                .Criar();
            var acrescimoMemoria2 = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComAcrescimoDecrescimoID(5)
                .ComValor(250)
                .ComAcrescimoDecrescimo(acrescimo1)
                .Criar();
            return DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComUsuarioCadastroID(5)
                .ComCalculo("Teste")
                .ComDataCadastro(Now)
                .ComValorOriginal(1000)
                .ComValorAtualizado(1500)
                .AdicionarAcrescimo(acrescimoMemoria1)
                .AdicionarAcrescimo(acrescimoMemoria2)
                .Criar();
        }
        private Protocolo ProtocoloTeste()
        {
            return ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo("65656565")
                .ComTipoProtocolo(ETipoProtocolo.Termo_de_Confissão)
                .ComProtocoloID(8)
                .Criar();
        }
        private GerarDividaAtivaTermoConfissaoPoco DividaAtivaTermoConfissaoTelaAutomatico()
        {
            return GerarDividaAtivaTermoConfissaoPocoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoPoco()
                .AdicionarDividaAtivaID(1)
                .AdicionarDividaAtivaID(2)
                .ComQuantidadeDeParcelas(3)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativo()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("71537484150")
                .ComNome("Interessado")
                .ComPessoaID(159786)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome(pessoaFisica.Nome)
                .ComCpfCnpj(pessoaFisica.CpfCnpj)
                .ComPessoa(pessoaFisica)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComNumeroProtocolo($"{Today.Year}123456789")
                .AdicionarInteressado(interessado)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoTermoConfissao()
        {
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(15987452)
                .ComNumeroProtocolo($"{Today.Year}79865456495459854")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
        }
    }
}