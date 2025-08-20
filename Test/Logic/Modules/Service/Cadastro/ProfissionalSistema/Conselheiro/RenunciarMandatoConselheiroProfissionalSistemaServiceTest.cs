namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.RenovacaoTerco;
    using Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        private const bool _promoverSuplenteConselheiroTitular = false;

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Registro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Não_Esteja_Ativo_Ou_Licenciado_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRenunciarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.RENUNCIADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Esteja_Ativo_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRenunciarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ATIVO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Conselheiro_Esteja_Licenciado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRenunciarMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.LICENCIADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, MinValue, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_A_Data_Final_Do_Mandato_Seja_Menor_Que_A_Data_Inicial_Do_Mandato_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaRenunciarMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, conselheiro.DataInicioMandato.AddDays(-1), _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_A_Justificativa_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, 0, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoRenunciarMandato();
            motivo.SituacaoValorID = ESituacaoMotivo.CANCELADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Do_Tipo_Atualizar_Situação_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoRenunciarMandato();
            motivo.TipoMotivoValorID = 0;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Do_Valor_De_Encerramento_De_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoRenunciarMandato();
            motivo.ValorID = (int)ESituacaoProfissionalSistemaConselheiro.LICENCIADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Situação_Do_Conselheiro_Deve_Ser_Renunciado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.RENUNCIADO, conselheiro.SituacaoValorID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Justificativa_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(conselheiro.Justificativa));
            Assert.AreEqual(_justificativa, conselheiro.Justificativa);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_O_Motivo_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.MotivoID.HasValue);
            Assert.AreEqual(_motivoID, conselheiro.MotivoID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Data_Final_Do_Mandato_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_A_Informada_pelo_Usuário()
        {
            var dataFinalMandato = Today;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, dataFinalMandato, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataFinalMandato.HasValue);
            Assert.AreEqual(dataFinalMandato, conselheiro.DataFinalMandato);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_De_Data_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_O_Usuário_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_O_Conselheiro_Não_Deve_Possuir_Grupo_Acesso_Ativo_De_Conselheiro()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(conselheiro.Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)));
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Situação_Do_Colaborador_Do_Conselheiro_Deve_Ser_Inativo()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.INATIVO, conselheiro.Profissional.Colaboradores.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Pessoa_Área_Do_Conselheiro_Deve_Possuir_Data_Final_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.HasValue);
            Assert.AreEqual(Today, conselheiro.Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.Value.Date);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Situação_Do_Suplente_Deve_Ser_Renunciado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.RENUNCIADO, conselheiro.Suplentes.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Data_Final_Do_Mandato_Do_Suplente_Deve_Estar_Preenchida_E_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var dataFinalMandato = Today;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, dataFinalMandato, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().DataFinalMandato.HasValue);
            Assert.AreEqual(dataFinalMandato, conselheiro.Suplentes.Last().DataFinalMandato);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Justificativa_Do_Suplente_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(conselheiro.Suplentes.Last().Justificativa));
            Assert.AreEqual(_justificativa, conselheiro.Suplentes.Last().Justificativa);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_O_Motivo_Do_Suplente_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().MotivoID.HasValue);
            Assert.AreEqual(_motivoID, conselheiro.Suplentes.Last().MotivoID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_De_Data_De_Atualização_Do_Suplente_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.Suplentes.Last().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_O_Usuário_De_Atualização_Do_Suplente_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.Suplentes.Last().UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_O_Suplente_Não_Deve_Possuir_Grupo_Acesso_Ativo_De_Conselheiro()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.False(conselheiro.Suplentes.Last().Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)));
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Situação_Do_Colaborador_Do_Suplente_Deve_Ser_Inativo()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.INATIVO, conselheiro.Suplentes.Last().Profissional.Colaboradores.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_A_Pessoa_Área_Do_Suplente_Deve_Possuir_Data_Final_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());

            var conselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, Today, _promoverSuplenteConselheiroTitular, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Suplentes.Last().Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.HasValue);
            Assert.AreEqual(Today, conselheiro.Suplentes.Last().Profissional.Colaboradores.Last().PessoaFisica.PessoasAreas.Last().DataFinal.Value.Date);
        }

        [Test]
        public void Dado_Renunciar_Mandato_Conselheiro_Realizado_Em_Que_O_Usuário_Tenha_Optado_Em_Promover_O_Suplente_Para_Conselheiro_O_Suplente_Deve_Virar_Conselheiro()
        {
            var conselheiro = ConselheiroValidoParaRenunciarMandato();
            var suplente = conselheiro.SuplentesAtivos.Last();
            var dataRenuncia = Today;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaRenunciarMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRenunciarMandato());
            _conselheiroRepository.Setup(_ => _.Inserir(It.IsAny<ProfissionalSistemaConselheiro>())).Returns(true);
            _colaboradorService.Setup(_ => _.Ativar(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(suplente.Profissional.Colaboradores.Last());
            _colaboradorService.Setup(_ => _.Editar(It.IsAny<Colaborador>(), It.IsAny<UsuarioLogado>())).Returns(suplente.Profissional.Colaboradores.Last());
            _colaboradorService.Setup(_ => _.Inserir(It.IsAny<Colaborador>(), It.IsAny<UsuarioLogado>())).Returns(suplente.Profissional.Colaboradores.Last());
            _usuarioService.Setup(_ => _.NovoUsuarioPorPerfil(It.IsAny<int>(), It.IsAny<EPerfil>(), It.IsAny<UsuarioLogado>())).Returns(suplente.Profissional.Usuarios.Last());

            var novoConselheiro = _service.RenunciarMandato(_profissionalSistemaConselheiroID, dataRenuncia, true, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(novoConselheiro.EhValido, novoConselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(suplente.ProfissionalSistemaID, novoConselheiro.ProfissionalSistemaID);
            Assert.AreEqual(dataRenuncia, novoConselheiro.DataInicioMandato);
            Assert.AreEqual(conselheiro.ProfissionalSistemaConselheiroID, novoConselheiro.ProfissionalSistemaConselheiroOrigemID);
            Assert.AreEqual(conselheiro.CalendarioRenovacaoTercoID, novoConselheiro.CalendarioRenovacaoTercoID);
            Assert.AreEqual(conselheiro.PessoaJuridicaID, novoConselheiro.PessoaJuridicaID);
            Assert.AreEqual(conselheiro.CNPJ, novoConselheiro.CNPJ);
            Assert.AreEqual(conselheiro.TipoEmpresaValorID, novoConselheiro.TipoEmpresaValorID);
            Assert.AreEqual(conselheiro.Nome, novoConselheiro.Nome);
            Assert.AreEqual(conselheiro.RazaoSocial, novoConselheiro.RazaoSocial);
            Assert.AreEqual(conselheiro.AreaID, novoConselheiro.AreaID);
            Assert.AreEqual(conselheiro.ModalidadeCursoValorID, novoConselheiro.ModalidadeCursoValorID);
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ATIVO, novoConselheiro.SituacaoValorID);
            Assert.True(novoConselheiro.Profissional.PessoasAreas.Any(pa => pa.AreaID == novoConselheiro.AreaID && pa.CargoID == (int)ECargo.CONSELHEIRO && pa.DataInicio == novoConselheiro.DataInicioMandato && pa.DataPrevisaoTermino == novoConselheiro.CalendarioRenovacaoTerco.DataFimMandato && !pa.DataFinal.HasValue));
        }

        private ProfissionalSistemaConselheiro ConselheiroValidoParaRenunciarMandato()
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
                .ComTituloSuperiorDefinitivoValido()
                .AdicionarPessoaFisica(pessoaFisicaSuplente)
                .ComPessoaID(153)
                .Criar();
            var suplente = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroEfetivoID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalSuplente)
                .ComDataInicioMandato(Today.AddDays(-50))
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
                .ComTituloSuperiorDefinitivoValido()
                .ComPessoaID(147852)
                .AdicionarPessoaFisica(pessoaFisicaConselheiro)
                .Criar();
            var calendario = CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComCalendarioRenovacaoTercoID(100)
                .ComDataInicioMandato(Today.AddDays(-200))
                .ComDataFimMandato(Today.AddDays(200))
                .Criar();
            var entidadeClasseModalidade = EntidadeClasseModalidadeBuilder
                .CriarUmaNovaEntidadeClasseModalidade()
                .ComModalidade(EModalidadeCurso.AGRONOMIA)
                .Criar();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComPessoaID(100)
                .ComNome("Nome")
                .ComRazaoSocial("Razão Social")
                .ComCnpj("59001288000161")
                .ComTipoEmpresa(ETipoEmpresa.Entidade_de_Classe)
                .AdicionarEntidadeClasseModalidade(entidadeClasseModalidade)
                .Criar();

            return ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComCalendarioRenovacaoTerco(calendario)
                .ComPessoaJuridica(pessoaJuridica)
                .ComAreaID((int)EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                .ComDataInicioMandato(Today.AddDays(-50))
                .ComModalidadeCurso(entidadeClasseModalidade.ModalidadeCursoValorID)
                .ComProfissionalSistemaConselheiroID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalConselheiro)
                .AdicionarSuplente(suplente)
                .Criar();
        }
        private Motivo MotivoRenunciarMandato()
        {
            return MotivoBuilder
                .CriarUmNovoMotivo()
                .ComMotivoID(_motivoID)
                .ComSituacao(ESituacaoMotivo.ATIVO)
                .ComTipoMotivo(ETipoMotivo.Atualizar_Situação_Conselheiro)
                .ComValorID((int)ESituacaoProfissionalSistemaConselheiro.RENUNCIADO)
                .Criar();
        }
    }
}