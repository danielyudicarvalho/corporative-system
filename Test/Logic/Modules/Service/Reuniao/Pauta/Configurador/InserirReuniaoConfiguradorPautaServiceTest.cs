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
        public void Dado_Inserir_Configurador_De_Pauta_Em_Que_A_Finalidade_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(0, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Em_Que_A_Descrição_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, null, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Em_Que_A_Sequência_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, 0, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Em_Que_A_Sequência_Informada_Já_Exista_Para_Um_Configurador_De_Pauta_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(true);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Em_Que_Deva_Haver_Votação_E_O_Tipo_Da_Votação_Não_Seja_Informado_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, true, null, null, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Filho_Em_Que_O_Configurador_Pai_Seja_Informado_E_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            configuradorPautaTela.ReuniaoConfiguradorPautaPaiID = 10;
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaFilhoAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, configuradorPautaTela.ReuniaoConfiguradorPautaPaiID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Filho_Em_Que_O_Configurador_Pai_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            var configuradorPautaPai = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(10)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.CANCELADO)
                .Criar();
            configuradorPautaTela.ReuniaoConfiguradorPautaPaiID = configuradorPautaPai.ReuniaoConfiguradorPautaID;
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaFilhoAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPautaPai);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, configuradorPautaTela.ReuniaoConfiguradorPautaPaiID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Filho_Em_Que_A_Sequência_Já_Esteja_Sendo_Utilizada_Por_Outro_Filho_Do_Mesmo_Pai_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            var configuradorPautaPai = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(10)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .Criar();
            configuradorPautaTela.ReuniaoConfiguradorPautaPaiID = configuradorPautaPai.ReuniaoConfiguradorPautaID;
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaFilhoAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(true);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPautaPai);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, configuradorPautaTela.ReuniaoConfiguradorPautaPaiID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Realizado_A_Situação_Do_Configurador_Deve_Ser_Ativo()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoConfiguradorPauta.ATIVO, configuradorPauta.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Realizado_Os_Valores_Dos_Campos_Alterados_Devem_Corresponder_Ao_Informados_Pelo_Usuário()
        {
            var configuradorPautaTela = ConfiguradorEditarTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.AreEqual(configuradorPautaTela.FinalidadeValorID, configuradorPauta.FinalidadeValorID);
            Assert.AreEqual(configuradorPautaTela.Descricao, configuradorPauta.Descricao);
            Assert.AreEqual(configuradorPautaTela.Sequencia, configuradorPauta.Sequencia);
            Assert.AreEqual(configuradorPautaTela.DeveHaverVotacao, configuradorPauta.DeveHaverVotacao);
            Assert.AreEqual(configuradorPautaTela.TipoVotacaoValorID, configuradorPauta.TipoVotacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Realizado_O_Usuário_De_Cadastro_Deve_Ser_O_Usuário_Logado()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, configuradorPauta.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Inserir_Configurador_De_Pauta_Realizado_A_Data_De_Cadastro_Deve_Ser_O_Dia_De_Hoje()
        {
            var configuradorPautaTela = ConfiguradorInserirTela();
            _repository.Setup(_ => _.ExisteSequenciaParaConfiguradorDePautaAtivo(It.IsAny<int>(), It.IsAny<EFinalidadeReuniao>(), It.IsAny<int>())).Returns(false);

            var configuradorPauta = _service.Inserir(configuradorPautaTela.FinalidadeValorID, configuradorPautaTela.Descricao, configuradorPautaTela.Sequencia, configuradorPautaTela.DeveHaverVotacao, configuradorPautaTela.TipoVotacaoValorID, null, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, configuradorPauta.DataCadastro.Date);
        }

        private ReuniaoConfiguradorPauta ConfiguradorInserirTela()
        {
            return ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComFinalidade(EFinalidadeReuniao.Administrativa)
                .ComDescricao("Descrição")
                .ComSequencia(1)
                .DevendoHaverVotacao()
                .ComTipoVotacao(ETipoVotacaoReuniao.______________2__3)
                .Criar();
        }
    }
}