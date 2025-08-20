namespace Test.Logic.Modules.Service.Reuniao.Pauta.Configurador
{
    using Builders.Reuniao.Pauta;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConfiguradorPautaServiceTest
    {
        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Em_Que_Em_Que_O_Configurador_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Que_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            var configuradorPauta = ConfiguradorValidoParaEditar();
            configuradorPauta.SituacaoValorID = ESituacaoReuniaoConfiguradorPauta.CANCELADO;
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPauta);

            configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Que_Possua_Pautas_Ativas_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            var configuradorPauta = ConfiguradorValidoParaEditar();
            var pautaItem = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            configuradorPauta.ItensDePauta.Add(pautaItem);
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPauta);

            configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Em_Que_A_Descrição_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, null, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Em_Que_A_Sequência_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, 0, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Em_Que_A_Sequência_Informada_Já_Exista_Para_Um_Configurador_De_Pauta_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(true);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Em_Que_Deva_Haver_Votação_E_O_Tipo_Da_Votação_Não_Seja_Informado_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, true, null, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Filho_Em_Que_O_Configurador_Pai_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            var configuradorPauta = ConfiguradorValidoParaEditar();
            var configuradorPautaPai = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(10)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.CANCELADO)
                .Criar();
            configuradorPauta.ConfiguradorPai = configuradorPautaPai;
            configuradorPauta.ReuniaoConfiguradorPautaPaiID = configuradorPautaPai.ReuniaoConfiguradorPautaID;
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPauta);

            configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Filho_Em_Que_A_Sequência_Já_Esteja_Sendo_Utilizada_Por_Outro_Filho_Do_Mesmo_Pai_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            var configuradorPautaPai = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(10)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .Criar();
            configuradorPautaTela.ReuniaoConfiguradorPautaPaiID = configuradorPautaPai.ReuniaoConfiguradorPautaID;
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(true);
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar()).Returns(configuradorPautaPai);

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Realizado_Os_Valores_Dos_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.AreEqual(configuradorPautaTela.Descricao, configuradorPauta.Descricao);
            Assert.AreEqual(configuradorPautaTela.Sequencia, configuradorPauta.Sequencia);
            Assert.AreEqual(configuradorPautaTela.DeveHaverVotacao, configuradorPauta.DeveHaverVotacao);
            Assert.AreEqual(configuradorPautaTela.TipoVotacaoValorID, configuradorPauta.TipoVotacaoValorID);
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Realizado_O_Usuário_De_Atualização_Deve_Estar_Preenchido_E_Deve_Ser_O_Usuário_Logado()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.True(configuradorPauta.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, configuradorPauta.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Editar_Configurador_De_Pauta_Realizado_A_Data_De_Atualização_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaEditar());

            var configuradorPauta = _service.Editar(configuradorPautaTela.ReuniaoConfiguradorPautaID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.True(configuradorPauta.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, configuradorPauta.DataAtualizacao.Value.Date);
        }

        private ReuniaoConfiguradorPauta ConfiguradorEditarTela()
        {
            return ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(10)
                .ComFinalidade(EFinalidadeReuniao.Comissão)
                .ComDescricao("Descrição Edição")
                .ComSequencia(10)
                .DevendoHaverVotacao()
                .ComTipoVotacao(ETipoVotacaoReuniao.Secreta)
                .Criar();
        }
        private ReuniaoConfiguradorPauta ConfiguradorValidoParaEditar()
        {
            return ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(10)
                .ComFinalidade(EFinalidadeReuniao.Administrativa)
                .ComDescricao("Descrição")
                .ComSequencia(1)
                .DevendoHaverVotacao()
                .ComTipoVotacao(ETipoVotacaoReuniao.______________2__3)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now.AddDays(-1))
                .Criar();
        }
    }
}