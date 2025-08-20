namespace Test.Logic.Modules.Service.Cadastro.Pessoa.Simplificada
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaJuridica;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro.Pessoa.Simplificada;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class PessoaSimplificadaServiceTest
    {
        private readonly IPessoaSimplificadaService _service;
        private readonly Mock<IPessoaRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado;

        public PessoaSimplificadaServiceTest()
        {
            var pessoaService = new Mock<IPessoaService>();
            _usuarioLogado = new UsuarioLogado { CPF = "33256190537", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IPessoaRepository>();
            var usuarioService = new Mock<IUsuarioService>();
            var pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            ConfigurarMock();

            _service = new PessoaSimplificadaService(_repository.Object, usuarioService.Object, pessoaFisicaRepository.Object, pessoaService.Object);
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Cnpj_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.CpfCnpj = string.Empty;
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Cnpj_Informado_Seja_Inválido_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.CpfCnpj = "99999999999999";
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Email_Informado_Seja_Inválido_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Email = "email";
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Email_Informado_Já_Esteja_Cadastrado_Não_Deve_Permitir_Incluir()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .Criar();
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Email = "email@gmail.com";
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>())).Returns(pessoa);

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Nome_Fantasia_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Nome = string.Empty;
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_A_Razão_Social_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.RazaoSocial = string.Empty;
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Enderecos = new List<Endereco>();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Cep_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Cep = string.Empty);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Bairro_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Bairro = string.Empty);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Logradouro_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Logradouro = string.Empty);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Numero_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Numero = string.Empty);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_MunicipioID_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.MunicipioID = 0);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Com_Telefone_E_O_Numero_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                //.ComNumero("999999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Com_Telefone_E_O_DDD_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                //.ComDDD(ECodigoDDD._67.Descricao())
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Com_Telefone_E_O_Tipo_Do_Telefone_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                //.ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Em_Que_O_Cnpj_Já_Esteja_Cadastrado_Não_Deve_Permitir_Incluir()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(true);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Inclusão_Realizada_O_Campo_SituaçãoValorID_Deve_Ser_Ativo()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPessoa.ATIVO, (ESituacaoPessoa)pessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Inclusão_Realizada_O_Campo_TipoEmpresaValorID_Deve_Ser_Leigo()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoEmpresa.Leigo, (ETipoEmpresa)pessoaJuridica.TipoEmpresaValorID);
        }

        [Test]
        public void Dada_Uma_Inclusão_Realizada_A_Pessoa_Jurídica_Deve_Possuir_Endereço_De_Correspondência_Ativo()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.PossuiEnderecoCorrespondenciaAtivo());
        }

        [Test]
        public void Dada_Uma_Inclusão_Com_Telefone_Realizada_A_Pessoa_Jurídica_Deve_Possuir_Telefone()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD("67")
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.Telefones.Any());
        }

        [Test]
        public void Dada_Uma_Inclusão_Realizada_O_Campo_UsuarioCadastroID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, pessoaJuridica.UsuarioCadastroID);
        }

        [Test]
        public void Dada_Uma_Inclusão_Realizada_O_Campo_DataCadastro_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var pessoaJuridica = PessoaJuridicaValidaParaInclusao();
            _repository.Setup(_ => _.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaJuridica = _service.NovaPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, pessoaJuridica.DataCadastro.Date);
        }

        private void ConfigurarMock()
        {
            _repository.Setup(_ => _.Inserir(It.IsAny<Pessoa>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<Pessoa>())).Returns(true);
        }
        private PessoaJuridica PessoaJuridicaValidaParaInclusao()
        {
            var endereco = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComMunicipioID(10)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .Criar();
            return PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("57847898000155")
                .ComNome("Nome Fantasia")
                .ComRazaoSocial("Razão Social")
                .AdicionarEndereco(endereco)
                .Criar();
        }
    }
}