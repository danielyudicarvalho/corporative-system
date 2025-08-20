namespace Test.Logic.Modules.Domain.Art
{
    using System;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using Test.Logic.Builders.Art;

    [TestFixture]
    public class VinculoContratualTest
    {

        [Test]
        public void Ao_Clonar_O_VinculoContratual_DataInicio_Devem_Corresponder_Ao_Original()
        {
            var original = VinculoContratualValido();
            var clone = original.Clone();

            Assert.AreEqual(original.DataInicio, clone.DataInicio);
        }

        [Test]
        public void Ao_Clonar_O_VinculoContratual_DesignacaoCargoFuncao_Devem_Corresponder_Ao_Original()
        {
            var original = VinculoContratualValido();
            var clone = original.Clone();

            Assert.AreEqual(original.DesignacaoCargoFuncao, clone.DesignacaoCargoFuncao);
        }

        [Test]
        public void Ao_Clonar_O_VinculoContratual_PrevisaoTermino_Devem_Corresponder_Ao_Original()
        {
            var original = VinculoContratualValido();
            var clone = original.Clone();

            Assert.AreEqual(original.PrevisaoTermino, clone.PrevisaoTermino);
        }

        [Test]
        public void Ao_Clonar_O_VinculoContratual_TipoVinculoValorID_Devem_Corresponder_Ao_Original()
        {
            var original = VinculoContratualValido();
            var clone = original.Clone();

            Assert.AreEqual(original.TipoVinculoValorID, clone.TipoVinculoValorID);
        }

        [Test]
        public void Ao_Clonar_O_VinculoContratual_UnidadeAdministrativaID_Devem_Corresponder_Ao_Original()
        {
            var original = VinculoContratualValido();
            var clone = original.Clone();

            Assert.AreEqual(original.UnidadeAdministrativaID, clone.UnidadeAdministrativaID);
        }

        [Test]
        public void Ao_Clonar_O_VinculoContratual_Endereco_Devem_Corresponder_Ao_Original()
        {
            var original = VinculoContratualValido();
            var clone = original.Clone();

            Assert.AreEqual(original.EnderecoArt.Bairro, clone.EnderecoArt.Bairro);
            Assert.AreEqual(original.EnderecoArt.Cep, clone.EnderecoArt.Cep);
            Assert.AreEqual(original.EnderecoArt.Cidade, clone.EnderecoArt.Cidade);
            Assert.AreEqual(original.EnderecoArt.Complemento, clone.EnderecoArt.Complemento);
            Assert.AreEqual(original.EnderecoArt.Estado, clone.EnderecoArt.Estado);
            Assert.AreEqual(original.EnderecoArt.Logradouro, clone.EnderecoArt.Logradouro);
            Assert.AreEqual(original.EnderecoArt.MunicipioID, clone.EnderecoArt.MunicipioID);
            Assert.AreEqual(original.EnderecoArt.Numero, clone.EnderecoArt.Numero);
            Assert.AreEqual(original.EnderecoArt.PaisID, clone.EnderecoArt.PaisID);

        }


        private VinculoContratual VinculoContratualValido()
        {
            return VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComDataInicio(DateTime.Today)
                .ComDesignacaoCargoFuncao("Teste")
                .ComPrevisaoTermino(DateTime.Today.AddYears(5))
                .ComTipoVinculo(ETipoVinculo.EMPREGADO_PÚBLICO)
                .ComUnidadeAdministrativaID(5)
                .ComEnderecoArt(EnderecoArtBuilder
                    .CriarUmNovoEndereco()
                    .ComMunicipioID(1)
                    .ComBairro("bairro")
                    .ComCep("79072246")
                    .ComCidade("cidade")
                    .ComComplemento("complemento")
                    .ComEnderecoArtID(1)
                    .ComEstado("estado")
                    .ComLogradouro("logradouro")
                    .ComNumero("123")
                    .ComPaisID((int)EPais.Brasil)
                    .Criar())
                .Criar();
        }

    }
}
