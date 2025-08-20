namespace Test.Logic.Modules.Service.Diaria.Documento
{
    using System.Linq;
    using System;
    using System.Collections.Generic;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Test.Logic.Builders.Diaria.Solicitacao;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class DiariaDocumentoTest
    {
        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Nao_Encontrar_A_Solicitacao_De_Diaria_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty,1,2,ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido,diaria.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_A_Solicitacao_De_Diaria_Nao_Estiver_Com_A_Situacao_AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO_Retornar_Quebra_De_Regra()
        {
            var diariaBd = ObterDiariaAutorizacaoPagamento();
            diariaBd.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(diariaBd);

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Os_Usuarios_Que_Devem_Assinar_Forem_Os_Mesmos_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 1, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Nao_For_Possivel_Obter_O_Primeiro_Usuario_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Nao_For_Possivel_Obter_O_Segundo_Usuario_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1));

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Nao_For_Possivel_Gerar_O_Novo_Documento_Do_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            var processoDocAdmRetorno = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar();
            processoDocAdmRetorno.AdicionarQuebraDeRegra("Não foi possível gerar novo documento!");

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(processoDocAdmRetorno);

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Nao_For_Possivel_Finalizar_O_Novo_Documento_Do_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            var processoDocAdmRetorno = ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar();
            processoDocAdmRetorno.AdicionarQuebraDeRegra("Não foi possível finalizar documento!");

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());

            documentoProcessoAdministrativoService
                .Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(processoDocAdmRetorno);

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_E_Nao_For_Possivel_Solicitar_A_Assinatura_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            var processoAdmRetorno = ObterProcessoAdmRetorno();
            processoAdmRetorno.AdicionarQuebraDeRegra("Não foi possível solicitar assinatura documento!");

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());

            documentoProcessoAdministrativoService
                .Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).Criar());
            
            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(processoAdmRetorno);

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());

            documentoProcessoAdministrativoService
                .Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_A_Novo_Situacao_Da_Solicitacao_Deve_Ser_DOCUMENTAÇÃO_RECEBIDA()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());

            documentoProcessoAdministrativoService
                .Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA, diaria.SituacaoValorID);

        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_Empenho_Um_Documento_Do_Tipo_Autorização_para_pagamento_Ativo_Deve_Existir()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());

            documentoProcessoAdministrativoService
                .Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(diaria.Documentos.Any(x => x.SituacaoValorID == ESituacaoDiariaDocumento.ATIVA && x.TipoDocumentoDiariaValorID == ETipoDocumentoDiaria.Autorização_para_pagamento));

        }

        [Test]
        public void Ao_Informar_Autorizacao_Para_Pagamento_O_Ultimo_Historico_Deve_Ser_Atualiza_Situacao()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaAutorizacaoPagamento());

            usuarioRepository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAssinador(1)).Returns(ObterUsuarioAssinador(2));

            documentoProcessoAdministrativoService
                .Setup(x => x.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().Criar());

            documentoProcessoAdministrativoService
                .Setup(x => x.Finalizar(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).Criar());

            documentoProcessoAdministrativoService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(),
                It.IsAny<List<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ObterProcessoAdmRetorno());

            var diaria = service.InformarAutorizacaoParaPagamento(1, string.Empty, 1, 2, ETipoAssinaturaDocumento.LOGIN__SENHA, usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação, diaria.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA, diaria.Historicos.Last().SituacaoValorID);

        }

        private Usuario ObterUsuarioAssinador(int usuarioID)
        {
            return UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(usuarioID)
                .ComNome($"Usuário {usuarioID}")
                .Criar();
        }

        private DiariaSolicitacao ObterDiariaAutorizacaoPagamento()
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
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO)
                .ComDiariaSolicitacaoID(1)
                .Criar();
        }
    }
}
