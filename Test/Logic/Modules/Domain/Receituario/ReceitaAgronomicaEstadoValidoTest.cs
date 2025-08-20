using Test.Logic.Builders.Art;

namespace Test.Logic.Modules.Domain.Receituario
{
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Receituario;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.Endereco;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Receituario.ReceitaAgronomica;
    using static System.DateTime;

    [TestFixture]
    public partial class ReceitaAgronomicaTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ProfissionaID_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ProfissionalID = 0;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor = null;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_CpfCnpj_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.CpfCnpj = string.Empty;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_CpfCnpj_Invalido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.CpfCnpj = "3232";

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_Nome_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.Nome = string.Empty;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_Propriedade_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.Propriedade = string.Empty;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_Localizacao_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.Localizacao = string.Empty;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_MunicipioID_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.MunicipioID = 0;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgronomicaProdutor_InscricaoEstadual_Invalida_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.ReceitaAgronomicaProdutor.InscricaoEstadual = "56454";

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Sem_Recomendacoes_Tecnicas_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.RecomendacoesTecnicas.Clear();

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_Mais_De_Três_Recomendacoes_Tecnicas_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.RecomendacoesTecnicas.Add(ObterRecomendacaoTeste());
            receita.RecomendacoesTecnicas.Add(ObterRecomendacaoTeste());
            receita.RecomendacoesTecnicas.Add(ObterRecomendacaoTeste());

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_Recomendacoes_Tecnicas_Invalidas_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.RecomendacoesTecnicas.First().Observacao = null;
            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_LocalDescarteEmbalagemID_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.LocalDescarteEmbalagemID = null;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_LocalDescarteEmbalagemID_Preenchido_Com_Zero_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.LocalDescarteEmbalagemID = 0;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_CulturaIDIAGRO_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.CulturaIDIAGRO = 0;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_CulturaDescricao_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var receita = ReceitaTeste();
            receita.CulturaDescricao = string.Empty;

            Assert.False(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Todos_Campos_Estiverem_Preenchidos_Retornar_Sucesso()
        {
            var receita = ReceitaTeste();

            Assert.True(receita.EstadoValido(), receita.ObterMensagensPorExtenso());
        }

        private ReceitaAgronomica ReceitaTeste()
        {
            var produtor = ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder()
                .ComCpfCnpj("85825705384")
                .ComInscricaoEstadual("286226014")
                .ComLocalizacao("Localização")
                .ComMunicipioID(158)
                .ComNome("Nome teste")
                .ComPropriedade("Propriedade")
                .Criar();

            return ReceitaAgronomicaBuilder
                   .CriarUmaNovaReceitaAgronomica()
                   .ComProfissionalID(5)
                   .ComProfissionalSistema(ProfissionalSistemaBuilder
                       .CriarUmNovoProfissional()
                       .AdicionarART(ArtBuilder.CriarUmaNovaArt()
                           .ComSituacao(ESituacaoART.ATIVA)
                           .ComSaldoRA(20)
                           .ComQtdMaximaRA(51)
                           .ComDataValidadeSaldoRA(Today.AddDays(1))
                           .Criar())
                .ComPessoaID(5)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComPessoaID(5)
                    .ComCpfCnpj("94235276808")
                    .ComEmail("email@gmail.com")
                    .ComNome("Nome")
                    .ComSituacao(ESituacaoPessoa.ATIVO)
                    .AdicionarTelefone(TelefoneBuilder
                        .CriarUmNovoTelefone()
                        .ComNumero("12345621")
                        .ComSituacao(ESituacaoTelefone.ATIVO)
                        .ComDDD("67")
                        .ComTipoTelefone(ETipoTelefone.CELULAR)
                        .Criar())
                    .AdicionarEndereco(EnderecoBuilder
                        .CriarUmNovoEndereco()
                        .ComBairro("Bairro")
                        .ComCaixaPostal("123")
                        .ComCep("12345789")
                        .ComEnderecoID(1)
                        .ComLogradouro("Logradouro")
                        .ComMunicipio(MunicipioBuilder
                            .CriarUmNovoMunicipio()
                            .ComNome("Municipio")
                            .ComMunicipioID(1)
                            .ComUnidadeFederativa(UnidadeFederativaBuilder
                                .CriarUmaNovaUnidadeFederativa()
                                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                .ComUf(EUF.MS.Descricao())
                                .ComUnidadeFederativaID((int)EUF.MS)
                                .Criar())
                            .Criar())
                        .ComNumero("123")
                        .ComPaisID(1)
                        .ComSituacao(ESituacaoEndereco.ATIVO)
                        .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                        .Criar())
                    .Criar())
                .Criar())
                .Criar())
                   .ComCulturaIDIAGRO(5)
                   .ComCulturaDescricao("Cultura")
                   .ComReceitaAgronomicaProdutor(produtor)
                   .ComLocalDescarteEmbalagemID(5)
                   .AdicionarRecomendacao(ObterRecomendacaoTeste())
                   .ComSituacao(ESituacaoReceituario.ATIVO)
                   .Criar();
        }

        private ReceitaAgronomicaRecomendacaoTecnica ObterRecomendacaoTeste()
        {
            return ReceitaAgronomicaRecomendacaoTecnicaBuilder
                .CriarUmaNovaReceitaAgronomicaRecomendacaoTecnicaBuilder()
                .ComProdutoIDIAGRO(88)
                .ComUnidadeMedidaTotalID(5)
                .ComUnidadeMedidaDoseID(5)
                .ComUnidadeMedidaVolumeCaladaID(8)
                .ComModalidadeIDIAGRO(55)
                .ComModalidadeDescricao("Modalidade")
                .ComQuantidadeTotal(55)
                .ComAreaTratar(54545)
                .ComIntervaloSeguranca(55)
                .ComVolumeCalda(151)
                .ComClasseAgronomicaDescricao("Classe agronomica")
                .ComClasseAgronomicaIDIAGRO(656)
                .ComClasseToxicologicaDescricao("Toxico")
                .ComClasseToxicologicaIDIAGRO(55)
                .ComDiagnosticoDescricao("Diagnóstico")
                .ComDiagnosticoIDIAGRO(555)
                .ComDose(5)
                .ComEpocaAplicacao("epoca")
                .ComInstrucoesAplicacaoAerea("Instrucao")
                .ComAreaTratar(212121)
                .ComObservacao("Observação")
                .Criar();

        }

    }
}
