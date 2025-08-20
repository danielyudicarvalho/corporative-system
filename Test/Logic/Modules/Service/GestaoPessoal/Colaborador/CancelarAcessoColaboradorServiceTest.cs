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
    internal class CancelarAcessoColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Ao_Cancelar_Um_Acesso_E_Nao_Encontrar_O_Colaborador_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));           

            var colarborador = _service.CancelarAcesso(1,1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_E_O_Colaborador_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ColaboradorBuilder.CriarUmNovoColaborador().ComSituacao(ESituacaoColaborador.INATIVO).Criar());

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_E_Nao_Encontrar_O_Acesso_Retornar_Quebra_De_Regra()
        {
            var colaboradorBD = ObterColaborador();            

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 66, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Cancelar_Um_Acesso_E_O_Mesmo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var colaboradorBD = ObterColaborador();
            colaboradorBD.AcessosForaExpediente.First().SituacaoValorID = ESituacaoColaboradorAcesso.CANCELADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_E_A_Data_Final_For_Menor_Que_A_ATual_Retornar_Quebra_De_Regra()
        {

            var colaboradorBD = ObterColaborador();
            colaboradorBD.AcessosForaExpediente.First().DataFinal = Today.AddHours(-1);

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var colaboradorBD = ObterColaborador();            

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_A_Situacao_Do_Mesmo_Deve_Ser_Cancelado()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaboradorAcesso.CANCELADO, colarborador.AcessosForaExpediente.First().SituacaoValorID);

        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_A_Data_De_Atualizacao_Deve_Ser_Atual()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, colarborador.AcessosForaExpediente.First().DataAtualizacao.Value.Date);

        }

        [Test]
        public void Ao_Cancelar_Um_Acesso_O_Usuario_De_Atualizacao_Deve_Ser_Logado()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.CancelarAcesso(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, colarborador.AcessosForaExpediente.First().UsuarioAtualizacaoID);

        }

        private Colaborador ObterColaborador() 
        {
            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .AdicionarAcessoForaExpediente(ColaboradorAcessoForaExpedienteBuilder
                    .CriarUmAcesso()
                    .ComColaboradorAcessoForaExpedienteID(1)
                    .ComColaboradorID(1)
                    .ComDataInicio(Now.AddHours(1))
                    .ComDataFinal(Now.AddHours(5))
                    .ComSituacaoValorID(ESituacaoColaboradorAcesso.ATIVO)
                    .Criar())                
                .Criar();
        }
    }
}
