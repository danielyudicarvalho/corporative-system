namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Em_Que_O_Beneficiário_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Em_Que_O_Beneficiário_Possua_Solicitação_Com_Bloqueio_Ativo_Por_Devolução_De_Valores_Ou_Por_Falta_De_Prestação_De_Contas_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(true);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Os_Campos_Da_Solicitação_De_Diária_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.TipoParticipacaoValorID, solicitacao.TipoParticipacaoValorID);
            Assert.AreEqual(solicitacaoTela.PessoaFisicaID, solicitacao.PessoaFisicaID);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Tipo_De_Participação_Seja_Alterado_Os_Campos_De_Evento_E_Reunião_Não_Devem_Estar_Preenchidos()
        {
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            solicitacao.DataInicioEvento = Now;
            solicitacao.DataFimEvento = Now;
            solicitacao.ValorEventoPagoCrea = true;
            solicitacao.ValorEvento = 100;
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacao.DataInicioEvento.HasValue);
            Assert.False(solicitacao.DataFimEvento.HasValue);
            Assert.False(solicitacao.ValorEventoPagoCrea);
            Assert.False(solicitacao.ValorEvento.HasValue);
            Assert.False(solicitacao.AgendaReuniaoID.HasValue);
            Assert.AreEqual(null, solicitacao.AgendaReuniao);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Tipo_Da_Participação_Seja_Serviço_Do_Interesse_Do_CONFEA_CREA_Os_Campos_Da()
        {
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.TipoParticipacaoValorID, solicitacao.TipoParticipacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Seja_Colaborador_Ativo_E_O_Tipo_Do_Beneficiário_Da_Solicitação_De_Diária_Seja_Diferente_De_Convidado_E_Diferente_Do_Tipo_Do_Beneficiário_Do_Enquadramento_Ativo_Do_Colaborador_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisica();
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Inspetor;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Seja_Colaborador_Ativo_E_O_Tipo_Do_Beneficiário_Da_Solicitação_De_Diária_Seja_Convidado_E_Diferente_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisica();
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Convidado;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoBeneficiario.Convidado, solicitacao.TipoBeneficiarioValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Seja_Colaborador_Ativo_E_O_Tipo_Do_Beneficiário_Da_Solicitação_De_Diária_Seja_O_Tipo_Do_Beneficiário_Do_Enquadramento_Ativo_Do_Colaborador_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisica();
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoBeneficiarioValorID = pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID, solicitacao.TipoBeneficiarioValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Não_Seja_Colaborador_O_Tipo_Do_Beneficiário_Da_Solicitação_De_Diária_Deve_Ser_Convidado()
        {
            var pessoaFisica = PessoaFisica();
            pessoaFisica.Colaboradores.Clear();
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            solicitacao.PessoaFisica.Colaboradores.Clear();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Convidado;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoBeneficiario.Convidado, solicitacao.TipoBeneficiarioValorID);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Convidado;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_As_Informações_Do_Beneficiário_Sejam_Alteradas_A_Solicitação_De_Diária_Deve_Possuir_Novo_Histórico_Válido()
        {
            var pessoaFisica = PessoaFisica();
            pessoaFisica.Colaboradores.Clear();
            pessoaFisica.Nome = "Nome nome nome nome";
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            solicitacao.PessoaFisica = pessoaFisica;
            var totalHistoricos = solicitacao.Historicos.Count + 2;
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Convidado;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Câmara_especializada;
            solicitacaoTela.DiariaSolicitacaoID = 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(totalHistoricos, solicitacao.Historicos.Count);
            Assert.True(solicitacao.Historicos.Any(h => h.TipoBeneficiarioValorID == solicitacao.TipoBeneficiarioValorID
                && h.TipoParticipacaoValorID == solicitacao.TipoParticipacaoValorID
                && h.AcaoValorID == solicitacao.UltimaAcaoValorID
                && h.Nome == solicitacao.Nome));
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Seja_Alterado_A_Solicitação_De_Diária_Deve_Possuir_Novo_Histórico_Válido()
        {
            var pessoaFisica = PessoaFisica();
            pessoaFisica.Colaboradores.Clear();
            pessoaFisica.Nome = "Nome beneficiário alterado";
            pessoaFisica.PessoaID = pessoaFisica.PessoaID + 10;
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var totalHistoricos = solicitacao.Historicos.Count + 2;
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Convidado;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Câmara_especializada;
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.PessoaFisicaID = pessoaFisica.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(totalHistoricos, solicitacao.Historicos.Count);
            Assert.True(solicitacao.Historicos.Any(h => h.TipoBeneficiarioValorID == solicitacao.TipoBeneficiarioValorID
                && h.TipoParticipacaoValorID == solicitacao.TipoParticipacaoValorID
                && h.AcaoValorID == solicitacao.UltimaAcaoValorID
                && h.Nome == pessoaFisica.Nome
                && h.PessoaFisicaID == pessoaFisica.PessoaID));
        }

        [Test]
        public void Dado_Alterar_Dados_Beneficiário_Realizado_Em_Que_Tipo_Da_Participação_Seja_Alterado_A_Solicitação_De_Diária_Deve_Possuir_Novo_Histórico_Válido_Do_Passo_2()
        {
            var pessoaFisica = PessoaFisica();
            pessoaFisica.Colaboradores.Clear();
            pessoaFisica.Nome = "Nome beneficiário alterado";
            pessoaFisica.PessoaID = pessoaFisica.PessoaID + 10;
            var solicitacao = DiariaSolicitacaoDadosBeneficiario();
            var totalHistoricos = solicitacao.Historicos.Count + 2;
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            solicitacaoTela.TipoBeneficiarioValorID = ETipoBeneficiario.Convidado;
            solicitacaoTela.TipoParticipacaoValorID = ETipoParticipacao.Câmara_especializada;
            solicitacaoTela.DiariaSolicitacaoID = 1;
            solicitacaoTela.PessoaFisicaID = pessoaFisica.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(totalHistoricos, solicitacao.Historicos.Count);
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação
                && !h.DataInicioEvento.HasValue
                && !h.DataFimEvento.HasValue
                && !h.ValorEvento.HasValue
                && h.ValorEventoPagoCrea == false
                && !h.AgendaReuniaoID.HasValue));
        }

        private DiariaSolicitacao DiariaSolicitacaoDadosBeneficiario()
        {
            var pessoaFisica = PessoaFisica();
            var historico = DiariaSolicitacaoHistoricoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComTipoBeneficiario(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDiariaSolicitacaoID(1)
                .ComPessoaFisica(pessoaFisica)
                .ComNome("Pessoa Física")
                .ComTipoBeneficiario(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComSituacao(ESituacaoDiariaSolicitacao.PENDENTE)
                .ComUltimaAcao(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .AdicionarHistorico(historico)
                .Criar();
        }
    }
}