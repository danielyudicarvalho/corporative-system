using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro.PF;
using NUnit.Framework;
using Test.Logic.Builders.Cadastro;
using Test.Logic.Builders.Cadastro.Endereco;
using Test.Logic.Builders.Cadastro.PessoaFisica;

namespace Test.Logic.Modules.Domain.Cadastro.PF
{
    [TestFixture]
    public class PessoaFisicaSimplificadaTest
    {
        [Test]
        public void Ao_Invocar_ValidarPessoaFisicaSimplificada_E_O_Campo_Cpf_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.CpfCnpj = null;
            pessoa.ValidarPessoaFisicaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaFisicaSimplificada_E_O_Campo_Cpf_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaTeste();
            pessoa.CpfCnpj = "5454";
            pessoa.ValidarPessoaFisicaSimplificada();

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_ValidarPessoaFisicaSimplificada_E_Atenda_Todas_As_Regras_Retornar_Sucesso()
        {
            var pessoa = PessoaTeste();
            pessoa.ValidarPessoaFisicaSimplificada();

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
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

            return PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                    .ComCpfCnpj("71377182134")
                    .ComEmail("teste@teste.com")
                    .ComNome("Marcelo teste")
                    .ComSituacao(ESituacaoPessoa.ATIVO)
                    .AdicionarEndereco(endereco)
                    .ComUsuarioCadastroID(5)
                    .Criar()).Criar();
        }
    }
}
