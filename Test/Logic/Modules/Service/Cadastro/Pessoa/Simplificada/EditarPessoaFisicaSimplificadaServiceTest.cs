namespace Test.Logic.Modules.Service.Cadastro.Pessoa.Simplificada
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro.Pessoa.Simplificada;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class EditarPessoaFisicaSimplificadaServiceTest
    {
        private readonly IPessoaSimplificadaService _service;
        private readonly Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 1, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
        private const string AntigoEmail = "antigo@email.com.br";

        public EditarPessoaFisicaSimplificadaServiceTest()
        {
            var pessoaRepository = new Mock<IPessoaRepository>();
            var pessoaService = new Mock<IPessoaService>();
            var usuarioService = new Mock<IUsuarioService>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            pessoaService.Setup(x => x.GerarLogEmail(It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Pessoa { EhValido = true });
            _pessoaFisicaRepository.Setup(x => x.Atualizar(It.IsAny<PessoaFisica>())).Returns(true);
            usuarioService.Setup(x => x.NovoUsuarioLeigo(It.IsAny<int>(), EOrigemCadastro.ECrea, It.IsAny<UsuarioLogado>())).Returns(new Usuario());

            _service = new PessoaSimplificadaService(pessoaRepository.Object, usuarioService.Object, _pessoaFisicaRepository.Object, pessoaService.Object);
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Simplificada_E_Não_Informar_A_Pessoa_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = _service.EditarPF(null, true, _usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Simplificada_E_Não_For_Possível_Obter_Na_Base_De_dados_Retornar_Quebra_De_Regra()
        {
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pessoaFisica = _service.EditarPF(PessoaTeste(), true, _usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Simplificada_Que_E_Profissional_E_Alterar_O_Email_Deve_Gerar_Log_Email_E_Não_Alterar_O_Mesmo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(5)
                .ComNome("Prof Teste")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            profissional.Email = "antigo@email.com.br";
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissional);

            var pessoaFisica = _service.EditarPF(PessoaTeste(), false, _usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(AntigoEmail, pessoaFisica.Email);
            Assert.True(!string.IsNullOrEmpty(pessoaFisica.NovoEmail));
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Simplificada_Que_E_Funcionario_Do_CREA_E_Alterar_O_Email_Deve_Gerar_Log_Email_E_Não_Alterar_O_Mesmo()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.Email = AntigoEmail;
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            pessoaFisica.PessoasAreas.Add(new PessoaArea { CargoID = (int)ECargo.AGENTE_FISCAL, AreaID = 1 });
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);

            pessoaFisica = _service.EditarPF(PessoaTeste(), false, _usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(AntigoEmail, pessoaFisica.Email);
            Assert.True(!string.IsNullOrEmpty(pessoaFisica.NovoEmail));
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Com_Email_Que_Ja_Exista_Na_Base_De_Dados_Para_Outra_Pessoa_Retornar_Quebra_De_Regra()
        {
            var pessoaFisicaPorEmail = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .Criar();
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>())).Returns(pessoaFisicaPorEmail);

            pessoaFisica = _service.EditarPF(PessoaTeste(), true, _usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_E_Informar_Um_Endereco_Invalido_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            pessoaFisica.Enderecos.Clear();
            var pessoaCadastro = PessoaTeste();
            pessoaCadastro.Enderecos.First().TipoEnderecoValorID = 0;
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisicaRet = _service.EditarPF(pessoaCadastro, true, _usuarioLogado);

            Assert.False(pessoaFisicaRet.EhValido, pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.False(pessoaFisicaRet.Enderecos.Any(), pessoaFisicaRet.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_E_Informar_Um_Telefone_Invalido_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            var pessoaCadastro = PessoaTeste();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD("1")
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaCadastro.Telefones.Add(telefone);
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisicaRet = _service.EditarPF(pessoaCadastro, true, _usuarioLogado);

            Assert.False(pessoaFisicaRet.EhValido, pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.False(pessoaFisicaRet.Telefones.Any(), pessoaFisicaRet.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Que_Atenda_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            pessoaFisica = _service.EditarPF(PessoaTeste(), true, _usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Que_Não_Tinha_Endereco_Verificar_Se_Endereco_Foi_Gravado()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            pessoaFisica.Enderecos.Clear();
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisicaRet = _service.EditarPF(PessoaTeste(), true, _usuarioLogado);

            Assert.True(pessoaFisicaRet.EhValido, pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.True(pessoaFisicaRet.Enderecos.Any(), pessoaFisicaRet.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_E_Trocar_O_Endereco_Verificar_Se_Endereco_Novo_Foi_Gravado_E_O_Antigo_Removido()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            pessoaFisica.Enderecos.First().EnderecoID = 15;
            pessoaFisica.Enderecos.First().Cep = "79051300";
            _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisicaRet = _service.EditarPF(PessoaTeste(), true, _usuarioLogado);

            Assert.True(pessoaFisicaRet.EhValido, pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.True(pessoaFisicaRet.Enderecos.Any(x => x.EnderecoID == 0), pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.True(pessoaFisicaRet.Enderecos.Any(x => x.EnderecoID == 15 && x.SituacaoValorID == ESituacaoEndereco.EXCLUÍDO), pessoaFisicaRet.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_Que_Não_Tinha_Telefone_Verificar_Se_Telefone_Foi_Gravado()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD("67")
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            var pessoaCadastro = PessoaTeste();
            pessoaCadastro.Telefones.Add(telefone); _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisicaRet = _service.EditarPF(pessoaCadastro, true, _usuarioLogado);

            Assert.True(pessoaFisicaRet.EhValido, pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.True(pessoaFisicaRet.Telefones.Any(), pessoaFisicaRet.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Pessoa_Fisica_E_Trocar_O_Telefone_Verificar_Se_Endereco_Novo_Foi_Gravado_E_O_Antigo_Removido()
        {
            var pessoaFisica = PessoaTeste();
            pessoaFisica.SituacaoValorID = ESituacaoPessoa.ATIVO;
            var telefone1 = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("8888888888")
                .ComDDD("55")
                .ComSituacao(ESituacaoTelefone.ATIVO)
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            telefone1.TelefoneID = 55;
            pessoaFisica.Telefones.Add(telefone1);
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD("67")
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            var pessoaCadastro = PessoaTeste();
            pessoaCadastro.Telefones.Add(telefone); _pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaFisica);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisicaRet = _service.EditarPF(pessoaCadastro, true, _usuarioLogado);

            Assert.True(pessoaFisicaRet.EhValido, pessoaFisicaRet.ObterMensagensPorExtenso());
            Assert.True(pessoaFisicaRet.Telefones.Any(x => x.SituacaoValorID == ESituacaoTelefone.EXCLUÍDO));
            Assert.True(pessoaFisicaRet.Telefones.Any(x => x.SituacaoValorID == ESituacaoTelefone.ATIVO));
            Assert.True(pessoaFisicaRet.Telefones.Any(x => x.DDD.Equals("67")), pessoaFisicaRet.ObterMensagensPorExtenso());
        }

        private PessoaFisica PessoaTeste()
        {
            var endereco = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComNumero("15545")
                .ComMunicipioID(154848)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("71377182134")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .AdicionarEndereco(endereco)
                .ComUsuarioCadastroID(5)
                .ComPessoaID(5)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
        }
    }
}