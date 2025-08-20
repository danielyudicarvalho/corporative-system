namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest : BaseDomainTest
    {
        private const string _numeroArt = "13155489566566";

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_Em_Que_O_Tipo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.TipoArtValorID = 0;

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_Em_Que_O_Profissional_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.TipoArtValorID = 0;

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_De_Um_Profissional_Que_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_De_Um_Profissional_Que_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_De_Um_Profissional_Que_Não_Possua_Título_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.Profissional.Titulos.Clear();

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_De_Um_Profissional_Que_Possua_Título_Válido_Sem_Instituição_De_Ensino_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.Profissional.Titulos.ToList().ForEach(titulo => titulo.InstituicaoCursoID = null);

            art.EstadoValidoEmitir();

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_Em_Que_Nenhum_Título_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.Titulos.Clear();

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_Em_Que_A_Quantidade_De_Títulos_Seja_Diferente_Da_Quantidade_De_Títulos_Validos_Do_Profissional_Do_Sistema_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaEmissao();
            art.Titulos.Remove(art.Titulos.Last());

            art.EstadoValidoEmitir();

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Emitir_ART_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Deve_Retornar_Sucesso()
        {
            var art = ArtValidaParaEmissao();

            art.EstadoValidoEmitir();

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private Art ArtValidaParaEmissao()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaEmissao();
            var tituloProfissionalSuperior = TituloProfissionalArtBuilder
                .CriarUmNovoTituloProfissionalArt()
                .ComProfissionalTitulo(profissionalSistema.Titulos.First())
                .Criar();
            var tituloProfissionalTecnico = TituloProfissionalArtBuilder
                .CriarUmNovoTituloProfissionalArt()
                .ComProfissionalTitulo(profissionalSistema.Titulos.Last())
                .Criar();
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarTituloProfissional(tituloProfissionalSuperior)
                .AdicionarTituloProfissional(tituloProfissionalTecnico)
                .ComProfissional(profissionalSistema)
                .Criar();
        }
        private ProfissionalSistema ProfissionalSistemaValidoParaEmissao()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("31636767400")
                .ComNome("Pessoa")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComEmail("email@gmail.com")
                .ComTelefoneCelular()
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComRg("9999999")
                .ComOrgaoEmissorID(10)
                .ComUfRG(EUF.MS)
                .ComDataEmissaoRG(Today.AddYears(-15))
                .ComDataNascimento(Today.AddYears(-17))
                .ComPaisNacionalidade(EPais.Estados_Unidos)
                .ComPaisNaturalidade(EPais.Estados_Unidos)
                .ComNaturalidade("naturalidade")
                .ComNomeMae("Mãe")
                .ComNomePai("Pai")
                .ComSexo(ETipoSexo.MASCULINO)
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComTipoSanguineo(ETipoSanguineo.AB)
                .ComFatorRH(EFatorRH.NEGATIVO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .Criar();
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComRegistroNacionalProfissional("123456")
                .ComNumeroDeRegistro("123456")
                .ComUfRegistro(EUF.MS)
                .AdicionarPessoaFisica(pessoaFisica)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
        }
        private Art ArtValidaParaContinuarEmissao()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComProfissional(ProfissionalSistemaValidoParaEmissao())
                .ComArtID(10)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComSituacao(ESituacaoART.PENDENTE)
                .Criar();
        }
    }
}