namespace Test.Logic.Modules.Service.GestaoPessoal.Colaborador
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.GestaoPessoal;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtivarColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Dado_Colaborador_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Ativar_Colaborador()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var colaborador = _service.Ativar(1, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Esteja_Inativo_Não_Deve_Permitir_Ativar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            colaborador.SituacaoValorID = ESituacaoColaborador.ATIVO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Ativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Ativar_Colaborador_Realizado_O_Campo_SituaçãoValorID_Deve_Ser_Ativo()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Ativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.ATIVO, colaborador.SituacaoValorID);
        }

        [Test]
        public void Dado_Ativar_Colaborador_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Validos()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Ativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.DataAtualizacao.HasValue);
            Assert.True(colaborador.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, colaborador.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, colaborador.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Ativar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Ativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Historicos.Any());
        }

        [Test]
        public void Dado_Ativar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico_Valido()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Ativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.Historicos.Any(h => h.AcaoValorID == EAcaoColaborador.Ativado && h.SituacaoValorID == ESituacaoColaborador.ATIVO));
        }

        private Colaborador ColaboradorValido()
        {
            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1)
                .ComPessoaFisica(PessoaFisica())
                .ComSituacao(ESituacaoColaborador.INATIVO)
                .Criar();
        }
        private PessoaFisica PessoaFisica()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(147)
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
        }
    }
}