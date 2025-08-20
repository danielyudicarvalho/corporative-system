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

        private readonly int opcaoID  = 1;

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_A_Reuniao_Nao_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_A_Reunião_Não_Possua_Votação_Com_A_Situação_Em_Votação_Encerrada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().SituacaoValorID = ESituacaoReuniaoVotacao.CANCELADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_A_Reuniao_Nao_Esteja_Empatada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ResultadoVotacaoValorID = EResultadoVotacao.Rejeitado;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_A_Reuniao_Esteja_Empatada_E_Ja_Possuir_Resultado_Final_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ResultadoFinalVotacaoValorID = EResultadoVotacao.Rejeitado;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_O_Participante_Já_Tenha_Votado_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).DataVoto = Now;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());
            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_O_Participante_Não_Esteja_Acao_Preside_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).AcaoValorID = EAcaoParticipanteReuniao.Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_O_Participante_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoEmpatadaValidaParaVotarPorOpcao();
            reuniao.Votacoes.First().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).SituacaoValorID = ESituacaoReuniaoVotacaoParticipante.CANCELADO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            reuniao = _service.VotarPresidente(reuniao.Codigo, null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_A_Senha_Informada_Não_Seja_A_Mesma_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, opcaoID, _senhaParticipante + "15465464654654", _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Que_Nao_Exista_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, 99, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Que_Nao_Esteja_Empatada_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, 3, _senhaParticipante, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_O_Campo_Data_Voto_Do_Participante_Deve_Estar_Preenchido_E_Deve_Ser_Valido()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());
            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).DataVoto?.Date);
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_O_Campo_Voto_Do_Participante_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Mesmo()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(opcaoID, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).ReuniaoVotacaoOpcaoID);
        }

        [Test]
        public void Ao_Presidente_Votar_Por_Opcao_Realizada_A_Situação_Do_Participante_Deve_Ser_Votou()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null, opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoParticipante.VOTOU, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).SituacaoValorID);
        }

        [Test]
        public void Ao_Presidente_Vortar_Por_Opcao_O_Campo_Resultado_Deve_Ser_De_Acordo_Com_Voto()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoEmpatadaValidaParaVotarPorOpcao());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.VotarPresidente(Guid.NewGuid(), null,opcaoID, _senhaParticipante, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoParticipante.VOTOU, reuniao.Votacoes.Last().ParticipantesVotacao.First(p => p.Participante.UsuarioID == _usuarioLogado.UsuarioID).SituacaoValorID);
            Assert.AreEqual(EResultadoVotacao.Aprovado, reuniao.Votacoes.Last().ResultadoFinalVotacaoValorID);
            Assert.AreEqual(opcaoID, reuniao.Votacoes.Last().ReuniaoVotacaoOpcaoMaisVotadaID);
        }

        private Reuniao ReuniaoEmpatadaValidaParaVotarPorOpcao()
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
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .Criar();

            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(20)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .Criar();

            var participante3 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(30)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .Criar();
            var participantePresidente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(40)
                .ComCodigo(Guid.NewGuid())
                .ComUsuario(usuario)
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .Criar();
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(10)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ENCERRADO)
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
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComDataVoto(Now)
                .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Favorável)
                .Criar();
            var participanteVotacao2 = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComReuniaoVotacaoParticipanteID(20)
                .ComParticipante(participante2)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                .ComDataVoto(Now)
                .ComTipoOpcaoVoto(ETipoOpcaoVotoReuniao.Contrário)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .Criar();
            var participanteVotacao3 = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComReuniaoVotacaoParticipanteID(30)
                .ComParticipante(participante3)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.NÃO_PARTICIPOU)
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
                .ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .ComTipoVotacao(ETipoVotacaoReuniao.Por_Opção________Secreta)
                .ComQtdParticipantes(3)
                .ComQtdQuorum(2)
                .ComQtdAbstencao(1)
                .ComQtdContrario(1)
                .ComQtdFavoravel(1)
                .ComQtdNaoParticipou(0)
                .ComResultado(EResultadoVotacao.Empate)
                .AdicionarItem(itemVotacao)
                .AdicionarParticipante(participanteVotacao1)
                .AdicionarParticipante(participanteVotacao2)
                .AdicionarParticipante(participanteVotacao3)
                .AdicionarParticipante(participantePresidenteVotacao)
                .AdicionarOpcao(ReuniaoVotacaoOpcaoBuilder
                    .CriarUmaNovaOpcao()
                    .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                    .ComDescricao("Sim")
                    .ComReuniaoVotacaoOpcaoID(1)
                    .ComQuantidadeVoto(1)
                    .ComResultadoVotacao(EResultadoVotacao.Empate)
                    .Criar())
                .AdicionarOpcao(ReuniaoVotacaoOpcaoBuilder
                    .CriarUmaNovaOpcao()
                    .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                    .ComDescricao("Não")
                    .ComQuantidadeVoto(1)
                    .ComResultadoVotacao(EResultadoVotacao.Empate)
                    .ComReuniaoVotacaoOpcaoID(2)
                    .Criar())
                .AdicionarOpcao(ReuniaoVotacaoOpcaoBuilder
                    .CriarUmaNovaOpcao()
                    .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                    .ComDescricao("Talvez")
                    .ComResultadoVotacao(EResultadoVotacao.Rejeitado)
                    .ComReuniaoVotacaoOpcaoID(3)
                    .Criar())

                .Criar();

            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComQuantidadeQuorum(2)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participante2)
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