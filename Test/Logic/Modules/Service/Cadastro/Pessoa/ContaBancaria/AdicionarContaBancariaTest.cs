namespace Test.Logic.Modules.Service.Cadastro
{
    using Builders.Cadastro;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class PessoaServiceTest
    {
        [Test]
        public void Dado_Adicionar_Conta_Bancária_Em_Que_A_Pessoa_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var pessoa = _service.AdicionarContaBancaria(ContaBancariaTela(), _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Em_Que_A_PessoaID_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var contaBancaria = ContaBancariaTela();
            contaBancaria.PessoaID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(contaBancaria, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Em_Que_O_Tipo_Da_Conta_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contaBancaria = ContaBancariaTela();
            contaBancaria.ContaBancariaValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(contaBancaria, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Em_Que_O_BancoID_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contaBancaria = ContaBancariaTela();
            contaBancaria.BancoID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(contaBancaria, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Em_Que_O_Número_Da_Agência_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contaBancaria = ContaBancariaTela();
            contaBancaria.AgenciaNumero = string.Empty;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(contaBancaria, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Em_Que_O_Número_Da_Conta_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var contaBancaria = ContaBancariaTela();
            contaBancaria.ContaNumero = string.Empty;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(contaBancaria, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Realizada_O_Campo_SituaçãoValorID_Da_Última_Conta_Bancária_Adicionada_Deve_Ser_Ativa()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(ContaBancariaTela(), _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoContaBancaria.ATIVA, pessoa.ContasBancarias.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Realizada_O_Campo_DataCadastro_Da_Última_Conta_Bancária_Adicionada_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(ContaBancariaTela(), _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, pessoa.ContasBancarias.Last().DataCadastro.Date);
        }

        [Test]
        public void Dado_Adicionar_Conta_Bancária_Realizada_O_Campo_UsuarioCadastroID_Da_Última_Conta_Bancária_Adicionada_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemContaBancariaAtiva());

            var pessoa = _service.AdicionarContaBancaria(ContaBancariaTela(), _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, pessoa.ContasBancarias.Last().UsuarioCadastroID);
        }

        private ContaBancaria ContaBancariaTela()
        {
            return ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComPessoaID(10)
                .ComBancoID(10)
                .ComTipoContaBancaria(EContaBancaria.Conta_Corrente)
                .ComAgenciaNumero("123")
                .ComContaNumero("123456")
                .Criar();
        }
        private global::Domain.Logic.Entities.Cadastro.Pessoa PessoaSemContaBancariaAtiva()
        {
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .Criar();
        }
    }
}