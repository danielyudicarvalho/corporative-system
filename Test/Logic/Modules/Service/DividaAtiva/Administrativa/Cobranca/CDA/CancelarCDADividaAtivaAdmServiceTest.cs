namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CDA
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
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarCDADividaAtivaAdmServiceTest : BaseCertidaoDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar_CDA()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Cancelar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_CDA_Gerada_Ou_Aguardando_Assinatura_Da_CDA_Não_Deve_Permitir_Cancelar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Possua_Cobrança_Ativa_Do_Tipo_CDA_Não_Deve_Permitir_Cancelar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.Cobrancas.ToList().ForEach(c => c.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Esteja_Pago_Não_Deve_Permitir_Cancelar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Esteja_Pago_Em_Cartório_Não_Deve_Permitir_Cancelar_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_CDA_Possua_Boleto_Não_Vencido_Não_Deve_Permitir_Cancelar_CDA()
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
                .ComCobranca(dividaAtiva.DividaAtivaCobrancaValida)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_O_Processo_De_Dívida_Ativa_Não_Deve_Possuir_Cobrança_De_CDA_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
        }


        [Test]
        public void Ao_Cancelar_Uma_CDA_Com_A_Situacao_Aguardando_Assinatura_Da_CDA_Retornar_Sucesso()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Uma_CDA_Com_A_Situacao_CDA_Gerada_Retornar_Sucesso()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_Em_Que_O_Processo_De_Dívida_Não_Possua_Carta_De_Cobrança_Gerada_O_Campo_DividaAtivaCobrancaValidaID_Do_Processo_De_Dívida_Ativa_Não_Deve_Estar_Preenchido()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.DividaAtivaCobrancaValidaID.HasValue);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaCobrancaValida);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_Em_Que_O_Processo_De_Dívida_Não_Possua_Carta_De_Cobrança_Gerada_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_Gerado()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.GERADO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_Em_Que_O_Processo_De_Dívida_Possua_Carta_De_Cobrança_Gerada_O_Campo_DividaAtivaCobrancaValidaID_Do_Processo_De_Dívida_Ativa_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Cobrança_Da_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtivaValida();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1555)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1555)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValidaID.HasValue);
            Assert.AreEqual(cobranca.DividaAtivaCobrancaID, dividaAtiva.DividaAtivaCobrancaValidaID);
            Assert.AreEqual(cobranca, dividaAtiva.DividaAtivaCobrancaValida);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_Em_Que_O_Processo_De_Dívida_Possua_Termo_De_Inscricao_Gerado_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_Termo_De_Inscricao_Gerado()
        {
            var dividaAtiva = DividaAtivaValida();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1555)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1555)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Termo_de_Inscrição)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_O_Documento_Da_CDA_De_Ser_Excluído()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any());
            Assert.AreEqual(ESituacaoProcessoAdmDocumento.EXCLUÍDO, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.ProcessoAdmDocumento.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_CDA_Realizado_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_CDA_Cancelada_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _documentoProcessoAdministrativoService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoDocumentoExcluido(dividaAtiva));

            dividaAtiva = _service.Cancelar(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.CDA_Cancelada, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        private DividaAtiva DividaAtivaValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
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
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComCertidaoDividaAtiva(cda)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            cobranca.Dividas.Add(dividaAtiva);
            return dividaAtiva;
        }
        private ProcessoAdministrativo ProcessoAdministrativoDocumentoExcluido(DividaAtiva dividaAtiva)
        {
            dividaAtiva.ProcessoAdministrativo.Documentos.ToList().ForEach(d => d.Excluir(_usuarioLogado));
            return dividaAtiva.ProcessoAdministrativo;
        }
    }
}