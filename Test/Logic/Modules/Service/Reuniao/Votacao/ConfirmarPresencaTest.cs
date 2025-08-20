namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Autenticacao.Usuario;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Reuniao.Agenda;
    using Test.Logic.Builders.Reuniao.Pauta;

    partial class ReuniaoServiceTest
    {
        private readonly string senha = "1235";
        private readonly Guid codigo = Guid.NewGuid();

        [Test]
        public void Ao_Confirmar_Presenca_E_Nao_Encontrar_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Presenca_E_A_Situacao_Da_Reuniao_Nao_For_AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaConfirmar();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.INICIADA;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Presenca_E_Usuario_Logado_Nao_For_Participante_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaConfirmar());

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, new UsuarioLogado { UsuarioID = -5 });

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Presenca_E_O_Participante_Nao_Estiver_Com_Situacao_Ativo_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();
            reuniaoBD.Participantes.First().SituacaoValorID = ESituacaoReuniaoParticipante.CANCELADO;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Presenca_E_O_Participante_Nao_Estiver_Apto_A_Votar_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();
            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Plenario_E_O_Participante_Preside_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();
            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Preside;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Diretoria_E_O_Participante_Preside_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaConfirmar();
            
            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Preside;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Confirmar_Presenca_E_O_Participante_Ja_Confirmou_Retornar_Quebra_De_Regra()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();
            reuniaoBD.Participantes.First().DataConfirmacaoPresenca = DateTime.Now;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Confirmar_Presenca_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }

        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Diretoria_Acao_For_Vota_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {          

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Vota;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Diretoria;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }

        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Plenario_Acao_For_Vota_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Vota;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Plenária;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }

        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Camara_Acao_For_Vota_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Vota;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Câmara_especializada;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }

        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Camara_Acao_For_Preside_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Preside;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Câmara_especializada;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }


        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Comissao_E_Acao_For_Vota_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Vota;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Comissão;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }

        [Test]
        public void Ao_Confirmar_Presenca_Cuja_Finalidade_For_Comissao_E_Acao_For_Preside_A_Situacao_Do_Quorum_Deve_Ser_Presente()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Preside;
            reuniaoBD.Participantes.First().Reuniao.Pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Comissão;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.PRESENTE, reuniao.Participantes.First().SituacaoQuorumValorID);
        }





        [Test]
        public void Ao_Confirmar_Presenca_A_Data_Da_Confirmacao_Deve_Ser_A_Atual()
        {

            var reuniaoBD = ReuniaoValidaParaConfirmar();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            usuarioService.Setup(x => x.Autenticar(It.IsAny<string>(), It.IsAny<string>())).Returns(UsuarioBuilder.CriarUmNovoUsuario().Criar());

            var reuniao = _service.ConfirmarPresenca(codigo, senha, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(DateTime.Today, reuniao.Participantes.First().DataConfirmacaoPresenca.Value.Date);
        }

        private Reuniao ReuniaoValidaParaConfirmar()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM)
                .ComCodigo(codigo)
                .ComPauta(ReuniaoPautaBuilder
                            .CriarUmaNovaPauta()
                            .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                            .ComAgendaReuniao(AgendaReuniaoBuilder
                                                .CriarUmaNovaAgendaReuniao()
                                                .ComFinalidadeValorID(EFinalidadeReuniao.Plenária)
                                                .Criar())
                            .Criar())
                .Criar();

            var participanete = ReuniaoParticipanteBuilder
                  .CriarUmNovoParticipanteReuniao()
                  .SendoEfetivo()
                  .ComAcao(EAcaoParticipanteReuniao.Vota)
                  .ComCodigo(Guid.NewGuid())
                  .ComUsuarioID(_usuarioLogado.UsuarioID)
                  .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                  .ComReuniao(reuniao)
                  .Criar();

            reuniao.Participantes.Add(participanete);

            return reuniao;
        }
    }
}
