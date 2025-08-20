namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Convocacao;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Administracao;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_A_Pauta_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_A_Pauta_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_A_Pauta_Não_Possua_Convocação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.ConvocacaoValida = null;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_A_Pauta_Não_Possua_Convocação_Válida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.ConvocacaoValida.SituacaoValorID = ESituacaoReuniaoConvocacao.CANCELADA;
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_A_Data_De_Início_Da_Agenda_Não_Seja_A_Data_Corrente_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            pauta.Agenda.DataHoraInicio = Today.AddDays(1);
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_A_Pauta_Possua_Reunião_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            var reuniaoIniciada = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            pauta.ReuniaoValida = reuniaoIniciada;
            pauta.ReuniaoValidaID = reuniaoIniciada.ReuniaoID;
            pauta.Reunioes.Add(reuniaoIniciada);
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(pauta.ReuniaoPautaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_Exista_Outra_Reunião_Para_A_Mesma_Finalidade_Com_Situação_Diferente_De_Cancelada_Ou_Encerrada_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(true);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Realizada_A_Pauta_Deve_Possuir_Reunião_Válida()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, reuniao.Pauta.ReuniaoValida);
        }

        [Test]
        public void Dado_Iniciar_Reunião_Realizada_A_Situação_Da_Reunião_Deve_Ser_Iniciada()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniao.INICIADA, reuniao.SituacaoValorID);
            Assert.True(reuniao.Situacoes.Any(s => s.SituacaoValorID == ESituacaoReuniao.INICIADA));
        }

        [Test]
        public void Dado_Iniciar_Reunião_Realizada_A_Reunião_Deve_Possuir_Participantes()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Realizada_A_Reunião_Deve_Possuir_Itens()
        {
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaIniciarReuniaoCamaraEspecializada());
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.Any());
        }

        [Test]
        public void Dado_Iniciar_Reunião_Realizada_Os_Itens_Ativos_Devem_Ser_Copiados_Para_Os_Itens_Da_Reunião()
        {
            var pauta = PautaValidaParaIniciarReuniaoCamaraEspecializada();
            _reuniaoPautaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);
            _repository.Setup(_ => _.ExisteReuniaoNaoCanceladaNaoEncerrada(It.IsAny<EFinalidadeReuniao>(), It.IsAny<int?>())).Returns(false);

            var reuniao = _service.IniciarReuniao(1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(pauta.ItensAtivos.Count(), reuniao.Itens.Count);
            Assert.True(pauta.ItensAtivos.All(i => reuniao.Itens.Any(item => item.ItemPauta == i && item.AcaoValorID == i.AcaoValorID && item.Nivel == i.Nivel && item.Ordem == i.Ordem && item.OrdemCompleta == i.OrdemCompleta && item.ProcessoAdmDocumentoID == i.ProcessoAdmDocumentoID && item.ProcessoAdministrativoID == i.ProcessoAdministrativoID && item.ProcessoAIJulgamentoID == i.ProcessoAIJulgamentoID && item.ProcessoAtendimentoID == i.ProcessoAtendimentoID && item.Resumo == i.Resumo && item.TipoProcessoValorID == i.TipoProcessoValorID && item.Historicos.Any(h => h.Ordem == item.Ordem && h.Resumo == item.Resumo && h.AcaoValorID == item.AcaoValorID))));
        }

        private ReuniaoPauta PautaValidaParaIniciarReuniao(EFinalidadeReuniao finalidade, EArea area)
        {
            var agenda = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComDataHoraInicio(Now.AddHours(-1))
                .ComFinalidadeValorID(finalidade)
                .ComArea(AreaBuilder
                    .CriarUmaNovaArea()
                    .ComDescricao(area.Descricao())
                    .ComAreaID(area.ToInt32())  
                    .Criar())
                .ComDataHoraPrevisaoFim(Now.AddHours(2))
                .Criar();
            var convocacaoPessoaFisica = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComPessoaFisicaID(_usuarioLogado.PessoaID)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComEmail("email_@gmail.com")
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .ComId(Guid.NewGuid())
                .Criar();
            var convocacaoExterno = ReuniaoConvocadoBuilder
                .CriarUmNovoConvocado()
                .ComSituacao(ESituacaoReuniaoConvocado.ATIVO)
                .ComEmail("email_@gmail.com")
                .ComId(Guid.NewGuid())
                .Criar();
            var convocacao = ReuniaoConvocacaoBuilder
                .CriarUmaNovaConvocacao()
                .ComSituacao(ESituacaoReuniaoConvocacao.ATIVA)
                .ComTexto("Texto da Convocação")
                .AdicionarConvocado(convocacaoPessoaFisica)
                .AdicionarConvocado(convocacaoExterno)
                .Criar();
            var item1 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(1)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(1)
                .ComOrdemCompleta("1")
                .ComNivel(1)
                .ComResumo("Resumo")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var item2 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(2)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(2)
                .ComOrdemCompleta("2")
                .ComNivel(1)
                .ComResumo("Resumo")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem1 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(10)
                .ComReuniaoPautaItemPaiID(3)
                .ComOrdem(1)
                .ComOrdemCompleta("3.1")
                .ComNivel(2)
                .ComResumo("Resumo")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem2 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(3)
                .ComReuniaoPautaItemPaiID(3)
                .ComOrdem(2)
                .ComOrdemCompleta("3.2")
                .ComNivel(2)
                .ComResumo("Resumo")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem3 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(30)
                .ComReuniaoPautaItemPaiID(3)
                .ComOrdem(3)
                .ComOrdemCompleta("3.3")
                .ComNivel(2)
                .ComResumo("Resumo")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var item3 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(3)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(3)
                .ComOrdemCompleta("3")
                .ComNivel(1)
                .ComResumo("Resumo")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .AdicionarItemFilho(subItem1)
                .AdicionarItemFilho(subItem2)
                .AdicionarItemFilho(subItem3)
                .Criar();
            subItem1.ItemPai = item3;
            subItem1.ReuniaoPautaItemPaiID = item3.ReuniaoPautaItemID;
            subItem2.ItemPai = item3;
            subItem2.ReuniaoPautaItemPaiID = item3.ReuniaoPautaItemID;
            subItem3.ItemPai = item3;
            subItem3.ReuniaoPautaItemPaiID = item3.ReuniaoPautaItemID;
            return ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComReuniaoPautaID(10)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .ComAgendaReuniao(agenda)
                .ComConvocacaoValida(convocacao)
                .AdicionarItem(item1)
                .AdicionarItem(item2)
                .AdicionarItem(item3)
                .AdicionarItem(subItem1)
                .AdicionarItem(subItem2)
                .AdicionarItem(subItem3)
                .Criar();
        }
    }
}