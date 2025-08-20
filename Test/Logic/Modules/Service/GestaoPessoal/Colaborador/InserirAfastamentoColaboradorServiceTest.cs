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
    internal class InserirAfastamentoColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Ao_Inserir_Um_Afastamento_E_Nao_Encontrar_O_Colaborador_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_E_O_Colaborador_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ColaboradorBuilder.CriarUmNovoColaborador().ComSituacao(ESituacaoColaborador.INATIVO).Criar());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_E_O_Colaborador_Possuir_Um_Afastamento_Ativo_Com_A_Mesma_Data_De_Inicio_Retornar_Quebra_De_Regra()
        {
            var colaboradorBD = ObterColaborador();
            colaboradorBD.Afastamentos.Add(ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComSituacaoValorID(ESituacaoAfastamentoColaborador.ATIVO)
                .ComTipoAfastamento(TipoAfastamentoColaboradorBuilder
                    .CriarUmNovoTipo()
                    .ComTipoAfastamentoColaboradorID(6)
                    .ComDescricao("Exame médico")
                    .Criar())
                .ComDataInicio(Today)
                .Criar());

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComDataInicio(Today)
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_E_Nao_Informar_O_Tipo_Do_Afastamento_Retornar_Quebra_De_Regra()
        {            

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComDataInicio(Today)
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_E_Nao_Informar_A_Data_De_Inicio_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()                
                .ComTipoAfastamentoColaboradorID(1)
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_E_Informar_A_Data_De_Inicio_Maior_Que_A_Previsao_De_Termino_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(5))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.False(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_Quando_O_Mesmo_Possua_Um_Afastamento_Cancelado_Com_A_Mesma_Data_De_Inicio_Retornar_Sucesso()
        {
            var colaboradorBD = ObterColaborador();

             colaboradorBD.Afastamentos.Add(ColaboradorAfastamentoBuilder
               .CriarUmNovoAfastamento()
               .ComSituacaoValorID(ESituacaoAfastamentoColaborador.CANCELADO)
               .ComTipoAfastamento(TipoAfastamentoColaboradorBuilder
                   .CriarUmNovoTipo()
                   .ComTipoAfastamentoColaboradorID(6)
                   .ComDescricao("Exame médico")
                   .Criar())
                .ComDataInicio(Today.AddDays(6))
               .Criar());

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_Quando_O_Mesmo_Possua_Um_Afastamento_Finalizado_Com_A_Mesma_Data_De_Inicio_Retornar_Sucesso()
        {
            var colaboradorBD = ObterColaborador();

            colaboradorBD.Afastamentos.Add(ColaboradorAfastamentoBuilder
              .CriarUmNovoAfastamento()
              .ComSituacaoValorID(ESituacaoAfastamentoColaborador.FINALIZADO)
              .ComTipoAfastamento(TipoAfastamentoColaboradorBuilder
                  .CriarUmNovoTipo()
                  .ComTipoAfastamentoColaboradorID(6)
                  .ComDescricao("Exame médico")
                  .Criar())
               .ComDataInicio(Today.AddDays(-6))
               .ComDataTermino(Today.AddDays(-4))
              .Criar());

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(colaboradorBD);

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(-6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());

        }



        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_A_Data_De_Inicio_Deve_Ser_Igual_A_Informada_Retornar_Sucesso()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(afastamentoView.DataInicio, colarborador.Afastamentos.Last().DataInicio);

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_O_Tipo_Do_Afastamento_Deve_Ser_Igual_A_Informada_Retornar_Sucesso()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(afastamentoView.TipoAfastamentoColaboradorID, colarborador.Afastamentos.Last().TipoAfastamentoColaboradorID);

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_Data_Da_Previsao_De_Termino_Deve_Ser_Igual_A_Informada_Retornar_Sucesso()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(afastamentoView.DataPrevisaoTermino, colarborador.Afastamentos.Last().DataPrevisaoTermino);

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_A_Situacao_Deve_Ser_Ativa()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAfastamentoColaborador.ATIVO, colarborador.Afastamentos.Last().SituacaoValorID);

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_A_Data_De_Cadastro_Deve_Ser_Igual_A_Hoje()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, colarborador.Afastamentos.Last().DataCadastro.Date);

        }

        [Test]
        public void Ao_Inserir_Um_Afastamento_Para_O_Colaborador_O_Usuario_De_Cadastro_Deve_Ser_O_Logado()
        {

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterColaborador());

            var afastamentoView = ColaboradorAfastamentoBuilder
                .CriarUmNovoAfastamento()
                .ComTipoAfastamentoColaboradorID(1)
                .ComDataInicio(Today.AddDays(6))
                .ComDataPrevisaoTermino(Today.AddDays(20))
                .ComColaboradorID(1)
                .Criar();

            var colarborador = _service.InserirAfastamento(afastamentoView, _usuarioLogado);

            Assert.True(colarborador.EhValido, colarborador.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, colarborador.Afastamentos.Last().UsuarioCadastroID);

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
