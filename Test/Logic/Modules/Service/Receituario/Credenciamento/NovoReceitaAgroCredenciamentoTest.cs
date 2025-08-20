namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class NovoReceitaAgroCredenciamentoTest : BaseReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Não_Informar_PessoID_Retornar_Quebra_De_Regra()
        {
            var pessoa = Service.Novo(0, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_PessoID_Que_Ja_Possua_Credenciamento_Retornar_Quebra_De_Regra()
        {
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(true);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_PessoID_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Uma_Pessoa_Fisica_Que_Não_E_Profissional_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var pf = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                .ComCpfCnpj("71377182134")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComUsuarioCadastroID(5)
                .Criar()).Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pf);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Um_Profissional_Do_Sistema_Que_Não_Emite_RA_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(20)
                .ComNome("Profissional Sistema")
                .ComCpf("87816168306")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissionalSistema);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Um_Profissional_Do_Sistema_Que_Satisfacam_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(20)
                .ComNome("Profissional Sistema")
                .ComCpf("87816168306")
                .ComTituloQueEmiteRA()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissionalSistema);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Um_Profissional_Do_Sistema_Verificar_Se_O_Mesmo_Foi_Adicionado_Na_Colecao_De_Profissionais()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(20)
                .ComNome("Profissional Sistema")
                .ComCpf("87816168306")
                .ComTituloQueEmiteRA()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissionalSistema);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.True(pessoa.Profissionais.Any(x => x.ProfissionalSistemaID == profissionalSistema.PessoaID));
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Um_Profissional_Do_Sistema_Verificar_Se_O_Mesmo_Foi_Adicionado_Na_Colecao_De_Profissionais_Com_Situação_Ativa()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(20)
                .ComNome("Profissional Sistema")
                .ComCpf("87816168306")
                .ComTituloQueEmiteRA()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissionalSistema);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.True(pessoa.Profissionais.Any(x => x.ProfissionalSistemaID == profissionalSistema.PessoaID && x.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO));
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Uma_Pessoa_Juridica_Que_Satisfacam_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var pj = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("71377182134")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(5)
                .Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pj);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Uma_Pessoa_Juridica_Verificar_Que_Não_Ha_Profissionais_Na_Colecao()
        {
            var pj = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("71377182134")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(5)
                .Criar();
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pj);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.AreEqual(0, pessoa.Profissionais.Count);
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Uma_Pessoa_Juridica_Ja_Possua_Usuario_Wbs_Verificar_Se_Foi_Mantido_O_Mesmo_Usuario()
        {
            var pj = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("64730847000104")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(5)
                .Criar();
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .ComCpfCnpj("64730847000104")
                .ComPessoaID(5)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(1)
                .ComUsuarioWbsID(23)
                .Criar();
            pj.UsuarioWbs = new List<UsuarioWbs> { usuarioWbs };
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pj);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.AreEqual(pessoa.UsuarioWbs.UsuarioWbsID, usuarioWbs.UsuarioWbsID, usuarioWbs.ObterMensagensPorExtenso());
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Novo_Credenciamento_E_Informar_De_Uma_Pessoa_Juridica_Ja_Possua_Usuario_Wbs_Verificar_Verificar_Se_Url_Do_Receituario_Foi_Adicionada()
        {
            var pj = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("64730847000104")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(5)
                .Criar();
            var usuarioWbsUrl = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUrl("url")
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(2)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComChaveDeAcesso(Guid.NewGuid())
                .AdicionarUrl(usuarioWbsUrl)
                .ComSituacao(ESituacao.ATIVO)
                .ComCpfCnpj("64730847000104")
                .ComPessoaID(5)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(1)
                .ComUsuarioWbsID(23)
                .Criar();
            pj.UsuarioWbs = new List<UsuarioWbs> { usuarioWbs };
            Repository.Setup(x => x.ExisteCredenciamentoAtivoParaPessoa(It.IsAny<int>())).Returns(false);
            PessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pj);

            var pessoa = Service.Novo(1, UsuarioLogado);

            Assert.True(pessoa.UsuarioWbs.Urls.Count == 3, usuarioWbs.ObterMensagensPorExtenso());
            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }
    }
}