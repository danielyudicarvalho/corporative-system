namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Pauta;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Reuniao.Agenda;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_Nao_Localizar_A_Agenda_Informada_Retornar_Quebra_De_Regra()
        {
            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_A_Agenda_Informada_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var agenda = AgendaValida();
            agenda.SituacaoValorID = ESituacaoAgendaReuniao.CANCELADA;

            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_A_Agenda_Informada_Ja_Possuir_Pauta_Ativa_Retornar_Quebra_De_Regra()
        {
            var agenda = AgendaValida();
            agenda.Pautas.Add(ReuniaoPautaBuilder.CriarUmaNovaPauta().ComSituacao(ESituacaoReuniaoPauta.ATIVA).Criar());

            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_A_Agenda_Informada_Ja_Iniciou_Retornar_Quebra_De_Regra()
        {
            var agenda = AgendaValida();
            agenda.DataHoraInicio = DateTime.Today.AddDays(-1);

            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_A_Agenda_Informada_Nao_Possuir_TipoReuniaoValorID_Retornar_Quebra_De_Regra()
        {
            var agenda = AgendaValida();
            agenda.TipoReuniaoValorID = null;

            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_A_Agenda_Informada_Nao_For_Possuir_Configuradoes_Para_Finalidade_Da_Agenda_Retornar_Quebra_De_Regra()
        {
            var agenda = AgendaValida();
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(new List<ReuniaoConfiguradorPauta>().AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_A_Agenda_Informada_A_Finalidade_Nao_Permitir_Gerar_Retornar_Quebra_De_Regra()
        {
            var agenda = AgendaValida();
            agenda.FinalidadeValorID = EFinalidadeReuniao.Gerentes;
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(ConfiguracoesPauta().AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_O_Configurador_Possuir_Mais_De_Um_Item_Ativo_Com_A_Mesma_Descricao_Retornar_Quebra_De_Regra()
        {
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());
            var configuracoes = ConfiguracoesPauta();
            configuracoes.Last(c => !c.ReuniaoConfiguradorPautaPaiID.HasValue).Descricao = configuracoes.First(c => !c.ReuniaoConfiguradorPautaPaiID.HasValue).Descricao;
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(configuracoes.AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_Tentar_Informar_O_Mesmo_Configurador_Mais_De_Uma_Vez_Retornar_Quebra_De_Regra()
        {
            var configuracoes = ConfiguracoesPauta();
            configuracoes.Last().ReuniaoConfiguradorPautaID = configuracoes.First().ReuniaoConfiguradorPautaID;
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(configuracoes.AsQueryable());
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_Configurador_Possuir_Uma_Sequencia_Menor_Que_Um_Retornar_Quebra_De_Regra()
        {
            var configuracoes = ConfiguracoesPauta();
            configuracoes.Last().Sequencia = 0;
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(configuracoes.AsQueryable());
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_Configurador_Nao_Possuir_Descricao_Retornar_Quebra_De_Regra()
        {
            var configuracoes = ConfiguracoesPauta();
            configuracoes.Last().Descricao = null;
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(configuracoes.AsQueryable());
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_E_Configurador_Possuir_Sequencia_Repetida_Para_O_Mesmo_Nivel_Retornar_Quebra_De_Regra()
        {
            var configuracoes = ConfiguracoesPauta();
            configuracoes.Last(c => c.ConfiguradorPai == null).Sequencia = 1;
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(configuracoes.AsQueryable());
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_Que_Satisfaca_Todas_Regras_De_Negocio_Retornar_Sucesso()
        {
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(ConfiguracoesPauta().AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_A_Mesma_Deve_Possuir_A_Mesma_Quantidade_De_Itens_Ativos_Do_Configurador()
        {
            var configuracoes = ConfiguracoesPauta();
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(configuracoes.AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(configuracoes.Count, pauta.ItensAtivos.Count());
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_O_Resumo_E_A_Ordem_Deve_Corresponder_Ao_Configurador()
        {
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(ConfiguracoesPauta().AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.Itens.All(i => i.Ordem == i.Configurador.Sequencia && i.Resumo == i.Configurador.Descricao));
            Assert.AreEqual(DateTime.Today, pauta.ItensAtivos.First().DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First().UsuarioCadastroID);
            Assert.AreEqual(ESituacaoReuniaoPautaItem.ATIVO, pauta.ItensAtivos.First().SituacaoValorID);
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_A_Ordem_Completa_Do_Subitem_Deve_Ser_A_Ordem_Do_Seus_Pais_Concatenada_Com_A_Sua_Ordem()
        {
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AgendaValida());
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(ConfiguracoesPauta().AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.Where(i => i.ItemPai != null).All(i => i.OrdemCompleta == $"{i.ItemPai.Ordem}.{i.Ordem}"));
        }

        [Test]
        public void Ao_Inserir_Uma_Nova_Pauta_A_Agenda_Deve_Corresponder_A_Informada()
        {
            var agenda = AgendaValida();
            _agendaReuniaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(agenda);
            _configuradorPautaRepository.Setup(x => x.ObterPaisAtivosPorFinalidade(It.IsAny<EFinalidadeReuniao>())).Returns(ConfiguracoesPauta().AsQueryable());

            var pauta = _service.Inserir(1, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(agenda, pauta.Agenda);
            Assert.AreEqual(DateTime.Today, pauta.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.UsuarioCadastroID);
            Assert.AreEqual(ESituacaoReuniaoPauta.ATIVA, pauta.SituacaoValorID);
        }

        private List<ReuniaoConfiguradorPauta> ConfiguracoesPauta()
        {
            var configuracoes = new List<ReuniaoConfiguradorPauta>();
            var configurador1 = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .ComDescricao("Configurador Teste Um")
                .ComReuniaoConfiguradorPautaID(1)
                .ComSequencia(1)
                .Criar();
            var configuradorFilho1 = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .ComDescricao("Configurador Filho Teste Um")
                .ComReuniaoConfiguradorPautaID(10)
                .ComSequencia(1)
                .ComConfiguradorPai(configurador1)
                .Criar();

            configuracoes.Add(configurador1);
            configuracoes.Add(configuradorFilho1);
            configurador1.ItensFilhos.Add(configuradorFilho1);

            var configurador2 = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .ComDescricao("Configurador Teste Dois")
                .ComReuniaoConfiguradorPautaID(2)
                .ComSequencia(2)
                .Criar();
            var configuradorFilho2 = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .ComDescricao("Configurador Filho Teste Dois")
                .ComReuniaoConfiguradorPautaID(20)
                .ComSequencia(1)
                .ComConfiguradorPai(configurador2)
                .Criar();
            configurador2.ItensFilhos.Add(configuradorFilho2);

            configuracoes.Add(configurador2);
            configuracoes.Add(configuradorFilho2);
            return configuracoes;
        }
        private AgendaReuniao AgendaValida()
        {
            return AgendaReuniaoBuilder.CriarUmaNovaAgendaReuniao()
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComAgendaReuniaoID(5)
                .ComFinalidadeValorID(EFinalidadeReuniao.Câmara_especializada)
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                .ComDataHoraInicio(DateTime.Today.AddDays(1))
                .ComDataHoraPrevisaoFim(DateTime.Today.AddDays(2))
                .Criar();
        }
    }
}