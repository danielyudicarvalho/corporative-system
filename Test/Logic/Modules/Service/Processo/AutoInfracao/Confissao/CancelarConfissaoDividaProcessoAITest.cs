namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarConfissaoDividaProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar_O_Termo_De_Confissão_De_Dívida()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Cancelar_O_Termo_De_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Possua_Termo_De_Confissão_De_Dívida_Ativo_Não_Deve_Permitir_Cancelar_O_Termo_De_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Termo_De_Confissão_De_Dívida_Possua_Pagamento_Não_Deve_Permitir_Cancelar_O_Termo_De_Confissão_De_Dívida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t =>
            {
                t.ParcelasAtivas.First().DataPagamento = Today;
                t.ParcelasAtivas.First().ValorPago = t.ParcelasAtivas.First().Valor;
            });
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Cancelamento_De_Termo_De_Confissão_De_Dívida_Realizado_O_Último_Termo_Do_Processo_De_Auto_De_Infração_Deve_Estar_Cancelado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAIConfissaoDivida.CANCELADO, processoAutoInfracao.ConfissoesDeDivida.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_Termo_De_Confissão_De_Dívida_Realizado_O_Documento_Do_Último_Termo_Do_Processo_De_Auto_De_Infração_Deve_Estar_Excluído()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);
            var documentoTermo = processoAutoInfracao.ProcessoAdministrativo.Documentos.First(d => d.ProcessoAdmDocumentoID == processoAutoInfracao.ConfissoesDeDivida.Last().ProcessoAdmDocumentoID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAdmDocumento.EXCLUÍDO, documentoTermo.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_Termo_De_Confissão_De_Dívida_Realizado_Todas_As_Parcelas_Do_Último_Termo_Do_Processo_De_Auto_De_Infração_Devem_Estar_Canceladas()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.ConfissoesDeDivida.Last().ParcelasAtivas.Any());
        }

        [Test]
        public void Dado_Um_Cancelamento_De_Termo_De_Confissão_De_Dívida_Realizado_O_Campo_UsuarioAtualizacaoID_Do_Último_Termo_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDivida.Last().UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAutoInfracao.ConfissoesDeDivida.Last().UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_Termo_De_Confissão_De_Dívida_Realizado_O_Campo_DataAtualizacao_Do_Último_Termo_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDivida.Last().DataAtualizacao.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.ConfissoesDeDivida.Last().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_Termo_De_Confissão_De_Dívida_Realizado_O_Situação_Do_Processo_De_Auto_De_Infração_Deve_Estar_Julgado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoComTermoCancelado);

            processoAutoInfracao = _service.CancelarConfissao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.JULGADO, processoAutoInfracao.SituacaoValorID);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var processoAdmControleAssinatura = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(areaAtual)
                .ComUsuarioDeveAssinarID(_usuarioLogado.UsuarioID)
                .ComProcessoAdmControleAssinaturaID(1)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .Criar();
            var processoAdmControleAssinatura2 = ProcessoAdmControleAssinaturaBuilder
                .CriarUmNovoProcessoAdmControleAssinatura()
                .ComAreaCadastro(areaAtual)
                .ComUsuarioDeveAssinarID(_usuarioLogado.UsuarioID + 1)
                .ComProcessoAdmControleAssinaturaID(2)
                .ComDataAssinatura(Today)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComTipoAssinaturaValorID(ETipoAssinaturaDocumento.LOGIN__SENHA)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .AdicionarControleAssinatura(processoAdmControleAssinatura)
                .AdicionarControleAssinatura(processoAdmControleAssinatura2)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("99999999999")
                .ComEmail("interessado@gmail.com")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComAreaAtual(areaAtual)
                .ComNumeroProtocolo("123456")
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComProcessoAdmDocumento(documento)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComValor(200)
                .ComDataVencimento(Today)
                .BaixadoAutomatico()
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today)
                .ComBoleto(boleto)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .Criar();
            confissaoDivida.ProcessoAutoInfracao = processoAutoInfracao;
            return processoAutoInfracao;
        }
        private ProcessoAdministrativo ProcessoAdministrativoComTermoCancelado()
        {
            var processoAdministrativo = ProcessoAutoInfracaoValido().ProcessoAdministrativo;
            processoAdministrativo.Documentos.ToList().ForEach(d => d.SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO);
            return processoAdministrativo;
        }
    }
}