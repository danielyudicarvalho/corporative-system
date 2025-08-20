namespace Test.Logic.Modules.Service.Cadastro
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Financeiro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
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
        public void Dado_Adicionar_Chave_Pix_Em_Que_A_Pessoa_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var pessoa = _service.AdicionarChavePix(ChavePixTela(), _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_A_Chave_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.Chave = string.Empty;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_Email_E_A_Chave_Seja_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.E___mail;
            chavePix.Chave = "email@";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_CPF_E_A_Pessoa_Seja_PJ_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.CPF__CNPJ;
            chavePix.Chave = "58377107872";
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComPessoaID(10)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaJuridica);

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_CPF_E_A_Chave_Seja_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.CPF__CNPJ;
            chavePix.Chave = "00725921800";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_CNPJ_E_A_Pessoa_Seja_PF_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.CPF__CNPJ;
            chavePix.Chave = "81877183000120";
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_CNPJ_E_A_Chave_Seja_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.CPF__CNPJ;
            chavePix.Chave = "00126236000100";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_Telefone_E_A_Chave_Seja_Invalida_Por_DDD_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.Telefone;
            chavePix.Chave = "00999999999";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_O_Tipo_Da_Chave_Seja_Telefone_E_A_Chave_Seja_Invalida_Por_Número_Deve_Retornar_Quebra_De_Regra()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.Telefone;
            chavePix.Chave = $"{ECodigoDDD._67.Descricao()}99";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Em_Que_A_Pessoa_Já_Possua_A_Chave_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaSemChavePixAtiva();
            var chavePix = ChavePixTela();
            var chavePixAtiva = ChavePixBuilder
                .CriarUmaNovaChavePix()
                .ComChave(chavePix.Chave)
                .ComSituacao(ESituacaoChavePix.ATIVA)
                .Criar();
            pessoa.ChavesPix.Add(chavePixAtiva);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoa);

            pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Realizada_O_Campo_SituaçãoValorID_Da_Última_Chave_Pix_Adicionada_Deve_Ser_Ativa()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(ChavePixTela(), _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoChavePix.ATIVA, pessoa.ChavesPix.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Realizada_O_Campo_DataCadastro_Da_Última_Chave_Pix_Adicionada_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(ChavePixTela(), _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, pessoa.ChavesPix.Last().DataCadastro.Date);
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Realizada_O_Campo_UsuarioCadastroID_Da_Última_Chave_Pix_Adicionada_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaSemChavePixAtiva());

            var pessoa = _service.AdicionarChavePix(ChavePixTela(), _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, pessoa.ChavesPix.Last().UsuarioCadastroID);
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Realizada_Em_Que_O_Tipo_Da_Chave_Seja_CPF_A_Chave_Deve_Corresponder_Ao_CPF_Da_Pessoa()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.CPF__CNPJ;
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .Criar();
            pessoaFisica.CpfCnpj = "58377107872";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Cpf, pessoa.ChavesPixAtivas.Last().Chave);
        }

        [Test]
        public void Dado_Adicionar_Chave_Pix_Realizada_Em_Que_O_Tipo_Da_Chave_Seja_CNPJ_A_Chave_Deve_Corresponder_Ao_CNPJ_Da_Pessoa()
        {
            var chavePix = ChavePixTela();
            chavePix.TipoValorID = ETipoChavePix.CPF__CNPJ;
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("59001288000161")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaJuridica);

            var pessoa = _service.AdicionarChavePix(chavePix, _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaJuridica.CpfCnpj, pessoa.ChavesPixAtivas.Last().Chave);
        }

        private ChavePix ChavePixTela()
        {
            return ChavePixBuilder
                .CriarUmaNovaChavePix()
                .ComChave("email_chave@gmail.com")
                .ComTipo(ETipoChavePix.E___mail)
                .Criar();
        }
        private global::Domain.Logic.Entities.Cadastro.Pessoa PessoaSemChavePixAtiva()
        {
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .Criar();
        }
    }
}