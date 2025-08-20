namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Encerrar_Votacao_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Votacao_E_A_Reuniao_Nao_Estiver_Em_Andamento_Retornar_Quebra_De_Regra()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.SituacaoValorID = ESituacaoReuniao.INICIADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Votacao_E_Nao_Encontrar_A_Votacao_Em_Andamento_Retornar_Quebra_De_Regra()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().SituacaoValorID = ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Votacao_E_O_Total_De_Quorrum_For_Maior_Que_Total_De_Votos_Retornar_Quebra_De_Regra()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().QtdQuorum = 25;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Votacao_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Votacao_A_Situacao_Da_Votacao_Deve_Ser_Encerrada()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacao.ENCERRADA, reuniao.Votacoes.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votacao_A_Data_Fim_Da_Votacao_Deve_Ser_A_Atual()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, reuniao.Votacoes.Last().DataFinal.Value.Date);
        }

        [Test]
        public void Ao_Encerrar_Votacao_Os_Itens_Devem_Estar_Com_A_Situacao_Encerrado()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().ItensVotacao.All(x => x.Item.SituacaoValorID == ESituacaoReuniaoItem.ENCERRADO));
        }

        [Test]
        public void Ao_Encerrar_Votacao_Os_Participantes_Que_Votaram_Deve_Estar_Com_A_Situacao_Votou()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().ParticipantesVotacao.Where(x => x.DataVoto.HasValue).All(x => x.SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.VOTOU));
        }

        [Test]
        public void Ao_Encerrar_Votacao_Os_Participantes_Que_Nao_Votaram_Deve_Estar_Com_A_Situacao_NÃO_PARTICIPOU()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().ParticipantesVotacao.Where(x => !x.DataVoto.HasValue).All(x => x.SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU));
        }

        [Test]
        public void Ao_Encerrar_Votacao_O_Campo_QtdFavoravel_Deve_Corresponder_A_Quantidade_De_Votos_Favoravel()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.Votacoes.Last().QtdFavoravel, reuniao.Votacoes.Last().ParticipantesVotacao.Count(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Favorável));
        }

        [Test]
        public void Ao_Encerrar_Votacao_O_Campo_QtdContrario_Deve_Corresponder_A_Quantidade_De_Votos_Contrario()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.Votacoes.Last().QtdContrario, reuniao.Votacoes.Last().ParticipantesVotacao.Count(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Contrário));
        }

        [Test]
        public void Ao_Encerrar_Votacao_O_Campo_QtdAbstencao_Deve_Corresponder_A_Quantidade_De_Votos_De_Abster_Se()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.Votacoes.Last().QtdAbstencao, reuniao.Votacoes.Last().ParticipantesVotacao.Count(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se));
        }

        [Test]
        public void Ao_Encerrar_Votacao_O_Campo_QtdNaoParticipou_Deve_Corresponder_A_Quantidade_De_Participantes_Com_Situacao_NÃO_PARTICIPOU__Fora_O_Presidente()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.Votacoes.Last().QtdNaoParticipou, reuniao.Votacoes.Last().ParticipantesVotacao.Where(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota).Count(x => x.SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU));
        }

        [Test]
        public void Ao_Encerrar_Votacao_Que_Nao_Ocorra_Empate_O_Participante_Que_Preside_Deve_Ficar_Com_A_Situacao_Nao_Participou()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU, reuniao.Votacoes.Last().ParticipantesVotacao.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside).SituacaoValorID);
        }

        [Test]
        public void Ao_Encerrar_Votacao_Que_Ocorra_Empate_O_Participante_Que_Preside_Deve_Ficar_Com_A_Situacao_Ativo()
        {
            var reuiniaoBD = ReuniaoValidaParaEncerrarVotacao();
            reuiniaoBD.Votacoes.Last().ParticipantesVotacao.First(x => x.VotoValorID == ETipoOpcaoVotoReuniao.Abster___se).VotoValorID = ETipoOpcaoVotoReuniao.Contrário;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.EncerrarVotacao(codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoParticipante.ATIVO, reuniao.Votacoes.Last().ParticipantesVotacao.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside).SituacaoValorID);
        }

        private Reuniao ReuniaoValidaParaEncerrarVotacao()
        {
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(1)
                .ComSituacaoValorID(ESituacaoReuniaoItem.EM_VOTAÇÃO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComResumo("teste")
                .ComOrdem(1)
                .ComNivel(1)
                .ComHistorico()
                .Criar();
            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(1)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(1)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(2)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(2)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participante3 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(3)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(3)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participante4 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(4)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(4)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participante5 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(5)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(5)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .Criar();
            var participantePresidente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(6)
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComCodigo(Guid.NewGuid())
                .ComUsuarioID(5)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();

            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComCodigo(codigo)
                .AdicionarVotacao(ReuniaoVotacaoBuilder
                    .CriarUmaNovaVotacao()
                    .ComReuniaoVotacaoID(1)
                    .ComDataInicio(Today)
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                        .ComDataVoto(Today)
                        .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Favorável)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .ComParticipante(participante1)
                        .Criar()
                    )
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                        .ComDataVoto(Today)
                        .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Favorável)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .ComParticipante(participante2)
                        .Criar())
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                        .ComDataVoto(Today)
                        .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Abster___se)
                        .ComParticipante(participante3)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .Criar()
                    )
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .ComParticipante(participante4)
                        .Criar())

                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                        .ComDataVoto(Today)
                        .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Contrário)
                        .ComAcao(EAcaoParticipanteReuniao.Vota)
                        .ComParticipante(participante5)
                        .Criar())
                    .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder.CriarUmNovoParticipanteVotacao()
                        .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                        .ComParticipante(participantePresidente)
                        .ComAcao(EAcaoParticipanteReuniao.Preside)
                        .Criar())
                    .ComTipoVotacao(ETipoVotacaoReuniao.Maioria_Simples)
                    .ComQtdQuorum(3)
                    .ComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO)
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(item)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .Criar())
                .AdicionarItem(item)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participante2)
                .AdicionarParticipante(participante3)
                .AdicionarParticipante(participante4)
                .AdicionarParticipante(participante5)
                .Criar();
        }
    }
}