namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using static System.DateTime;

    [TestFixture]
    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        private readonly DateTime _dataFinalProrrogarLicenciamento = Today.AddDays(10);

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Registro_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Conselheiro_Não_Esteja_Licenciado_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaProrrogarLicenciamentoMandato();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ENCERRADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_A_Data_Final_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, MinValue, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_A_Data_Final_Seja_Menor_Que_A_Data_Final_Do_Licenciamento_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ConselheiroValidoParaProrrogarLicenciamentoMandato();
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, conselheiro.LicenciamentoValido.DataFinal.AddDays(-1), _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_A_Justificativa_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, null, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, 0, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoProrrogarLicenciamentoMandato();
            motivo.SituacaoValorID = ESituacaoMotivo.CANCELADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Do_Tipo_Atualizar_Situação_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoProrrogarLicenciamentoMandato();
            motivo.TipoMotivoValorID = 0;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Em_Que_O_Motivo_Não_Seja_Do_Valor_De_Licenciamento_De_Conselheiro_Deve_Retornar_Quebra_De_Regra()
        {
            var motivo = MotivoProrrogarLicenciamentoMandato();
            motivo.ValorID = (int)ESituacaoProfissionalSistemaConselheiro.ENCERRADO;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Realizado_O_Conselheiro_Deve_Possuir_Licenciamento_Valido_De_Prorrogação()
        {
            var conselheiro = ConselheiroValidoParaProrrogarLicenciamentoMandato();
            var licenciamentoAtual = conselheiro.LicenciamentoValido;
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, conselheiro.LicenciamentoValido);
            Assert.AreEqual(licenciamentoAtual.ProfissionalSistemaConselheiroLicenciamentoID, conselheiro.LicenciamentoValido.ProfissionalSistemaConselheiroLicenciamentoPaiID);
            Assert.AreEqual(licenciamentoAtual.DataInicio, conselheiro.LicenciamentoValido.DataInicio);
            Assert.AreEqual(_dataFinalProrrogarLicenciamento, conselheiro.LicenciamentoValido.DataFinal);
            Assert.AreEqual(_motivoID, conselheiro.LicenciamentoValido.MotivoID);
            Assert.AreEqual(_justificativa, conselheiro.LicenciamentoValido.Justificativa);
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Realizado_A_De_Data_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, conselheiro.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Prorrogar_Licenciamento_Mandato_Conselheiro_Realizado_O_Usuário_De_Atualização_Do_Conselheiro_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConselheiroValidoParaProrrogarLicenciamentoMandato());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoProrrogarLicenciamentoMandato());

            var conselheiro = _service.ProrrogarLicenciamentoMandato(_profissionalSistemaConselheiroID, _dataFinalProrrogarLicenciamento, _motivoID, _justificativa, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, conselheiro.UsuarioAtualizacaoID);
        }

        private ProfissionalSistemaConselheiro ConselheiroValidoParaProrrogarLicenciamentoMandato()
        {
            var licenciamento = ProfissionalSistemaConselheiroLicenciamentoBuilder
                .CriarUmNovoLicenciamento()
                .ComProfissionalSistemaConselheiroLicenciamentoID(106)
                .ComDataInicio(Today.AddDays(10))
                .ComDataFinal(Today.AddDays(5))
                .Criar();

            return ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissionalSistemaConselheiroID(_profissionalSistemaConselheiroID)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO)
                .ComLicenciamentoValido(licenciamento)
                .Criar();
        }
        private Motivo MotivoProrrogarLicenciamentoMandato()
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