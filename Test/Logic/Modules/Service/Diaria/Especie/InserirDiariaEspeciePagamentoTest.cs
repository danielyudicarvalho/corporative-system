namespace Test.Logic.Modules.Service.Diaria.Especie
{
    using Builders.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Services.Diaria.Especie;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;

    [TestFixture]
    public class InserirDiariaEspeciePagamentoTest
    {
        private readonly IDiariaEspeciePagamentoService service;

        private readonly Mock<IDiariaEspeciePagamentoRepository> repository;

        private readonly Mock<IUnidadeFederativaRepository> ufRepository;

        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID = 66};

        public InserirDiariaEspeciePagamentoTest()
        {

            ufRepository = new Mock<IUnidadeFederativaRepository>();
            repository = new Mock<IDiariaEspeciePagamentoRepository>();
            repository.Setup(x => x.Inserir(It.IsAny<DiariaEspeciePagamento>())).Returns(true);
            service = new DiariaEspeciePagamentoService(repository.Object,ufRepository.Object);
        }


        [Test]
        public void Ao_Inserir_Especie_Pagamento_E_Que_Não_Satisfaca_As_Regras_Do_Negócio_Retornar_Quebra_De_Regra()
        {
            var especieTela = DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComExercicio(DateTime.Now.Year)
                .Criar();
            repository.Setup(x => x.ExisteAtiva(It.IsAny<DiariaEspeciePagamento>(), It.IsAny<List<int>>())).Returns(false);


            var especie = service.Inserir(especieTela,null, usuarioLogado);
            Assert.False(especie.EhValido, especie.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Especie_Pagamento_Que_Satisfaca_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var especieTela = DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComValor(1500)
                .ComExercicio(DateTime.Now.Year)
                .Criar();
            repository.Setup(x => x.ExisteAtiva(It.IsAny<DiariaEspeciePagamento>(), It.IsAny<List<int>>())).Returns(false);

            var especie = service.Inserir(especieTela,null, usuarioLogado);
            Assert.True(especie.EhValido, especie.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Especie_Pagamento_A_Situação_Deve_Ser_Pendente()
        {
            var especieTela = DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComValor(1500)
                .ComExercicio(DateTime.Now.Year)
                .Criar();
            repository.Setup(x => x.ExisteAtiva(It.IsAny<DiariaEspeciePagamento>(), It.IsAny<List<int>>())).Returns(false);


            var especie = service.Inserir(especieTela,null, usuarioLogado);
            Assert.True(especie.EhValido, especie.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaEspeciePagamento.PENDENTE,especie.SituacaoValorID);
        }

        [Test]
        public void Ao_Inserir_Especie_Pagamento_O_Usuario_De_Cadastro_Deve_Ser_Usuario_Logado()
        {
            var especieTela = DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComValor(1500)
                .ComExercicio(DateTime.Now.Year)
                .Criar();
            repository.Setup(x => x.ExisteAtiva(It.IsAny<DiariaEspeciePagamento>(), It.IsAny<List<int>>())).Returns(false);


            var especie = service.Inserir(especieTela,null, usuarioLogado);
            Assert.True(especie.EhValido, especie.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, especie.UsuarioCadastroID);
        }


        [Test]
        public void Ao_Ativar_Especie_Pagamento_E_Ja_Existir_A_Especie_Para_O_Mesmo_Beneficiario_E_Exercicio_Retornar_Quebra_De_Regra()
        {
            var especieBD= DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.PENDENTE)
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComValor(1500)
                .ComExercicio(DateTime.Now.Year)
                .Criar();
            repository.Setup(x => x.ExisteAtiva(It.IsAny<DiariaEspeciePagamento>(), It.IsAny<List<int>>())).Returns(true);


            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(especieBD);

            var especie = service.Ativar(1, usuarioLogado);
            Assert.False(especie.EhValido, especie.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Ativar_Especie_Pagamento_O_Mesmo_Deve_Ficar_Ativo()
        {
            var especieBD = DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.PENDENTE)
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComValor(1500)
                .ComExercicio(DateTime.Now.Year)
                .Criar();
            repository.Setup(x => x.ExisteAtiva(It.IsAny<DiariaEspeciePagamento>(), It.IsAny<List<int>>())).Returns(false);

            repository.Setup(x => x.Atualizar(It.IsAny<DiariaEspeciePagamento>())).Returns(true);

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(especieBD);

            var especie = service.Ativar(1, usuarioLogado);
            Assert.True(especie.EhValido, especie.ObterMensagensPorExtenso());
        }
    }
}
