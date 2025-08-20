namespace Test.Logic.Modules.Service.Cadastro
{
    using Builders.Cadastro;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class PessoaServiceTest
    {
        [Test]
        public void Dado_Cancelar_Conta_Bancária_Em_Que_A_Pessoa_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Excluir()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var pessoa = _service.CancelarContaBancaria(1, 1, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Conta_Bancária_Que_Não_Pertença_A_Pessoa_Informada_Não_Deve_Permitir_Excluir()
        {
            var pessoa = PessoaComContaBancariaAtiva();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarContaBancaria(pessoa.PessoaID, pessoa.ContasBancarias.First().ContaBancariaID + 1, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Conta_Bancária_Que_Já_Esteja_Cancelada_Não_Deve_Permitir_Excluir()
        {
            var pessoa = PessoaComContaBancariaAtiva();
            pessoa.ContasBancarias.ToList().ForEach(c => c.SituacaoValorID = ESituacaoContaBancaria.CANCELADA);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarContaBancaria(pessoa.PessoaID, pessoa.ContasBancarias.First().ContaBancariaID, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Exclusão_Realizada_O_Campo_SituaçãoValorID_Da_Conta_Bancária_Cancelada_Deve_Ser_Cancelada()
        {
            var pessoa = PessoaComContaBancariaAtiva();
            var contaBancariaIDExcluir = pessoa.ContasBancariasAtivas.First().ContaBancariaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarContaBancaria(pessoa.PessoaID, contaBancariaIDExcluir, _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoContaBancaria.CANCELADA, pessoa.ContasBancarias.First(c => c.ContaBancariaID == contaBancariaIDExcluir).SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Conta_Bancária_Realizada_O_Campo_DataAtualizacao_Da_Conta_Bancária_Cancelada_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var pessoa = PessoaComContaBancariaAtiva();
            var contaBancariaIDExcluir = pessoa.ContasBancariasAtivas.First().ContaBancariaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarContaBancaria(pessoa.PessoaID, contaBancariaIDExcluir, _usuarioLogado);

            var contaBancariaExcluida = pessoa.ContasBancarias.First(c => c.ContaBancariaID == contaBancariaIDExcluir);
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.True(contaBancariaExcluida.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, contaBancariaExcluida.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Cancelar_Conta_Bancária_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Conta_Bancária_Cancelada_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var pessoa = PessoaComContaBancariaAtiva();
            var contaBancariaIDExcluir = pessoa.ContasBancariasAtivas.First().ContaBancariaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarContaBancaria(pessoa.PessoaID, contaBancariaIDExcluir, _usuarioLogado);

            var contaBancariaExcluida = pessoa.ContasBancarias.First(c => c.ContaBancariaID == contaBancariaIDExcluir);
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.True(contaBancariaExcluida.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, contaBancariaExcluida.UsuarioAtualizacaoID);
        }

        private global::Domain.Logic.Entities.Cadastro.Pessoa PessoaComContaBancariaAtiva()
        {
            var banco = BancoBuilder
                .CriarUmNovoBanco()
                .ComBancoID(10)
                .ComCodigo("123")
                .ComNome("Banco")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComPessoaID(10)
                .ComAgenciaDigito("1")
                .ComAgenciaNumero("123")
                .ComBanco(banco)
                .ComContaDigito("2")
                .ComContaNumero("456")
                .ComContacaBancariaID(20)
                .ComTipoContaBancaria(EContaBancaria.Conta_Corrente)
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .Criar();
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .AdicionarContaBancaria(contaBancaria)
                .Criar();
        }
    }
}