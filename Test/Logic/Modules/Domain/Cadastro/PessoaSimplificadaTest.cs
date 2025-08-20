using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;
using NUnit.Framework;
using Test.Logic.Builders.Cadastro;
using Test.Logic.Builders.Cadastro.Endereco;

namespace Test.Logic.Modules.Domain.Cadastro
{
   [TestFixture]
    public class PessoaSimplificadaTest
    {
        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_O_Campo_CpfCnpj_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.CpfCnpj = null;
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido,pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_O_Campo_Nome_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.Nome = null;
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_O_Campo_Email_Estiver_Incorreto_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.Email = "fdafs";
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_O_Campo_Situação_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.SituacaoValorID = 0;
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_O_Campo_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.UsuarioCadastroID = 0;
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_Não_Possuir_Endereco_De_Correspondencia_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.Enderecos.First().TipoEnderecoValorID = 0;
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_O_Endereco_De_Correspondencia_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.Enderecos.First().Logradouro = null;
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_ValidarPessoaSimplificada_E_Atenda_Todas_As_Regras_Retornar_Sucesso()
        {
            var pessoa = PessoaTeste();
            pessoa.ValidarCadastroPessoaSimplificada();

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        private Pessoa PessoaTeste()
        {
            

            return PessoaBuilder.CriarUmaNovaPessoa()
                .ComCpfCnpj("71377182134")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .AdicionarEndereco(EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComNumero("15545")
                .ComMunicipioID(154848)
                .ComPaisID((int)EPais.Brasil)
                .Criar())
                .ComUsuarioCadastroID(5)
                .Criar();
        }
    }
}
