namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Protesto
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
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
    public class EnviarParaProtestoDividaAtivaAdmServiceTest : BaseProtestoDividaAtivaAdmServiceTest
    {
        private readonly DateTime _dataEnvioProtesto = Today;

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Interessado_Do_Processo_Administrativo_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Interessados.Last().Pessoa.Restricoes.Add(restricao);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(dividaAtiva.DividaAtivaID, _dataEnvioProtesto, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_CDA_Gerada_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Possua_Cobrança_Ativa_Do_Tipo_CDA_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.Cobrancas.ToList().ForEach(c => c.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_CDA_Possua_Boleto_Não_Vencido_Não_Deve_Permitir_Enviar_Para_Protesto()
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
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_CDA_Possua_Boleto_Vencido_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(100)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(100)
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
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Envio_Do_Protesto_Não_Seja_Informada_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, MinValue, usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Envio_Do_Protesto_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, Today.AddDays(1), usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Envio_Do_Protesto_Seja_Menor_Que_A_Data_Da_Emissão_Da_CDA_Não_Deve_Permitir_Enviar_Para_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEmissao.AddDays(-1), usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Para_Protesto_Realizado_O_Campo_SituaçãoValorID_Do_Processo_De_Dívida_Ativa_Deve_Ser_Aguardando_Data_Do_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Para_Protesto_Realizado_A_Última_Cobrança_Válida_Do_Processo_De_Dívida_Ativa_Deve_Ser_De_Protesto_E_As_Informações_De_Protesto_Devem_Ser_Validas()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCobrancaDividaAtiva.Protesto, dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID);
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto.HasValue);
            Assert.AreEqual(dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).DividaAtivaCertidaoID, dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCertidaoID);
            Assert.AreEqual(_dataEnvioProtesto, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto);
            Assert.AreEqual(dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).Valor, dividaAtiva.DividaAtivaCobrancaValida.Valor);
        }

        [Test]
        public void Dado_Enviar_Para_Protesto_Realizado_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_Enviado_Para_Protesto_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = service.EnviarParaProtesto(1, _dataEnvioProtesto, usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Enviado_Para_Protesto, dividaAtiva.Historicos.Last().AcaoValorID);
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
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("65035520846")
                .ComPessoa(pessoaFisica)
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
                .AdicionarInteressado(interessado)
                .Criar();
            documentoCDA.Processo = processoAdministrativo;
            documentoCDA.ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComProcessoAdmDocumento(documentoCDA)
                .ComDataEmissao(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .Criar();

            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
        }
    }
}