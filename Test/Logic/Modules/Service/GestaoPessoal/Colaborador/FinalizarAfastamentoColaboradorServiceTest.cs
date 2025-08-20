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
    internal class FinalizarAfastamentoColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Ao_Finalizar_Um_Afastamento_E_Nao_Encontrar_O_Colaborador_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));           

            var colarborador = _service.FinalizarAfastamento(1,1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Afastamento_E_O_Colaborador_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ColaboradorBuilder.CriarUmNovoColaborador().ComSituacao(ESituacaoColaborador.INATIVO).Criar());

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Afastamento_E_Nao_Encontrar_O_Afastamento_Retornar_Quebra_De_Regra()
        {
            var colaboradorBD = ObterColaborador();            

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 66, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Finalizar_Um_Afastamento_E_O_Mesmo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var colaboradorBD = ObterColaborador();
            colaboradorBD.Afastamentos.First().SituacaoValorID = ESituacaoAfastamentoColaborador.CANCELADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Afastamento_E_A_Data_De_Inicio_For_Maior_Que_A_ATual_Retornar_Quebra_De_Regra()
        {

            var colaboradorBD = ObterColaborador();
            colaboradorBD.Afastamentos.First().DataInicio = Today.AddDays(1);

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Um_Afastamento_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var colaboradorBD = ObterColaborador();            

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Afastamento_A_Situacao_Do_Mesmo_Deve_Ser_Cancelado()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAfastamentoColaborador.FINALIZADO, colarborador.Afastamentos.First().SituacaoValorID);

        }

        [Test]
        public void Ao_Finalizar_Um_Afastamento_A_Data_De_Termino_Deve_Ser_Atual()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, colarborador.Afastamentos.First().DataTermino.Value.Date);

        }


        [Test]
        public void Ao_Finalizar_Um_Afastamento_A_Data_De_Atualizacao_Deve_Ser_Atual()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, colarborador.Afastamentos.First().DataAtualizacao.Value.Date);

        }



        [Test]
        public void Ao_Finalizar_Um_Afastamento_O_Usuario_De_Atualizacao_Deve_Ser_Logado()
        {

            var colaboradorBD = ObterColaborador();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var colarborador = _service.FinalizarAfastamento(1, 1, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, colarborador.Afastamentos.First().UsuarioAtualizacaoID);

        }



        private Colaborador ObterColaborador() 
        {
            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .AdicionarAfastamento(ColaboradorAfastamentoBuilder
                    .CriarUmNovoAfastamento()
                    .ComColaboradorAfastamentoID(1)
                        .ComDataInicio(Today.AddDays(-30))
                        .ComSituacaoValorID(ESituacaoAfastamentoColaborador.ATIVO)
                        .ComTipoAfastamento(TipoAfastamentoColaboradorBuilder
                        .CriarUmNovoTipo()
                        .ComTipoAfastamentoColaboradorID(2)
                        .ComDescricao("Férias")
                        .Criar())
                    .Criar())
                .Criar();
        }
    }
}
