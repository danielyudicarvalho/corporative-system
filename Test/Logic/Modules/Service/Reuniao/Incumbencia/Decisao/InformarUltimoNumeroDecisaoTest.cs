namespace Test.Logic.Modules.Service.Reuniao.Incumbencia.Decisao
{
    using System;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Reuniao.Agenda;
    using Test.Logic.Builders.Reuniao.Incumbencia;
    using Test.Logic.Builders.Reuniao.Pauta;
    using Test.Logic.Builders.Reuniao.Votacao;
    using static System.DateTime;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;

    public partial class DecisaoReuniaoTest
    {
        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));
            var reuniao = service.InformarUltimoNumeroDecisao(Guid.Empty,1, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_E_A_Situacao_Da_Reuniao_Nao_For_Encerrada_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoNumeroDecisao();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, 1, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_Negativo_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoNumeroDecisao();            
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, -1, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_E_A_Reuniao_Ja_Possuir_Decisao_Informada_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoNumeroDecisao();
            reuniaoBD.Votacoes.Add(ReuniaoVotacaoBuilder
                .CriarUmaNovaVotacao()
                .ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .AdicionarItem(ReuniaoVotacaoItemBuilder
                    .CriarUmNovoItemVotacao()
                    .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                    .AdicionarDecisao(ReuniaoDecisaoItemBuilder
                        .CriarUmaNovaDecisao()
                        .ComSituacaoDecisaoValorID(ESituacaoDecisaoReuniao.PENDENTE)
                        .Criar())
                    .Criar())
                .Criar());
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            repository.Setup(x => x.ExisteDecisaoMaiorQueONumeroParaOExercicio(It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, 1, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_E_Ja_Existir_Uma_Decisao_Com_Numero_Maior_Que_O_Informado_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoNumeroDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            repository.Setup(x => x.ExisteDecisaoMaiorQueONumeroParaOExercicio(It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(true);

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, 1, usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var reuniaoBD = ReuniaoNumeroDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            repository.Setup(x => x.ExisteDecisaoMaiorQueONumeroParaOExercicio(It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, 1, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());


        }

        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_Para_Uma_Reuniao_Que_Ja_Possui_Numero_Informado_Mas_Nao_Possui_Decisao_Retornar_Sucesso()
        {

            var reuniaoBD = ReuniaoNumeroDecisao();
            reuniaoBD.UltimoNumeroDecisao = 66;
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);


            repository.Setup(x => x.ExisteDecisaoMaiorQueONumeroParaOExercicio(It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, 1, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Ultimo_Numero_De_Decisao_O_Numero_Deve_Corresponder_Ao_Informado()
        {

            var reuniaoBD = ReuniaoNumeroDecisao();
            repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            repository.Setup(x => x.ExisteDecisaoMaiorQueONumeroParaOExercicio(It.IsAny<int>(), It.IsAny<int>(),
                It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var numero = 55;

            var reuniao = service.InformarUltimoNumeroDecisao(codigoReuniao, numero, usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());

            Assert.AreEqual(numero,reuniao.UltimoNumeroDecisao);
        }


        private Reuniao ReuniaoNumeroDecisao()
        {
            return ReuniaoBuilder.CriarUmaNovaReuniao()
                .ComCodigo(codigoReuniao)
                .ComSituacao(ESituacaoReuniao.ENCERRADA)
                .ComPauta(ReuniaoPautaBuilder
                    .CriarUmaNovaPauta()
                    .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                    .ComAgendaReuniao(AgendaReuniaoBuilder
                        .CriarUmaNovaAgendaReuniao()
                        .ComExercicio(Today.Year)
                        .ComFinalidadeValorID(EFinalidadeReuniao.Plenária)
                        .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                        .Criar())
                    .Criar())
                .Criar();
        }
    }
}
