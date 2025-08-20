namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Excluido = true;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.ProfissionalID++;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Em_Que_A_ART_Seja_De_Multipla_Mensal_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_Em_Que_A_ART_Não_Possuia_Nenhum_Contratante_A_ART_Deve_Possuir_Contratante()
        {
            var art = ArtValidaParaContinuarEmissao();

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.Any());
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_Os_Dados_Do_Contratante_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            var contratanteTela = ContratanteArtTela();

            art.InformarDadosContratante(contratanteTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.Any(c => c.CpfCnpjContratante == contratanteTela.CpfCnpjContratante
                && c.NomeContratante == contratanteTela.NomeContratante
                && c.TipoContratanteValorID == contratanteTela.TipoContratanteValorID
                && c.EnderecoArt.PaisID == contratanteTela.EnderecoArt.PaisID
                && c.EnderecoArt.Cep == contratanteTela.EnderecoArt.Cep
                && c.EnderecoArt.Logradouro == contratanteTela.EnderecoArt.Logradouro
                && c.EnderecoArt.Bairro == contratanteTela.EnderecoArt.Bairro
                && c.EnderecoArt.Numero == contratanteTela.EnderecoArt.Numero
                && c.EnderecoArt.Cidade == contratanteTela.EnderecoArt.Cidade
                && c.EnderecoArt.MunicipioID == contratanteTela.EnderecoArt.MunicipioID
                && c.EnderecoArt.Estado == contratanteTela.EnderecoArt.Estado
                && c.EnderecoArt.Complemento == contratanteTela.EnderecoArt.Complemento
                && c.EnderecoArt.CoordenadaGeografica?.Latitude == contratanteTela.EnderecoArt.CoordenadaGeografica?.Latitude
                && c.EnderecoArt.CoordenadaGeografica?.Longitude == contratanteTela.EnderecoArt.CoordenadaGeografica?.Longitude));
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_Em_Que_A_ART_Já_Possua_Contratante_Os_Dados_Do_Contratante_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Contratantes.Add(ContratanteArtTela());
            var contratanteTela = ContratanteArtTela();
            contratanteTela.TipoContratanteValorID = ETipoContratante.PESSOA_FÍSICA;
            contratanteTela.CpfCnpjContratante = "88286937384";

            art.InformarDadosContratante(contratanteTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Contratantes.Any(c => c.CpfCnpjContratante == contratanteTela.CpfCnpjContratante
                && c.NomeContratante == contratanteTela.NomeContratante
                && c.TipoContratanteValorID == contratanteTela.TipoContratanteValorID
                && c.EnderecoArt.PaisID == contratanteTela.EnderecoArt.PaisID
                && c.EnderecoArt.Cep == contratanteTela.EnderecoArt.Cep
                && c.EnderecoArt.Logradouro == contratanteTela.EnderecoArt.Logradouro
                && c.EnderecoArt.Bairro == contratanteTela.EnderecoArt.Bairro
                && c.EnderecoArt.Numero == contratanteTela.EnderecoArt.Numero
                && c.EnderecoArt.Cidade == contratanteTela.EnderecoArt.Cidade
                && c.EnderecoArt.MunicipioID == contratanteTela.EnderecoArt.MunicipioID
                && c.EnderecoArt.Estado == contratanteTela.EnderecoArt.Estado
                && c.EnderecoArt.Complemento == contratanteTela.EnderecoArt.Complemento
                && c.EnderecoArt.CoordenadaGeografica?.Latitude == contratanteTela.EnderecoArt.CoordenadaGeografica?.Latitude
                && c.EnderecoArt.CoordenadaGeografica?.Longitude == contratanteTela.EnderecoArt.CoordenadaGeografica?.Longitude));
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_Em_Que_A_ART_Seja_De_Cargo_Função_O_País_Do_Endereço_Deve_Ser_Brasil()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPais.Brasil, (EPais)art.Contratantes.First().EnderecoArt.PaisID);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_Em_Que_A_ART_Seja_De_Cargo_Função_A_Cidade_Do_Endereço_Deve_Ser_Nula()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().EnderecoArt.Cidade);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_Em_Que_A_ART_Seja_De_Cargo_Função_O_Estado_Do_Endereço_Deve_Ser_Nulo()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().EnderecoArt.Estado);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_De_Cargo_Função_O_Passo_Atual_Deve_Ser_Passo_1_Dados_Do_Contratante()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante, (EPassoArtCargoFuncao)art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_De_Cargo_Função_O_Maior_Passo_Deve_Ser_Passo_1_Dados_Do_Contratante()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante, (EPassoArtCargoFuncao)art.MaiorPasso);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_De_Cargo_Função_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_Passo_1_Dados_Do_Contratante_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual;
            art.MaiorPassoDescricao = EPassoArtCargoFuncao.Passo_2________Vínculo_Contratual.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_De_Obra_Serviço_O_Passo_Atual_Deve_Ser_Passo_3_Dados_Do_Contratante()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_3________Dados_do_Contratante, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_3________Dados_do_Contratante.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_De_Obra_Serviço_O_Maior_Passo_Deve_Ser_Passo_3_Dados_Do_Contratante()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_3________Dados_do_Contratante, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_3________Dados_do_Contratante.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Do_Contratante_Realizado_De_Obra_Serviço_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_Passo_3_Dados_Do_Contratante_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço;
            art.MaiorPassoDescricao = EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;

            art.InformarDadosContratante(ContratanteArtTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private ContratanteArt ContratanteArtTela()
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
            return ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArtID(10)
                .ComCpfCnpjContratante("55481011000122")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                .ComEndereco(endereco)
                .Criar();
        }
    }
}