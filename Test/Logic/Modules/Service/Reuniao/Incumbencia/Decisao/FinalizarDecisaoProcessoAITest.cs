namespace Test.Logic.Modules.Service.Reuniao.Incumbencia.Decisao
{
    using Moq;
    using System;
    using System.Linq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Test.Logic.Builders.Reuniao.Incumbencia;
    using static System.DateTime;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.Processo.AutoInfracao;

    [TestFixture]
    public  partial class DecisaoReuniaoTest
    {

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_AI_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));
            var reuniao = service.FinalizarDecisaoProcessoAI(Guid.Empty,1,nomeBanco,usuarioLogado);

            Assert.False(reuniao.EhValido,reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_AI_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, 1, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_AI_E_A_Decisao_Nao_For_Encontrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, 0, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_AI_E_A_Situacao_Da_Decisao_Nao_For_Pendente_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x=>x.ReuniaoDecisaoItemID == 1).SituacaoDecisaoValorID = ESituacaoDecisaoReuniao.GERADA;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, 1, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_De_Um_Processo_AI_E_Nao_For_Possivel_Vincular_A_Decisao_No_Processo_AI_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            processoAIService
                .Setup(x => x.InformarDecisaoInstancia(It.IsAny<int>(), It.IsAny<ProcessoAIJulgamento>(),
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAutoInfracao {EhValido = false});

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, 1, nomeBanco, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Decisao_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            processoAIService
                .Setup(x => x.InformarDecisaoInstancia(It.IsAny<int>(), It.IsAny<ProcessoAIJulgamento>(),
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAI());

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, 1, nomeBanco, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Decisao_A_Situacao_Da_Decisao_Deve_Ser_Gerada()
        {

            int decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            processoAIService
                .Setup(x => x.InformarDecisaoInstancia(It.IsAny<int>(), It.IsAny<ProcessoAIJulgamento>(),
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAI());

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, decisaoID, nomeBanco, usuarioLogado);

            var decisao = reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDecisaoReuniao.GERADA, decisao.SituacaoDecisaoValorID);

        }

        [Test]
        public void Ao_Finalizar_Decisao_O_Usuario_De_Atualizacao_Deve_Ser_Igual_Ao_Logado()
        {

            int decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            processoAIService
                .Setup(x => x.InformarDecisaoInstancia(It.IsAny<int>(), It.IsAny<ProcessoAIJulgamento>(),
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAI());

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, decisaoID, nomeBanco, usuarioLogado);

            var decisao = reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, decisao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Finalizar_Decisao_A_Data_De_Atualizacao_Deve_Ser_Igual_A_Atual()
        {

            int decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            processoAIService
                .Setup(x => x.InformarDecisaoInstancia(It.IsAny<int>(), It.IsAny<ProcessoAIJulgamento>(),
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAI());

            var reuniao = service.FinalizarDecisaoProcessoAI(codigoReuniao, decisaoID, nomeBanco, usuarioLogado);

            var decisao = reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, decisao.DataAtualizacao.Value.Date);
        }


        private ProcessoAutoInfracao ProcessoAI()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIJulgamentoValido(ProcessoAIJulgamentoBuilder
                    .CriarUmNovoProcessoAIJulgamento()
                    .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder
                        .CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(1)
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .Criar())
                    .Criar())
                .Criar();
        }


        private Reuniao ObterReuniaoFinalizarProcessoAI()
        {

            var reuniao = ObterReuniaoDecisao();

            int id = 1;

            foreach (var votacao in reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA))
            {
                foreach (var item in votacao.ItensVotacaoAtivos)
                {
                    item.Decisoes.Add(ReuniaoDecisaoItemBuilder.CriarUmaNovaDecisao()
                        .ComSituacaoDecisaoValorID(ESituacaoDecisaoReuniao.PENDENTE)
                        .ComSituacaoPenalidadeValorID(ESituacaoPenalidade.Manter_em_grau_mínimo)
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
