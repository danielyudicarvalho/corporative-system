namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Diaria.Solicitacao;
    using Builders.Reuniao.Agenda;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Reuniao.Agenda;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Ao_Informar_O_Passo_2_E_Não_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_2_E_A_Solicitacao_Não_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDB = ObterDiariaBD();
            solicitacaoDB.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoDB);

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_2_E_O_Estado_Valido_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_2_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_2_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Informar_O_Passo_2_O_Campo_Último_Passo_Deve_Ser_Passo_2()
        {
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Ao_Informar_O_Passo_2_Sessão_plenária_O_Campo_Agenda_Deve_Estar_Preenchido()
        {
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.AgendaReuniaoID.HasValue);
        }

        [Test]
        public void Ao_Informar_O_Passo_2_Comissões_O_Campo_Agenda_Deve_Estar_Preenchido()
        {
            var solicitacaoBD = ObterDiariaBD();
            solicitacaoBD.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.AgendaReuniaoID.HasValue);
        }

        [Test]
        public void Ao_Informar_O_Passo_2_Câmara_especializada_O_Campo_Agenda_Deve_Estar_Preenchido()
        {
            var solicitacaoBD = ObterDiariaBD();
            solicitacaoBD.TipoParticipacaoValorID = ETipoParticipacao.Câmara_especializada;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.AgendaReuniaoID.HasValue);
        }

        [Test]
        public void Ao_Informar_O_Passo_2_Diretoria_O_Campo_Agenda_Deve_Estar_Preenchido()
        {
            var solicitacaoBD = ObterDiariaBD();
            solicitacaoBD.TipoParticipacaoValorID = ETipoParticipacao.Diretoria;
            var solicitacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComAgendaReuniaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AgendaReuniao());

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.AgendaReuniaoID.HasValue);
        }

        [Test]
        public void Ao_Informar_O_Passo_2_Agenda_Reunião_Deve_Possuir_Último_Histórico_Do_Passo_2()
        {
            var solicitacaoBD = ObterDiariaBD();
            solicitacaoBD.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            var agendaReuniao = AgendaReuniao();
            var solicitacaoTela = DiariaSolicitacaoBuilder
                 .CriarUmaNovaDiariaSolicitacao()
                 .ComAgendaReuniaoID(agendaReuniao.AgendaReuniaoID)
                 .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _agendaReuniaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(agendaReuniao);

            var solicitacao = _service.InformarTipoParticipacao(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação
                && !h.DataInicioEvento.HasValue
                && !h.DataFimEvento.HasValue
                && !h.ValorEvento.HasValue
                && !h.ValorEventoPagoCrea.HasValue
                && h.AgendaReuniaoID == agendaReuniao.AgendaReuniaoID
                && h.AgendaReuniao == agendaReuniao));
        }

        [Test]
        public void Dado_Informar_Qualquer_Tipo_De_Participação_Em_Que_O_Beneficiário_Seja_Conselheiro_E_Possua_Débito_De_Anuidade_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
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
        public void Ao_Informar_O_Passo_2_Que_Satisfaca_Todas_Regras_Do_Negócio_Com_Qualquer_Tipo_De_Participação_Em_Que_O_Beneficiário_Seja_Conselheiro_E_Possua_Anuidade_Quitada_Retornar_Sucesso()
        {
            var solicitacao = ObterDiariaBD();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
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


        private DiariaSolicitacao ObterDiariaBD()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComCpfCnpj(_usuarioLogado.CPF)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComTipoParticipacao(ETipoParticipacao.Sessão_plenária)
                .ComDiariaSolicitacaoID(1)
                .ComSituacao(ESituacaoDiariaSolicitacao.PENDENTE)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(99)
                .ComPessoaFisica(profissionalSistema)
                .Criar();

        }
        private AgendaReuniao AgendaReuniao()
        {
            return AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(1)
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                .Criar();
        }
    }
}