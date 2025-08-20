namespace Test.Logic.Modules.Service.Diaria.Documento
{
    using System.Linq;
    using System;
    using System.Collections.Generic;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.Arquivo.Documento;
    using Test.Logic.Builders.Diaria.Solicitacao;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class DiariaDocumentoTest
    {

        [Test]
        public void Ao_Informar_Empenho_E_Nao_Encontrar_A_Solicitacao_De_Diaria_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var diaria = service.InformarEmpenho(1, usuariosIDs, null, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido,diaria.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Informar_Empenho_E_A_Solicitacao_De_Diaria_Nao_Estiver_Com_A_Situacao_AGUARDANDO_EMPENHO_Retornar_Quebra_De_Regra()
        {
            var diariaBd = ObterDiariaEmpenho();
            diariaBd.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diariaBd);

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Empenho_Sem_Anexo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            var diaria = service.InformarEmpenho(1, usuariosIDs, null, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Empenho_E_Nao_Informar_Usuario_Assinador_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            var diaria = service.InformarEmpenho(1, new List<int>(), anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Informar_Empenho_E_Nao_For_Possivel_Obter_O_Documento_Automatico_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento {EhValido = false});

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Empenho_E_Nao_For_Possivel_Anexar_O_Documento_No_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            var processoAdmRetorno = ObterProcessoAdmRetorno();
            processoAdmRetorno.AdicionarQuebraDeRegra("Não foi possivel anexar ao processo!");

            documentoProcessoAdministrativoService.Setup(x =>
                x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmRetorno);

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()));

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Empenho_E_Nao_For_Possivel_Solicitar_Assinatura_Do_Documento_No_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            var processoAdmRetorno = ObterProcessoAdmRetorno();
            processoAdmRetorno.AdicionarQuebraDeRegra("Não foi possivel solicitar assinatura!");

            documentoProcessoAdministrativoService.Setup(x =>
                x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmRetorno);

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Informar_Empenho_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x =>
                x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Informar_Empenho_A_Novo_Situacao_Da_Solicitacao_Deve_Ser_AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x =>
                x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,diaria.SituacaoValorID);

        }

        [Test]
        public void Ao_Informar_Empenho_Um_Documento_Do_Tipo_Empenho_Ativo_Deve_Existir()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x =>
                x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(diaria.Documentos.Any(x=>x.SituacaoValorID == ESituacaoDiariaDocumento.ATIVA && x.TipoDocumentoDiariaValorID == ETipoDocumentoDiaria.Empenho));

        }

        [Test]
        public void Ao_Informar_Empenho_O_Ultimo_Historico_Deve_Ser_Atualiza_Situacao()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaEmpenho());

            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x =>
                x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarEmpenho(1, usuariosIDs, anexos, ETipoAssinaturaDocumento.LOGIN__SENHA,
                nomeBanco, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação,diaria.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO, diaria.Historicos.Last().SituacaoValorID);

        }

        private DiariaSolicitacao ObterDiariaEmpenho()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(5)
                    .ComServicoID(5)
                    .ComProtocolo(ProtocoloBuilder
                        .CriarUmNovoProtocolo()
                        .ComNumeroProtocolo($"{DateTime.Today.ToShortTimeString()}")
                        .Criar())
                    .Criar())
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO)
                .ComDiariaSolicitacaoID(1)
                .Criar();
        }
    }
}
