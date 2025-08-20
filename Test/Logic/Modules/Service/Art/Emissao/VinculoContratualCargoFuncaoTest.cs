namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Em_Que_A_ART_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var art = service.InformarVinculoContratualCargoFuncao(1, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Realizado_O_Campo_EhAposteriori_Da_ART_Deve_Corresponder_Ao_Campo_EhAposteriori_Do_Vínculo_Contratual()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            vinculoContratualTela.EhAposteriori = false;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(vinculoContratualTela.EhAposteriori, art.EhAposteriori);
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Realizado_Os_Dados_Do_Vínculo_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            var vinculoContratualTela = VinculoContratualCargoFuncaoTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, vinculoContratualTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(vinculoContratualTela.TipoVinculoValorID, art.Contratantes.First().VinculoContratual.TipoVinculoValorID);
            Assert.AreEqual(vinculoContratualTela.DataInicio, art.Contratantes.First().VinculoContratual.DataInicio);
            Assert.AreEqual(vinculoContratualTela.PrevisaoTermino, art.Contratantes.First().VinculoContratual.PrevisaoTermino);
            Assert.AreEqual(vinculoContratualTela.DesignacaoCargoFuncao, art.Contratantes.First().VinculoContratual.DesignacaoCargoFuncao);
            Assert.AreEqual(vinculoContratualTela.UnidadeAdministrativaID, art.Contratantes.First().VinculoContratual.UnidadeAdministrativaID);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Cep, art.Contratantes.First().VinculoContratual.EnderecoArt.Cep);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Logradouro, art.Contratantes.First().VinculoContratual.EnderecoArt.Logradouro);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Bairro, art.Contratantes.First().VinculoContratual.EnderecoArt.Bairro);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Numero, art.Contratantes.First().VinculoContratual.EnderecoArt.Numero);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.MunicipioID, art.Contratantes.First().VinculoContratual.EnderecoArt.MunicipioID);
            Assert.AreEqual(vinculoContratualTela.EnderecoArt.Complemento, art.Contratantes.First().VinculoContratual.EnderecoArt.Complemento);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_País_Do_Endereço_Deve_Ser_Brasil()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPais.Brasil, (EPais)art.Contratantes.First().VinculoContratual.EnderecoArt.PaisID);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_A_Cidade_Do_Endereço_Deve_Ser_Nula()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().VinculoContratual.EnderecoArt.Cidade);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_Estado_Do_Endereço_Deve_Ser_Nulo()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().VinculoContratual.EnderecoArt.Estado);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_Passo_Atual_Deve_Ser_Passo_2_Vínculo_Contratual()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual, (EPassoArtCargoFuncao)art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_O_Maior_Passo_Deve_Ser_Passo_2_Vínculo_Contratual()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual, (EPassoArtCargoFuncao)art.MaiorPasso);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Vínculo_Contratual_Cargo_Função_Realizado_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_Passo_2_Vínculo_Contratual_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao();
            art.MaiorPasso = (int)EPassoArtCargoFuncao.Passo_3________Atividade_Técnica;
            art.MaiorPassoDescricao = EPassoArtCargoFuncao.Passo_3________Atividade_Técnica.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarVinculoContratualCargoFuncao(art.ArtID, VinculoContratualCargoFuncaoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private VinculoContratual VinculoContratualCargoFuncaoTela()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(100)
                .ComNome("Município")
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            return VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComTipoVinculo(ETipoVinculo.EMPREGADO)
                .ComDataInicio(Today)
                .ComPrevisaoTermino(Today.AddDays(30))
                .ComDesignacaoCargoFuncao("Designação Cargo/Função")
                .ComEnderecoArt(endereco)
                .Criar();
        }
        private Art ArtValidaParaContinuarEmissaoNoPassoVinculoContratualCargoFuncao()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(10)
                .ComArt(art)
                .Criar();

            art.Contratantes.Add(contratante);
            return art;
        }
    }
}