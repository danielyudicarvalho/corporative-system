namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.RenovacaoTerco;
    using Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        private readonly DateTime _dataInicioLicenciamento = Today;
        private readonly DateTime _dataFinalLicenciamento = Today.AddDays(2);

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Registro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaLicenciarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ENCERRADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_A_Data_De_Início_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, MinValue, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_A_Data_De_Início_Seja_Menor_Que_A_Data_Inicial_Do_Mandato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaLicenciarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, conselheiro.DataInicioMandato.AddDays(-1), _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_A_Data_Final_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, MinValue, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_A_Data_Final_Seja_Maior_Que_A_Data_Final_Do_Mandato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaLicenciarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, conselheiro.CalendarioRenovacaoTerco.DataFimMandato.Value.AddDays(1), _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_A_Data_Final_Seja_Menor_Que_A_Data_Inicial_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataInicioLicenciamento.AddDays(-1), _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_A_Justificativa_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, 0, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoLicenciarMandato();
            motivo.SituacaoValorID = ESituacaoMotivo.CANCELADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Do_Tipo_Atualizar_Situação_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoLicenciarMandato();
            motivo.TipoMotivoValorID = 0;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Do_Valor_De_Licenciamento_De_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoLicenciarMandato();
            motivo.ValorID = (int)ESituacaoProfissionalSistemaConselheiro.ENCERRADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_A_Situação_Do_Conselheiro_Deve_Ser_Licenciado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.LICENCIADO, conselheiro.SituacaoValorID);
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_O_Conselheiro_Deve_Possuir_Licenciamento()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, conselheiro.LicenciamentoValido);
            Assert.AreEqual(_dataInicioLicenciamento, conselheiro.LicenciamentoValido.DataInicio);
            Assert.AreEqual(_dataFinalLicenciamento, conselheiro.LicenciamentoValido.DataFinal);
            Assert.AreEqual(_motivoID, conselheiro.LicenciamentoValido.MotivoID);
            Assert.AreEqual(_justificativa, conselheiro.LicenciamentoValido.Justificativa);
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_A_De_Data_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_O_Usuário_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_O_Conselheiro_Não_Deve_Possuir_Grupo_Acesso_Ativo_De_Conselheiro()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(conselheiro.Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)));
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_A_Situação_Do_Colaborador_Do_Conselheiro_Deve_Ser_Inativo()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.INATIVO, conselheiro.Profissional.Colaboradores.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Licenciar_Mandato_Conselheiro_Realizado_A_Pessoa_Área_Do_Conselheiro_Deve_Possuir_Data_Final_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaLicenciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoLicenciarMandato());

            var conselheiro = _service.LicenciarMandato(_profissionalSistemaConselheiroID, _dataInicioLicenciamento, _dataFinalLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.HasValue);
            Assert.AreEqual(Today, conselheiro.Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.Value.Date);
        }

        private ProfissionalSistemaConselheiro ConselheiroValidoParaLicenciarMandato()
        {
            var colaboradorSuplente = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(147)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
            var usuarioSuplente = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(123)
                .ComUsuarioGrupoAcessoPerfilConselheiro()
                .Criar();
            var lotacaoSuplente = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargoID((int)ECargo.CONSELHEIRO_SUPLENTE)
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComDataInicio(Today.AddYears(-1))
                .Criar();
            var pessoaFisicaSuplente = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarColaborador(colaboradorSuplente)
                .AdicionarUsuario(usuarioSuplente)
                .AdicionarPessoaArea(lotacaoSuplente)
                .Criar();
            colaboradorSuplente.PessoaFisica = pessoaFisicaSuplente;
            colaboradorSuplente.PessoaFisicaID = pessoaFisicaSuplente.PessoaID;
            var profissionalSuplente = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaSuplente)
                .ComPessoaID(153)
                .Criar();
            var suplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroEfetivoID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalSuplente)
                .Criar();
            var colaboradorConselheiro = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1574)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
            var usuarioConselheiro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(321)
                .ComUsuarioGrupoAcessoPerfilConselheiro()
                .Criar();
            var lotacaoConselheiro = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComDataInicio(Today.AddYears(-1))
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
            var calendario = CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioRenovacaoTercoID(100)
                .ComDataInicioMandato(Today.AddDays(-200))
                .ComDataFimMandato(Today.AddDays(200))
                .Criar();

            return ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today.AddDays(-50))
                .ComCalendarioRenovacaoTerco(calendario)
                .ComProfissionalSistemaConselheiroID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiro)
                .AdicionarSuplente(suplente)
                .Criar();
        }
        private Motivo MotivoLicenciarMandato()
        {
            return MotivoBuilder
                .CriarUmNovoMotivo()
                .ComMotivoID(_motivoID)
                .ComSituacao(ESituacaoMotivo.ATIVO)
                .ComTipoMotivo(ETipoMotivo.Atualizar_Situação_Conselheiro)
                .ComValorID((int)ESituacaoProfissionalSistemaConselheiro.LICENCIADO)
                .Criar();
        }
    }
}