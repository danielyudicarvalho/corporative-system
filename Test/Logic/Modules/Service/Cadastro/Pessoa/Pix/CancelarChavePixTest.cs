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
        public void Dado_Cancelar_Chave_Pix_Em_Que_A_Pessoa_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var pessoa = _service.CancelarChavePix(1, string.Empty, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Chave_Pix_Que_Não_Pertença_A_Pessoa_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaComChavePixAtiva();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarChavePix(pessoa.PessoaID, $"{pessoa.ChavesPix.First().Chave}12313132", _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Chave_Pix_Que_Já_Esteja_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaComChavePixAtiva();
            pessoa.ChavesPix.ToList().ForEach(c => c.SituacaoValorID = ESituacaoChavePix.CANCELADA);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarChavePix(pessoa.PessoaID, pessoa.ChavesPix.First().Chave, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Chave_Pix_Realizada_O_Campo_SituaçãoValorID_Da_Chave_Pix_Cancelada_Deve_Ser_Cancelada()
        {
            var pessoa = PessoaComChavePixAtiva();
            var chave = pessoa.ChavesPix.First().Chave;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarChavePix(pessoa.PessoaID, chave, _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoChavePix.CANCELADA, pessoa.ChavesPix.First(c => c.Chave == chave).SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Chave_Pix_Realizada_O_Campo_DataAtualizacao_Da_Chave_Pix_Cancelada_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var pessoa = PessoaComChavePixAtiva();
            var chave = pessoa.ChavesPix.First().Chave;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarChavePix(pessoa.PessoaID, chave, _usuarioLogado);

            var contaBancariaExcluida = pessoa.ChavesPix.First(c => c.Chave == chave);
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.True(contaBancariaExcluida.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, contaBancariaExcluida.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Cancelar_Chave_Pix_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Chave_Pix_Cancelada_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var pessoa = PessoaComChavePixAtiva();
            var chave = pessoa.ChavesPix.First().Chave;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.CancelarChavePix(pessoa.PessoaID, chave, _usuarioLogado);

            var contaBancariaExcluida = pessoa.ChavesPix.First(c => c.Chave == chave);
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.True(contaBancariaExcluida.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, contaBancariaExcluida.UsuarioAtualizacaoID);
        }

        private global::Domain.Logic.Entities.Cadastro.Pessoa PessoaComChavePixAtiva()
        {
            var chavePix = ChavePixBuilder
                .CriarUmaNovaChavePix()
                .ComChave("chave_email@gmail.com")
                .ComTipo(ETipoChavePix.E___mail)
                .ComSituacao(ESituacaoChavePix.ATIVA)
                .Criar();
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .AdicionarChavePix(chavePix)
                .Criar();
        }
    }
}