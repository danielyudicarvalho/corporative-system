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
    using Test.Logic.Builders.Reuniao.Agenda;
    using Test.Logic.Builders.Reuniao.Pauta;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Iniciar_Votação_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_A_Reunião_Não_Possua_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.Clear();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_A_Reunião_Não_Possua_Votação_Com_A_Situação_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.First().SituacaoValorID = ESituacaoReuniaoVotacao.CANCELADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_A_Reunião_Possua_Votação_Com_A_Situação_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.First().SituacaoValorID = ESituacaoReuniaoVotacao.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_O_Tipo_Da_Votação_Seja_Maioria_Simples_E_A_Quantidade_De_Participantes_Da_Votação_Seja_Menor_Que_A_Quantidade_De_Quórum_Da_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.First().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            reuniao.ParticipantesAtivos.ToList().ForEach(participante => participante.AcaoValorID = EAcaoParticipanteReuniao.Não_Vota);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_O_Tipo_Da_Votação_Seja_Secreta_E_A_Quantidade_De_Participantes_Da_Votação_Seja_Menor_Que_A_Quantidade_De_Quórum_Da_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.First().TipoVotacaoValorID = ETipoVotacaoReuniao.Secreta;
            reuniao.ParticipantesAtivos.ToList().ForEach(participante => participante.AcaoValorID = EAcaoParticipanteReuniao.Não_Vota);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_O_Tipo_Da_Votação_Seja_Dois_Terços_E_A_Quantidade_De_Participantes_Da_Votação_Seja_Menor_Que_Dois_Terços_Dos_Participantes_Da_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.First().TipoVotacaoValorID = ETipoVotacaoReuniao.Secreta;
            reuniao.ParticipantesAtivos.ToList().ForEach(participante => participante.AcaoValorID = EAcaoParticipanteReuniao.Não_Vota);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_O_Tipo_Da_Votação_Seja_Por_Opçao_E_A_Votação_Não_Possua_Ao_Menos_Duas_Opções_Ativas_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.First().TipoVotacaoValorID = ETipoVotacaoReuniao.Por_Opção;
            var opcao = ReuniaoVotacaoOpcaoBuilder
                .CriarUmaNovaOpcao()
                .ComDescricao("Opção")
                .ComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA)
                .Criar();
            reuniao.Votacoes.First().Opcoes.Add(opcao);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_A_Situação_Da_Votação_Deve_Ser_Em_Votação()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacao.EM_VOTAÇÃO, reuniao.Votacoes.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_A_Data_De_Início_Da_Votação_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().DataInicio.HasValue);
            Assert.AreEqual(Today, reuniao.Votacoes.Last().DataInicio.Value.Date);
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_Os_Campos_De_Atualização_Da_Votação_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().DataAtualizacao.HasValue);
            Assert.True(reuniao.Votacoes.Last().UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.Votacoes.Last().DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Votacoes.Last().UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_A_Qtd_De_Participantes_Da_Votação_Deve_Ser_A_Qtd_De_Participantes_Ativos_Aptos_A_Votar_Da_Reunião_Mais_O_Presidente()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            var qtdParticipantes = reuniao.ParticipantesAtivos.Count(p => p.AcaoValorID == EAcaoParticipanteReuniao.Vota) + reuniao.ParticipantesAtivos.Count(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(qtdParticipantes, reuniao.Votacoes.Last().ParticipantesVotacao.Count);
            Assert.AreEqual(reuniao.Votacoes.Last().ParticipantesVotacao.Count(p => p.AcaoValorID == EAcaoParticipanteReuniao.Vota), reuniao.Votacoes.Last().QtdParticipantes);
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_De_Uma_Votação_Com_O_Tipo_Maioria_Simples_A_Qtd_Quórum_Da_Votação_Deve_Ser_A_Qtd_Quórum_Da_Reunião()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.QuantidadeQuorum, reuniao.Votacoes.Last().QtdQuorum);
        }

        [Test]
        public void Ao_Iniciar_Votação_Cuja_Finalidade_For_Plenária_Com_O_Tipo_Maioria_Simples_A_Qtd_Quórum_Da_Votação_Deve_Ser_A_Qtd_Quórum_Da_Reunião()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao(EFinalidadeReuniao.Plenária);
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.QuantidadeQuorum, reuniao.Votacoes.Last().QtdQuorum);
        }

        [Test]
        public void Ao_Iniciar_Votação_Cuja_Finalidade_For_Diretoria_Com_O_Tipo_Maioria_Simples_A_Qtd_Quórum_Da_Votação_Deve_Ser_A_Qtd_Quórum_Da_Reunião()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao(EFinalidadeReuniao.Diretoria);
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.QuantidadeQuorum, reuniao.Votacoes.Last().QtdQuorum);
        }


        [Test]
        public void Ao_Iniciar_Votação_Cuja_Finalidade_For_Camara_Especializada_Com_O_Tipo_Maioria_Simples_A_Qtd_Quórum_Da_Votação_Deve_Ser_A_Qtd_Quórum_Da_Reunião_Menos_Um()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao(EFinalidadeReuniao.Câmara_especializada);            
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.QuantidadeQuorum - 1, reuniao.Votacoes.Last().QtdQuorum);
        }

        [Test]
        public void Ao_Iniciar_Votação_Cuja_Finalidade_For_Comissão_Com_O_Tipo_Maioria_Simples_A_Qtd_Quórum_Da_Votação_Deve_Ser_A_Qtd_Quórum_Da_Reunião_Menos_Um()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao(EFinalidadeReuniao.Comissão);
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Maioria_Simples;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.QuantidadeQuorum - 1, reuniao.Votacoes.Last().QtdQuorum);
        }



        [Test]
        public void Dado_Iniciar_Votação_Realizada_De_Uma_Votação_Com_O_Tipo_Secreta_A_Qtd_Quórum_Da_Votação_Deve_Ser_A_Qtd_Quórum_Da_Reunião()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.Secreta;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.QuantidadeQuorum, reuniao.Votacoes.Last().QtdQuorum);
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_De_Uma_Votação_Com_O_Tipo_Dois_Terços_A_Qtd_Quórum_Da_Votação_Deve_Ser_Dois_Terços_Do_Total_De_Participantes_Ativos_Efetivos_Que_Não_Presida_A_Reunião()
        {
            var reuniao = ReuniaoValidaParaIniciarVotacao();
            reuniao.Votacoes.Last().TipoVotacaoValorID = ETipoVotacaoReuniao.______________2__3;
            var qtdQuorum = reuniao.ParticipantesAtivos.Count(p => p.EhEfetivo && p.AcaoValorID != EAcaoParticipanteReuniao.Preside) / 3 * 2;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVotacao(reuniao.Codigo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(qtdQuorum, reuniao.Votacoes.Last().QtdQuorum);
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_A_Situação_Dos_Participantes_Da_Votação_Deve_Ser_Ativo()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().ParticipantesVotacao.All(p => p.SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.ATIVO));
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_A_Situação_Dos_Itens_Ativos_Da_Votação_Deve_Ser_Em_Votação()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().ItensVotacaoAtivos.All(p => p.Item.SituacaoValorID == ESituacaoReuniaoItem.EM_VOTAÇÃO));
        }

        [Test]
        public void Dado_Iniciar_Votação_Realizada_Em_Que_A_Votação_Possua_Itens_Cancelados_A_Situação_Dos_Mesmos_Não_Devem_Ser_Alterados()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVotacao());

            var reuniao = _service.IniciarVotacao(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last().ItensVotacao.Any(p => p.SituacaoValorID == ESituacaoReuniaoVotacaoItem.CANCELADO && p.Item.SituacaoValorID == ESituacaoReuniaoItem.ATIVO));
        }

        private Reuniao ReuniaoValidaParaIniciarVotacao(EFinalidadeReuniao finalidade = EFinalidadeReuniao.Plenária)
        {
            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(10)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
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
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            var item2 = ReuniaoItemBuilder
               .CriarUmNovoItem()
               .ComReuniaoItemID(20)
               .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
               .Criar();
            var itemVotacao = ReuniaoVotacaoItemBuilder
                .CriarUmNovoItemVotacao()
                .ComReuniaoVotacaoItemID(10)
                .ComItem(item)
                .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                .Criar();
            var itemVotacao2 = ReuniaoVotacaoItemBuilder
                .CriarUmNovoItemVotacao()
                .ComReuniaoVotacaoItemID(10)
                .ComItem(item2)
                .ComSituacao(ESituacaoReuniaoVotacaoItem.CANCELADO)
                .Criar();
            var votacao = ReuniaoVotacaoBuilder
                .CriarUmaNovaVotacao()
                .ComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO)
                .ComTipoVotacao(ETipoVotacaoReuniao.Maioria_Simples)
                .AdicionarItem(itemVotacao)
                .AdicionarItem(itemVotacao2)
                .Criar();

            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComPauta(ReuniaoPautaBuilder
                            .CriarUmaNovaPauta()
                            .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                            .ComReuniaoPautaID(85)
                            .ComAgendaReuniao(AgendaReuniaoBuilder
                                                .CriarUmaNovaAgendaReuniao()
                                                .ComFinalidadeValorID(finalidade)
                                                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                                                .ComAgendaReuniaoID(85)
                                                .Criar())
                            .Criar())
                .ComQuantidadeQuorum(2)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participanteSuplente1)
                .AdicionarParticipante(participante2)
                .AdicionarParticipante(participanteSuplente2)
                .AdicionarParticipante(participante3)
                .AdicionarParticipante(participantePresidente)
                .AdicionarItem(item)
                .AdicionarItem(item2)
                .AdicionarVotacao(votacao)
                .Criar();

            votacao.Reuniao = reuniao;
            return reuniao;
        }
    }
}