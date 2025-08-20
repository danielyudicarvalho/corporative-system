namespace Test.Logic.Modules.Service.GestaoPessoal.Colaborador
{
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using static System.DateTime;
    using System.Linq;

    [TestFixture]
    internal class ConcederAcessoColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Ao_Conceder_Acesso_E_Nao_Encontrar_O_Colaborador_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
                .CriarUmAcesso()
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Conceder_Acesso_E_O_Colaborador_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ColaboradorBuilder.CriarUmNovoColaborador().ComSituacao(ESituacaoColaborador.INATIVO).Criar());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }




        [Test]
        public void Ao_Conceder_Acesso_E_Nao_Informar_A_Data_De_Inicio_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Conceder_Acesso_E_Nao_Informar_A_Data_De_Final_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Conceder_Acesso_E_A_Data_De_Final_For_Menor_Que_A_Data_De_Inicio_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(-1))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Conceder_Acesso_E_A_Data_De_Final_For_Menor_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now.AddHours(-1))
               .ComDataFinal(Now.AddSeconds(-1))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Conceder_Acesso_E_O_Periodo_Nao_Estiver_Dentro_Do_Mesmo_Dia_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddDays(1))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Conceder_Acesso_E_O_Periodo_For_Retroativo_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now.AddDays(-1).AddHours(-1))
               .ComDataFinal(Now.AddDays(-1).AddHours(1))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }




        [Test]
        public void Ao_Conceder_Acesso_Em_Que_O_Colaborador_Ja_Possua_AcessoA_Ativo_No_Mesmo_Periodo_Retornar_Quebra_De_Regra()
        {
            var dataInicio = Now;
            var dataFinal = Now.AddHours(2);

            var colaboradorBD = ObterColaborador();
            colaboradorBD.AcessosForaExpediente.Add(ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(dataInicio)
               .ComDataFinal(dataFinal)
               .ComSituacaoValorID(ESituacaoColaboradorAcesso.ATIVO)
               .Criar());

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(dataInicio)
               .ComDataFinal(dataFinal)
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }



        [Test]
        public void Ao_Conceder_Acesso_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(2))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Conceder_Acesso_A_Situacao_Do_Mesmo_Deve_Ser_Ativo()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(2))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaboradorAcesso.ATIVO, colarborador.AcessosForaExpediente.Last().SituacaoValorID);

        }

        [Test]
        public void Ao_Conceder_Acesso_A_Data_De_Inicio_Deve_Ser_Igual_A_Informada()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(2))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(acessoView.DataInicio, colarborador.AcessosForaExpediente.Last().DataInicio);

        }


        [Test]
        public void Ao_Conceder_Acesso_A_Data_De_Final_Deve_Ser_Igual_A_Informada()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(2))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(acessoView.DataFinal, colarborador.AcessosForaExpediente.Last().DataFinal);

        }

        [Test]
        public void Ao_Conceder_Acesso_A_Data_De_Cadastro_Deve_Ser_Igual_A_Atual()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(2))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, colarborador.AcessosForaExpediente.Last().DataCadastro.Date);

        }

        [Test]
        public void Ao_Conceder_Acesso_O_Usuario_De_Cadastro_Deve_Ser_Igual_Ao_Logado()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var acessoView = ColaboradorAcessoForaExpedienteBuilder
               .CriarUmAcesso()
               .ComColaboradorID(1)
               .ComDataInicio(Now)
               .ComDataFinal(Now.AddHours(2))
               .Criar();

            var colarborador = _service.ConcederAcesso(acessoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, colarborador.AcessosForaExpediente.Last().UsuarioCadastroID);

        }





        private Colaborador ObterColaborador() 
        {
            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
        }
    }
}
