namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_A_Mesma_Não_Esteja_Com_A_Situação_EM_ANDAMENTO_Ou_AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEncerramento();
            reuniao.SituacaoValorID = ESituacaoReuniao.INICIADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Encerrar(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_A_Mesma_Possua_Votacao_Com_A_Situacao_Aguardando_Votacao_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEncerramento();
            reuniao.Votacoes.Add(ReuniaoVotacaoBuilder.CriarUmaNovaVotacao().ComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO).Criar());
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Encerrar(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_A_Mesma_Possua_Votacao_Com_A_Situacao_EM_VOTAÇÃO_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEncerramento();
            reuniao.Votacoes.Add(ReuniaoVotacaoBuilder.CriarUmaNovaVotacao().ComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO).Criar());
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Encerrar(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerramento());

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_A_Mesma_Possua_Votacao_Com_A_Situacao_CANCELADA_Retornar_Sucesso()
        {
            var reuniao = ReuniaoValidaParaEncerramento();
            reuniao.Votacoes.Add(ReuniaoVotacaoBuilder.CriarUmaNovaVotacao().ComSituacao(ESituacaoReuniaoVotacao.CANCELADA).Criar());
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Encerrar(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Em_Que_A_Mesma_Possua_Votacao_Com_A_Situacao_ENCERRADA_Retornar_Sucesso()
        {
            var reuniao = ReuniaoValidaParaEncerramento();
            reuniao.Votacoes.Add(ReuniaoVotacaoBuilder.CriarUmaNovaVotacao().ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Criar());
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.Encerrar(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Realizada_A_Situação_Da_Mesma_Deve_Ser_ENCERRADA()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerramento());

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniao.ENCERRADA, reuniao.SituacaoValorID);
            Assert.True(reuniao.Situacoes.Any(s => s.SituacaoValorID == ESituacaoReuniao.ENCERRADA));
        }


        [Test]
        public void Ao_Encerrar_Reuinão_O_Campo_TotalDeVotacoesValidas_Deve_Corresponder_A_Quantidade_De_Votacoes_Encerradas()
        {
            var reuniaoBD = ReuniaoValidaParaEncerramento();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniaoBD.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA).Count(), reuniao.TotalDeVotacoesValidas);
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Quando_O_Participante_Confirmou_Sua_Presenca_A_DataListaPresenca_Deve_Ser_Igual_A_Da_Confirmacao()
        {
            var reuniaoBD = ReuniaoValidaParaEncerramento();
            reuniaoBD.ParticipantesAtivos.First().DataConfirmacaoPresenca = Now;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniaoBD.ParticipantesAtivos.First().DataConfirmacaoPresenca, reuniao.ParticipantesAtivos.First().DataListaPresenca);
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Quando_O_Participante_Nao_Confirmou_Sua_Presenca_Mas_Participou_Da_Votacao_A_DataListaPresenca_Deve_Ser_Igual_A_Data_Do_Primeiro_Voto()
        {
            var reuniaoBD = ReuniaoValidaParaEncerramento();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniaoBD.ParticipantesAtivos.First().VotacoesEncerradas.First().DataVoto, reuniao.ParticipantesAtivos.First().DataListaPresenca);
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Quando_O_Participante_Nao_Confirmou_Sua_Presenca_Mas_Presidiu_Alguma_Votacao_A_DataListaPresenca_Deve_Ser_Igual_A_Data_De_Cadastro_Da_Sua_Participacao()
        {
            var reuniaoBD = ReuniaoValidaParaEncerramento();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniaoBD.ParticipantesAtivos.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside).VotacoesEncerradas.First().DataCadastro, reuniao.ParticipantesAtivos.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside).DataListaPresenca);
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Quando_O_Participante_Presidiu_A_Votacao_A_QuantidadeDeParticipacoesVotacoesValidas_Deve_Ser_Total_De_Votacoes_Que_Presidiu()
        {
            var reuniaoBD = ReuniaoValidaParaEncerramento();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniaoBD.ParticipantesAtivos.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside).VotacoesEncerradas.Count(), reuniao.ParticipantesAtivos.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Preside).QuantidadeDeParticipacoesVotacoesValidas);
        }

        [Test]
        public void Ao_Encerrar_Reuinão_Quando_O_Participante_Que_Vota_A_QuantidadeDeParticipacoesVotacoesValidas_Deve_Ser_Total_De_Votacoes_Que_Presidiu()
        {
            var reuniaoBD = ReuniaoValidaParaEncerramento();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniaoBD.ParticipantesAtivos.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota).VotacoesEncerradas.Count(), reuniao.ParticipantesAtivos.First(x => x.AcaoValorID == EAcaoParticipanteReuniao.Vota).QuantidadeDeParticipacoesVotacoesValidas);
        }



        [Test]
        public void Ao_Encerrar_Reuinão_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerramento());

            var reuniao = _service.Encerrar(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.DataAtualizacao.HasValue);
            Assert.True(reuniao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaEncerramento()
        {

            var participante = ReuniaoParticipanteBuilder.CriarUmNovoParticipanteReuniao()
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .Criar();

            var preside = ReuniaoParticipanteBuilder.CriarUmNovoParticipanteReuniao()
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .Criar();


            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .AdicionarParticipante(participante)
                .AdicionarParticipante(preside)
                .Criar();


            var votacao1 = ReuniaoVotacaoBuilder
                .CriarUmaNovaVotacao()
                .ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Criar();

            var participanteVotacao = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                .ComDataVoto(Now.AddHours(-1))
                .ComParticipante(participante)
                .ComVotacao(votacao1)
                .Criar();


            var participantePreside = ReuniaoVotacaoParticipanteBuilder
                .CriarUmNovoParticipanteVotacao()
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                .ComParticipante(preside)
                .ComDataCadastro()
                .ComVotacao(votacao1)
                .Criar();



            votacao1.ParticipantesVotacao.Add(participanteVotacao);

            var votacao2 = ReuniaoVotacaoBuilder
               .CriarUmaNovaVotacao()
               .ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
               .AdicionarParticipante(ReuniaoVotacaoParticipanteBuilder
                   .CriarUmNovoParticipanteVotacao()
                   .ComSituacao(ESituacaoReuniaoVotacaoParticipante.VOTOU)
                   .ComDataVoto(Now.AddHours(-1))
                   .Criar())
               .AdicionarParticipante(participantePreside)
               .Criar();

            participante.Reuniao = reuniao;
            preside.Reuniao = reuniao;
            participante.Votacoes.Add(participanteVotacao);
            preside.Votacoes.Add(participantePreside);
            reuniao.Votacoes.Add(votacao1);
            reuniao.Votacoes.Add(votacao2);

            return reuniao;
        }
    }
}