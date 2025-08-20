namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Em_Que_A_Diária_Seja_Para_Evento_E_A_Data_De_Início_Do_Evento_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataFimEvento(Today.AddHours(5))
                .ComValorEvento(80)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Em_Que_A_Diária_Seja_Para_Evento_E_A_Data_Final_Do_Evento_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataInicioEvento(Today)
                .ComValorEvento(80)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Em_Que_A_Diária_Seja_Para_Evento_E_A_Data_Final_Do_Evento_Seja_Anterior_A_Data_De_Início_do_Evento_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataInicioEvento(Today)
                .ComDataFimEvento(Today.AddDays(-1))
                .ComValorEvento(80)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Em_Que_O_Beneficiário_Seja_Conselheiro_E_Possua_Débito_De_Anuidade_E_A_Diária_Seja_Para_Evento_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            (solicitacao.PessoaFisica as ProfissionalSistema).AnuidadesProfissional.Clear();
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .ComDataInicioEvento(Today)
                .ComDataFimEvento(Today.AddHours(5))
                .ComValorEvento(100)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Em_Que_O_Beneficiário_Seja_Conselheiro_E_Possua_Processo_De_Auto_De_Infração_Com_Situação_Aguardando_Relato_Com_Mais_De_60_Dias_E_A_Diária_Seja_Para_Evento_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            var processo = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComProcessoAutoInfracaoID(150)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(10)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAutoInfracao(processo)
                .Criar();
            processo.ProcessoAIJulgamentoValido = julgamento;
            processo.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var relator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComProcessoAIJulgamentoRelatorID(100)
                .ComDataCadastro(Today.AddDays(-61))
                .ComRelatorPessoaID(solicitacao.PessoaFisicaID)
                .ComJulgamento(julgamento)
                .Criar();
            julgamento.ProcessoAIJulgamentoRelatorID = relator.ProcessoAIJulgamentoRelatorID;
            (solicitacao.PessoaFisica as ProfissionalSistema).JulgamentosRelatores.Add(relator);
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .ComDataInicioEvento(Today)
                .ComDataFimEvento(Today.AddHours(5))
                .ComValorEvento(100)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Em_Que_O_Beneficiário_Seja_Conselheiro_E_Possua_Processo_De_Auto_De_Infração_Com_Situação_Aguardando_Relato_Com_Menos_De_60_Dias_E_A_Diária_Seja_Para_Evento_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            var processo = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComProcessoAutoInfracaoID(150)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(10)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAutoInfracao(processo)
                .Criar();
            processo.ProcessoAIJulgamentoValido = julgamento;
            processo.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var relator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComProcessoAIJulgamentoRelatorID(100)
                .ComDataCadastro(Today.AddDays(-60))
                .ComRelatorPessoaID(solicitacao.PessoaFisicaID)
                .ComJulgamento(julgamento)
                .Criar();
            julgamento.ProcessoAIJulgamentoRelatorID = relator.ProcessoAIJulgamentoRelatorID;
            (solicitacao.PessoaFisica as ProfissionalSistema).JulgamentosRelatores.Add(relator);
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .ComDataInicioEvento(Today)
                .ComDataFimEvento(Today.AddHours(5))
                .ComValorEvento(100)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Realizada_Em_Que_A_Diária_Seja_Para_Evento_O_Campo_DataInicioEvento_Deve_Estar_Preenchido()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataInicioEvento(Now)
                .ComDataFimEvento(Now.AddHours(5))
                .ComValorEvento(80)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.DataInicioEvento, solicitacao.DataInicioEvento);
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Realizada_Em_Que_A_Diária_Seja_Para_Evento_O_Campo_DataFimEvento_Deve_Estar_Preenchido()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataInicioEvento(Now)
                .ComDataFimEvento(Now.AddHours(5))
                .ComValorEvento(50)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.DataFimEvento, solicitacao.DataFimEvento);
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Realizada_Em_Que_A_Diária_Seja_Para_Evento_O_Campo_ValorEvento_Deve_Estar_Preenchido()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDataInicioEvento(Now)
                .ComDataFimEvento(Now.AddHours(5))
                .ComValorEvento(100)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.ValorEvento, solicitacao.ValorEvento);
        }

        [Test]
        public void Dado_Informar_Tipo_Da_Participação_Realizada_Em_Que_A_Diária_Seja_Para_Evento_A_Diária_Deve_Possuir_Último_Histórico_Do_Passo_2()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                 .CriarUmaNovaDiariaSolicitacao()
                 .ComDataInicioEvento(Now)
                 .ComDataFimEvento(Now.AddHours(5))
                 .ComValorEvento(0)
                 .ComValorEventoPagoCrea(true)
                 .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacao);

            solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação
                && h.DataInicioEvento == solicitacaoTela.DataInicioEvento
                && h.DataFimEvento == solicitacaoTela.DataFimEvento
                && h.ValorEvento == solicitacaoTela.ValorEvento
                && h.ValorEventoPagoCrea == solicitacaoTela.ValorEventoPagoCrea
                && h.AgendaReuniao == null
                && !h.AgendaReuniaoID.HasValue));
        }
    }
}