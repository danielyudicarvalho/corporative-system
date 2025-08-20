namespace Test.Logic.Modules.Service.Reuniao.Incumbencia.Decisao
{
    using Moq;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Test.Logic.Builders.Processo.Administrativo;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using global::Domain.Logic.Entities.Atendimento;
    using Test.Logic.Builders.Reuniao.Incumbencia;
    using static System.DateTime;

    [TestFixture]
    public  partial class DecisaoReuniaoTest
    {

        private List<int> ids = new List<int> {1};


        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));
            var reuniao = service.FinalizarDecisaoProcessoAtendimento(Guid.Empty,ids,nomeBanco,usuarioLogado);

            Assert.False(reuniao.EhValido,reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_A_Decisao_Nao_For_Encontrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, new List<int> {0}, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_A_Situacao_Da_Decisao_Nao_For_Pendente_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos.Where(x=>x.Item.ProcessoAtendimentoID.HasValue)
                .First().Decisoes.FirstOrDefault(x=>x.ReuniaoDecisaoItemID == 1).SituacaoDecisaoValorID = ESituacaoDecisaoReuniao.GERADA;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_A_Mesma_Nao_Possuir_Processo_ADM_E_Nao_For_Possivel_Gerar_O_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(),It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(new Processo {EhValido = false});


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_Obter_O_Documento_Automatico_Para_Anexar_A_Decisao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento {EhValido = false});

            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_Nao_For_Possivel_Anexar_A_Decisao_No_Porcesso_Adm_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x =>
                    x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo {EhValido = false});


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_Atendimento_E_Nao_For_Possivel_Solicitar_A_Assinatura_Para_Decisao_No_Porcesso_Adm_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x =>
                    x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdmRetorno());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo { EhValido = false });


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Decisao_Do_Atendimento_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x =>
                    x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdmRetorno());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmRetorno());


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_Do_Atendimento_A_Situacao_Da_Decisao_Deve_Ser_Gerada()
        {

            int decisaoID = ids.First();

            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x =>
                    x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdmRetorno());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmRetorno());


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            var decisao = reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos.Where(x=>x.Item.ProcessoAtendimentoID.HasValue)
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDecisaoReuniao.GERADA, decisao.SituacaoDecisaoValorID);

        }

        [Test]
        public void Ao_Finalizar_Decisao_Do_Atendimento_O_Usuario_De_Atualizacao_Deve_Ser_Igual_Ao_Logado()
        {

            int decisaoID = ids.First();

            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x =>
                    x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdmRetorno());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmRetorno());


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            var decisao = reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos.Where(x => x.Item.ProcessoAtendimentoID.HasValue)
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, decisao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Finalizar_Decisao_Do_Atendimento_A_Data_De_Atualizacao_Deve_Ser_Igual_A_Atual()
        {

            int decisaoID = ids.First();

            var reuniaoBD = ObterReuniaoFinalizarProcessoAtendimento();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var processoBD = ObterProcessoAtendimento();
            processoBD.ProcessoAdministrativoID = 1;

            processoAtendimentoService.Setup(x => x.GerarProcessoAdm(It.IsAny<int>(), It.IsAny<UsuarioLogado>()))
                .Returns(processoBD);

            documentoService
                .Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(),
                    It.IsAny<ETipoDocumentoAutomatico>())).Returns(new Documento());

            documentoProcessoAdmService.Setup(x =>
                    x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdmRetorno());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(),
                It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdmRetorno());


            var reuniao = service.FinalizarDecisaoProcessoAtendimento(codigoReuniao, ids, nomeBanco, usuarioLogado);

            var decisao = reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos.Where(x => x.Item.ProcessoAtendimentoID.HasValue)
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, decisao.DataAtualizacao.Value.Date);
        }


        private ProcessoAdministrativo ProcessoAdmRetorno()
        {
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComProcessoAdministrativoID(1)
                    .ComProcessoAdmDocumentoID(5)
                    .Criar())
                .Criar();
        }


        private Reuniao ObterReuniaoFinalizarProcessoAtendimento()
        {

            var reuniao = ObterReuniaoDecisao();

            int id = 1;

            foreach (var votacao in reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA))
            {
                foreach (var item in votacao.ItensVotacaoAtivos.Where(t=>t.Item.ProcessoAtendimentoID.HasValue))
                {
                    item.Decisoes.Add(ReuniaoDecisaoItemBuilder.CriarUmaNovaDecisao()
                        .ComSituacaoDecisaoValorID(ESituacaoDecisaoReuniao.PENDENTE)
                        .ComReuniaoDecisaoItemID(id)
                        .ComReuniaoVotacaoItemID(item.ReuniaoVotacaoItemID)
                        .ComTexto("Texto decisão")
                        .ComNumero(id)
                        .ComItem(item)
                        .ComUsuarioCadastroID(99)
                        .ComDataCadastro()
                        .ComExercicio(Today.Year)
                        .ComReuniaoVotacaoParticipanteAssinadorID(6)
                        .Criar());
                    id++;
                }
            }

            return reuniao;
        }

    }
}
