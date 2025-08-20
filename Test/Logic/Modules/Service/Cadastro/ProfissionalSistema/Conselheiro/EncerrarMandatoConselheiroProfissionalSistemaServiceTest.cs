namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.RenovacaoTerco;
    using Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Test.Logic.Builders.Cadastro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_O_Registro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Não_Esteja_Ativo_Ou_Licenciado_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.RENUNCIADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Esteja_Ativo_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ATIVO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Esteja_Licenciado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.LICENCIADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, MinValue, null, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Seja_Menor_Que_A_Data_Inicial_Do_Mandato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, conselheiro.DataInicioMandato.AddDays(-1), null, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Seja_Menor_Que_A_Data_Final_Do_Mandato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, conselheiro.CalendarioRenovacaoTerco.DataFimMandato.Value.AddDays(-1), null, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Mandato_Em_Vigencia_De_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Seja_Menor_Que_A_Data_Final_Do_Mandato_E_Nao_Informar_Motivo_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            conselheiro.CalendarioRenovacaoTerco.DataFimMandato = Today.AddMonths(1);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, conselheiro.CalendarioRenovacaoTerco.DataFimMandato.Value.AddDays(-1), null, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encerrar_Mandato_Em_Vigencia_De_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Seja_Menor_Que_A_Data_Final_Do_Mandato_E_Informar_Motivo_Deve_Retornar_Sucesso()
        {
            var conselheiro = ConselheiroValidoParaEncerrarMandato();
            conselheiro.CalendarioRenovacaoTerco.DataFimMandato = Today.AddMonths(1);
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(MotivoBuilder
                .CriarUmNovoMotivo()
                .ComMotivoID(_motivoID)
                .ComSituacao(ESituacaoMotivo.ATIVO)
                .ComTipoMotivo(ETipoMotivo.Atualizar_Situação_Conselheiro)
                .ComValorID((int) ESituacaoProfissionalSistemaConselheiro.ENCERRADO)
                .Criar());

            conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, conselheiro.CalendarioRenovacaoTerco.DataFimMandato.Value.AddDays(-1), _motivoID, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Situação_Do_Conselheiro_Deve_Ser_Encerrado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ENCERRADO, conselheiro.SituacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Data_Final_Do_Mandato_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_A_Informada_pelo_Usuário()
        {
            var dataFinalMandato = Today;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, dataFinalMandato, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataFinalMandato.HasValue);
            Assert.AreEqual(dataFinalMandato, conselheiro.DataFinalMandato);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_De_Data_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_O_Usuário_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_O_Conselheiro_Não_Deve_Possuir_Grupo_Acesso_Ativo_De_Conselheiro()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(conselheiro.Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)));
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Situação_Do_Colaborador_Do_Conselheiro_Deve_Ser_Inativo()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.INATIVO, conselheiro.Profissional.Colaboradores.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Pessoa_Área_Do_Conselheiro_Deve_Possuir_Data_Final_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.HasValue);
            Assert.AreEqual(Today, conselheiro.Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.Value.Date);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Situação_Do_Suplente_Deve_Ser_Encerrado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ENCERRADO, conselheiro.Suplentes.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Data_Final_Do_Mandato_Do_Suplente_Deve_Estar_Preenchida_E_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var dataFinalMandato = Today;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, dataFinalMandato, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().DataFinalMandato.HasValue);
            Assert.AreEqual(dataFinalMandato, conselheiro.Suplentes.Last().DataFinalMandato);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_De_Data_De_Atualização_Do_Suplente_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.Suplentes.Last().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_O_Usuário_De_Atualização_Do_Suplente_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.Suplentes.Last().UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_O_Suplente_Não_Deve_Possuir_Grupo_Acesso_Ativo_De_Conselheiro()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(conselheiro.Suplentes.Last().Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)));
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Situação_Do_Colaborador_Do_Suplente_Deve_Ser_Inativo()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.INATIVO, conselheiro.Suplentes.Last().Profissional.Colaboradores.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Encerrar_Mandato_Conselheiro_Realizado_A_Pessoa_Área_Do_Suplente_Deve_Possuir_Data_Final_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaEncerrarMandato());

            var conselheiro = _service.EncerrarMandato(_profissionalSistemaConselheiroID, Today, null, null, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.HasValue);
            Assert.AreEqual(Today, conselheiro.Suplentes.Last().Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.Value.Date);
        }

        private ProfissionalSistemaConselheiro ConselheiroValidoParaEncerrarMandato()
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
            var calendario = CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioRenovacaoTercoID(100)
                .ComDataInicioMandato(Today.AddDays(-200))
                .ComDataFimMandato(Today.AddDays(-2))
                .Criar();
            var suplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroEfetivoID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalSuplente)
                .ComCalendarioRenovacaoTerco(calendario)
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

            return ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today.AddDays(-50))
                .ComProfissionalSistemaConselheiroID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiro)
                .AdicionarSuplente(suplente)
                .ComCalendarioRenovacaoTerco(calendario)
                .Criar();
        }
    }
}