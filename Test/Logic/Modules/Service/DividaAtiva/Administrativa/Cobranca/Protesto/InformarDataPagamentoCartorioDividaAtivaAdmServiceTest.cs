namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Protesto
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InformarDataPagamentoCartorioDividaAtivaAdmServiceTest : BaseProtestoDividaAtivaAdmServiceTest
    {
        private readonly DateTime _dataPagamentoCartorio = Today;

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Possua_Cobrança_Ativa_Com_Boleto_Não_Vencido_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .ComDividaAtivaCobrancaPagamentoID(15742)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComCobranca(dividaAtiva.DividaAtivaCobrancaValida)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_Em_Protesto_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Possua_Cobrança_Ativa_Do_Tipo_Protesto_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.Cobrancas.ToList().ForEach(c => c.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Pagamento_Em_Cartório_Não_Seja_Informada_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, MinValue, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Pagamento_Em_Cartório_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, Today.AddDays(1), usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Data_Do_Pagamento_Em_Cartório_E_Possuir_Data_Do_Protesto_Não_Deve_Permitir_Informar_Data_Pagamento_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto = Today;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_Pagamento_Cartório_Realizado_O_Campo_SituaçãoPagamentoValorID_Do_Processo_De_Dívida_Ativa_Deve_Ser_Pago_Em_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO, dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
        }

        [Test]
        public void Dado_Informar_Data_Pagamento_Cartório_Realizado_O_Campo_DataPagamentoCartorio_Da_CDA_Da_Última_Cobrança_Válida_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Data_Informada()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio.HasValue);
            Assert.AreEqual(_dataPagamentoCartorio, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio);
        }

        [Test]
        public void Dado_Informar_Data_Pagamento_Cartório_Realizado_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_Pagamento_Informado_Em_Cartório_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Pagamento_Informado_Em_Cartório, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Informar_Data_Pagamento_Cartório_A_Situação_Da_Divida_Deve_Ser_ARQUIVADO()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.InformarDataPagamentoCartorio(1, _dataPagamentoCartorio, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.ARQUIVADO,dividaAtiva.SituacaoValorID);
            Assert.AreEqual(EAcaoDividaAtiva.Pagamento_Informado_Em_Cartório, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        private DividaAtiva DividaAtivaValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioLogado.UsuarioID)
                .ComNome(usuarioLogado.Nome)
                .ComCpf(usuarioLogado.CPF)
                .Criar();
            var sumarioAnexo = new SumarioAnexo
            {
                SumarioAnexoID = 1,
                ArquivoID = Guid.NewGuid(),
                SituacaoValorID = ESituacaoSumarioAnexo.ATIVO
            };
            var documentoCDA = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15963)
                .ComTitulo("Titulo")
                .ComSumarioAnexo(sumarioAnexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAreaCadastro(areaAtual)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarDocumento(documentoCDA)
                .Criar();
            documentoCDA.Processo = processoAdministrativo;
            documentoCDA.ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComProcessoAdmDocumento(documentoCDA)
                .ComDataEmissao(Today.AddDays(-5))
                .ComDataEnvioProtesto(Today.AddDays(-4))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
        }
    }
}