namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Autenticacao.Usuario;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static Commons.Util.Util;
    using static System.DateTime;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.Votar(Guid.NewGuid(),null,1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaVotarPorOpcao();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Votar(reuniao.Codigo, null,1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_A_Reunião_Não_Possua_Votação_Com_A_Situação_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().SituacaoValorID = ESituacaoReuniaoVotacao.CANCELADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Votar(reuniao.Codigo, null,1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_O_Participante_Não_Esteja_Apto_Para_A_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ParticipantesVotacao.ToList().ForEach(p => p.AcaoValorID = EAcaoParticipanteReuniao.Preside);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Votar(reuniao.Codigo, null,1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_O_Participante_Já_Tenha_Votado_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).DataVoto = Now;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Votar(reuniao.Codigo, null,1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_O_Participante_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).SituacaoValorID = ESituacaoReuniaoVotacaoParticipante.CANCELADO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Votar(reuniao.Codigo, null,1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_A_Senha_Informada_Não_Seja_A_Mesma_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaVotarPorOpcao());

            var reuniao = _service.Votar(Guid.NewGuid(), null,1, _senhaParticipante + "15465464654654", _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_E_E_O_Opaocao_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var reuniaoDB = ReuniaoValidaParaVotarPorOpcao();
            reuniaoDB.Votacoes.Last().OpcoesAtivas.First(x=>x.ReuniaoVotacaoOpcaoID == 1).SituacaoValorID = ESituacaoReuniaoVotacaoOpcao.CANCELADA;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoDB);

            var reuniao = _service.Votar(Guid.NewGuid(), null, 1, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Votar_Por_Opcao_E_A_Opaocao_Nao_Estiver_Na_Base_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaVotarPorOpcao());

            var reuniao = _service.Votar(Guid.NewGuid(), null, 99, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Votar_Por_Opcao_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaVotarPorOpcao());

            var reuniao = _service.Votar(Guid.NewGuid(), null,1, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Votar_Por_Opcao_O_Campo_Data_Voto_Do_Participante_Deve_Estar_Preenchido_E_Deve_Ser_Valido()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaVotarPorOpcao());

            var reuniao = _service.Votar(Guid.NewGuid(), null,1, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).DataVoto?.Date);
        }

        [Test]
        public void Ao_Votar_Por_Opcao_O_Campo_Voto_Do_Participante_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Mesmo()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaVotarPorOpcao());

            var voto = 1;

            var reuniao = _service.Votar(Guid.NewGuid(), null,voto, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(voto, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).ReuniaoVotacaoOpcaoID);
        }

        [Test]
        public void Ao_Votar_Por_Opcao_Realizada_A_Situação_Do_Participante_Deve_Ser_Votou()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaVotarPorOpcao());

            var reuniao = _service.Votar(Guid.NewGuid(), null,1, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoParticipante.VOTOU, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).SituacaoValorID);
        }

        private Reuniao ReuniaoValidaParaVotarPorOpcao()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComSenha(Md5.Codifique(_senhaParticipante))
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(10)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComUsuario(usuario)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(11)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComEfetivo(participante1)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .Criar();
            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(20)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(21)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComEfetivo(participante2)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .Criar();
            var participante3 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(30)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participantePresidente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(40)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(10)
                .ComSituacaoValorID(ESituacaoReuniaoItem.EM_VOTAÇÃO)
                .Criar();
            var itemVotacao = ReuniaoVotacaoItemBuilder
                .CriarUmNovoItemVotacao()
                .ComReuniaoVotacaoItemID(10)
                .ComItem(item)
                .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                .Criar();
            var participanteVotacao1 = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComReuniaoVotacaoParticipanteID(10)
                .ComParticipante(participante1)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .Criar();
            var participanteVotacao2 = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComReuniaoVotacaoParticipanteID(20)
                .ComParticipante(participante2)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .Criar();
            var participanteVotacao3 = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComReuniaoVotacaoParticipanteID(30)
                .ComParticipante(participante3)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .Criar();
            var participantePresidenteVotacao = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComReuniaoVotacaoParticipanteID(40)
                .ComParticipante(participantePresidente)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.ATIVO)
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .Criar();
            var votacao = ReuniaoVotacaoBuilder
                .CriarUmaNovaVotacao()
                .ComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO)
                .ComTipoVotacao(ETipoVotacaoReuniao.Por_Opção)
                .ComQtdParticipantes(3)
                .ComQtdQuorum(2)
                .AdicionarOpcao(ReuniaoVotacaoOpcaoBuilder
                    .CriarUmaNovaOpcao()
                    .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                    .ComDescricao("Sim")
                    .ComReuniaoVotacaoOpcaoID(1)
                    .Criar())
                .AdicionarOpcao(ReuniaoVotacaoOpcaoBuilder
                    .CriarUmaNovaOpcao()
                    .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                    .ComDescricao("Não")
                    .ComReuniaoVotacaoOpcaoID(2)
                    .Criar())
                .AdicionarOpcao(ReuniaoVotacaoOpcaoBuilder
                    .CriarUmaNovaOpcao()
                    .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                    .ComDescricao("Talvez")
                    .ComReuniaoVotacaoOpcaoID(3)
                    .Criar())

                .AdicionarItem(itemVotacao)
                .AdicionarParticipante(participanteVotacao1)
                .AdicionarParticipante(participanteVotacao2)
                .AdicionarParticipante(participanteVotacao3)
                .AdicionarParticipante(participantePresidenteVotacao)
                .Criar();

            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComQuantidadeQuorum(2)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participanteSuplente1)
                .AdicionarParticipante(participante2)
                .AdicionarParticipante(participanteSuplente2)
                .AdicionarParticipante(participante3)
                .AdicionarParticipante(participantePresidente)
                .AdicionarItem(item)
                .AdicionarVotacao(votacao)
                .Criar();

            votacao.Reuniao = reuniao;
            return reuniao;
        }
    }
}