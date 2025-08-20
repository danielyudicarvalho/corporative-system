namespace Test.Logic.Modules.Service.Reuniao.Incumbencia.Decisao
{
    using Moq;
    using System;
    using System.Linq;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Test.Logic.Builders.Reuniao.Incumbencia;
    using  static System.DateTime;
    [TestFixture]
    public  partial class DecisaoReuniaoTest
    {

        [Test]
        public void Ao_Editar_Uma_Decisao_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var decisaoView = ReuniaoDecisaoItemBuilder.CriarUmaNovaDecisao().Criar();

            var reuniao = service.EditarDecisao(Guid.Empty,decisaoView,usuarioLogado);

            Assert.False(reuniao.EhValido,reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Decisao_De_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(1)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Decisao_E_A_Mesma_Nao_Existir_Para_Reuniao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(0)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Editar_Uma_Decisao_E_A_Situacao_Da_Decisao_Nao_For_Pendente_Retornar_Quebra_De_Regra()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();
            reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID).SituacaoDecisaoValorID = ESituacaoDecisaoReuniao.GERADA;

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Decisao_E_Nao_Informar_O_Texto_Da_Mesma_Retornar_Quebra_De_Regra()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Decisao_E_Nao_Informar_O_Numero_Da_Mesma_Retornar_Quebra_De_Regra()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComTexto("Teste teste teste")
                .ComNumero(0)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Editar_Uma_Decisao_Que_Satisfaca_Todas_Regras_De_Negocio_Retornar_Sucesso()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Editar_Uma_Decisao_O_Texto_Deve_Corresponder_Ao_Informado()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            var decisao = reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(decisaoView.Texto, decisao.Texto);
        }

        [Test]
        public void Ao_Editar_Uma_Decisao_O_Numero_Deve_Corresponder_Ao_Informado()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            var decisao = reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(decisaoView.Numero, decisao.Numero);

        }

        [Test]
        public void Ao_Editar_Uma_Decisao_A_Situacao_Da_Penalidade_Deve_Corresponder_Ao_Informado()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .ComSituacaoPenalidadeValorID(ESituacaoPenalidade.Grau_máximo)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            var decisao = reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(decisaoView.SituacaoPenalidadeValorID, decisao.SituacaoPenalidadeValorID);
        }

        [Test]
        public void Ao_Editar_Uma_Decisao_O_Motivo_Da_Penalidade_Deve_Corresponder_Ao_Informado()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .ComSituacaoPenalidadeValorID(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoMotivoID(9)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            var decisao = reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(decisaoView.ProcessoMotivoID, decisao.ProcessoMotivoID);


        }

        [Test]
        public void Ao_Editar_Uma_Decisao_O_Usuario_De_Atualizacao_Deve_Corresponder_Ao_Logado()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .ComSituacaoPenalidadeValorID(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoMotivoID(9)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            var decisao = reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, decisao.UsuarioAtualizacaoID);


        }

        [Test]
        public void Ao_Editar_Uma_Decisao_A_Data_De_Atualizacao_Deve_Corresponder_A_Atual()
        {

            var decisaoID = 1;

            var reuniaoBD = ObterReuniaoFinalizarProcessoAI();

            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var decisaoView = ReuniaoDecisaoItemBuilder
                .CriarUmaNovaDecisao()
                .ComReuniaoDecisaoItemID(decisaoID)
                .ComNumero(6)
                .ComTexto("novo texto")
                .ComSituacaoPenalidadeValorID(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoMotivoID(9)
                .Criar();
            var reuniao = service.EditarDecisao(codigoReuniao, decisaoView, usuarioLogado);

            var decisao = reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).First().ItensVotacaoAtivos
                .First().Decisoes.FirstOrDefault(x => x.ReuniaoDecisaoItemID == decisaoID);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, decisao.DataAtualizacao.Value.Date);

        }

    }
}
