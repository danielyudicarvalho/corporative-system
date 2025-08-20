namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.RenovacaoTerco;
    using Builders.GestaoPessoal.Colaborador;
    using Builders.Processo.Administrativo;
    using Builders.Processo.Atendimento;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_O_Registro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_O_Conselheiro_Não_Esteja_Licenciado_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRetornarLicenciarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.RENUNCIADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_O_Suplente_Do_Conselheiro_Possua_Processo_AI_Aguardando_Relato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRetornarLicenciarMandato();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var processo = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComProcessoAIJulgamentoValidoID(15)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoRelatorID(15)
                .ComProcessoAutoInfracao(processo)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var julgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComProcessoAIJulgamentoRelatorID(15)
                .ComJulgamento(julgamento)
                .Criar();
            var profissionalSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(153)
                .AdicionarJulgamentoRelator(julgamentoRelator)
                .Criar();
            var suplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissional(profissionalSuplente)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .Criar();
            conselheiro.Suplentes.Add(suplente);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_O_Suplente_Do_Conselheiro_Possua_Processo_Atendimento_Aguardando_Relato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRetornarLicenciarMandato();
            var processo = ProcessoAtendimentoBuilder
                .CriarUmNovoProcesso()
                .ComSituacao(ESituacaoProcessoAtendimento.DISTRIBUÍDO)
                .Criar();
            var areaResponsavelProcesso = AreaResponsavelProcessoBuilder
                .CriarUmaNovaAreaResponsavel()
                .ComSituacao(ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA)
                .ComProcesso(processo)
                .Criar();
            var historico = HistoricoRelatoBuilder
                .CriarUmNovoHistorico()
                .ComSituacao(ESituacaoHistoricoRelato.Aguardando_Relato)
                .ComAreaResponsavelProcesso(areaResponsavelProcesso)
                .Criar();
            var relato = RelatoBuilder
                .CriarUmNovoRelato()
                .AdicionarHistorico(historico)
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .AdicionarRelato(relato)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarPessoaArea(pessoaArea)
                .Criar();
            var profissionalSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(153)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var suplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissional(profissionalSuplente)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .Criar();
            conselheiro.Suplentes.Add(suplente);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_A_Data_De_Retorno_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, MinValue, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_A_Data_De_Retorno_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today.AddDays(1), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Em_Que_A_Data_De_Retorno_Seja_Menor_Que_A_Data_De_Início_Do_Licenciamento_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRetornarLicenciarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, conselheiro.LicenciamentoValido.DataInicio.AddDays(-1), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_A_De_Data_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_O_Usuário_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_O_Conselheiro_Deve_Possuir_Grupo_Acesso_Ativo_De_Conselheiro()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)));
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_A_Situação_Do_Conselheiro_Deve_Ser_Ativo()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ATIVO, conselheiro.SituacaoValorID);
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_O_Colaborador_Do_Conselheiro_Deve_Ser_Ativado()
        {
            var conselheiro = ConselheiroValidoParaRetornarLicenciarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());
            _usuarioService.Setup(_ => _.NovoUsuarioPorPerfil(It.IsAny<int>(), It.IsAny<EPerfil>(), It.IsAny<UsuarioLogado>())).Returns(conselheiro.Profissional.Usuarios.Last());

            conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.ATIVO, conselheiro.Profissional.Colaboradores.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_O_Usuário_Do_Conselheiro_Deve_Ser_Gerado()
        {
            var conselheiro = ConselheiroValidoParaRetornarLicenciarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());
            _usuarioService.Setup(_ => _.NovoUsuarioPorPerfil(It.IsAny<int>(), It.IsAny<EPerfil>(), It.IsAny<UsuarioLogado>())).Returns(conselheiro.Profissional.Usuarios.Last());

            conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            _usuarioService.Verify(_ => _.NovoUsuarioPorPerfil(It.IsAny<int>(), It.IsAny<EPerfil>(), It.IsAny<UsuarioLogado>()));
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_O_Conselheiro_Deve_Possuir_Pessoa_Área_Valida()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.PessoasAreas.Any(pa => pa.AreaID == conselheiro.AreaID && pa.CargoID == (int)ECargo.CONSELHEIRO && pa.DataInicio == conselheiro.DataInicioMandato && pa.DataPrevisaoTermino == conselheiro.CalendarioRenovacaoTerco.DataFimMandato && !pa.DataFinal.HasValue));
        }

        [Test]
        public void Dado_Retornar_Conselheiro_Do_Licenciamento_Realizado_O_Motivo_E_A_Justificativa_Não_Devem_Estar_Preenchidos()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRetornarLicenciarMandato());

            var conselheiro = _service.RetornarLicenciamento(_profissionalSistemaConselheiroID, Today, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(conselheiro.MotivoID.HasValue);
            Assert.True(string.IsNullOrWhiteSpace(conselheiro.Justificativa));
        }

        private ProfissionalSistemaConselheiro ConselheiroValidoParaRetornarLicenciarMandato()
        {
            var colaboradorConselheiro = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1574)
                .ComSituacao(ESituacaoColaborador.INATIVO)
                .Criar();
            var usuarioConselheiro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(321)
                .ComUsuarioGrupoAcessoPerfilConselheiro()
                .ComSituacaoUsuario(ESituacao.INATIVO)
                .Criar();
            var lotacaoConselheiro = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComDataInicio(Today.AddYears(-1))
                .ComDataFinal(Today.AddDays(-10))
                .Criar();
            var pessoaFisicaConselheiro = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarColaborador(colaboradorConselheiro)
                .AdicionarUsuario(usuarioConselheiro)
                .AdicionarPessoaArea(lotacaoConselheiro)
                .Criar();
            colaboradorConselheiro.PessoaFisica = pessoaFisicaConselheiro;
            colaboradorConselheiro.PessoaFisicaID = pessoaFisicaConselheiro.PessoaID;
            var profissionalConselheiro = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(147852)
                .AdicionarPessoaFisica(pessoaFisicaConselheiro)
                .Criar();
            var licenciamento = ProfissionalSistemaConselheiroLicenciamentoBuilder
                .CriarUmNovoLicenciamento()
                .ComProfissionalSistemaConselheiroLicenciamentoID(10)
                .ComDataInicio(Today.AddDays(-20))
                .Criar();
            var calendario = CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioRenovacaoTercoID(100)
                .ComDataInicioMandato(Today.AddDays(-200))
                .ComDataFimMandato(Today.AddDays(200))
                .Criar();

            return ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today.AddDays(-50))
                .ComProfissionalSistemaConselheiroID(_profissionalSistemaConselheiroID)
                .ComAreaID((int)EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO)
                .ComProfissional(profissionalConselheiro)
                .ComLicenciamentoValido(licenciamento)
                .ComCalendarioRenovacaoTerco(calendario)
                .CoMmotivoID(_motivoID)
                .ComJustificativa(_justificativa)
                .Criar();
        }
    }
}