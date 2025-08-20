namespace Test.Logic.Modules.Domain.Art
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class ObraServicoArtMultiplaMensalTest : BaseDomainTest
    {
        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Documento_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.TipoDocumentoValorID = 0;

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Número_Do_Documento_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.NumeroDocumento = null;

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Do_Contrato_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.ValorContrato = 0;

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.DataInicio = MinValue;

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.DataInicio = Today.AddDays(1);

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Previsão_De_Término_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.PrevisaoTermino = MinValue;

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Previsão_De_Término_Seja_Menor_Que_A_Data_De_Início_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.PrevisaoTermino = obraServicoArtMultiplaMensal.DataInicio.AddDays(-1);

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Seja_Informada_E_O_Número_Do_Convênio_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.AGRICULTURA_FAMILIAR;
            obraServicoArtMultiplaMensal.NumeroConvenio = null;
            obraServicoArtMultiplaMensal.Convenio = ConvenioBuilder
                .CriarUmNovoConvenio()
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddDays(-100))
                .Criar();

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Seja_Informada_E_O_Convênio_Não_Seja_Valido_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();
            obraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.AGRICULTURA_FAMILIAR;
            obraServicoArtMultiplaMensal.NumeroConvenio = "123456";
            obraServicoArtMultiplaMensal.Convenio = null;

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.False(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_Todos_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal();

            obraServicoArtMultiplaMensal.EstadoValido();

            Assert.True(obraServicoArtMultiplaMensal.EhValido, obraServicoArtMultiplaMensal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_DataInicio_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.DataInicio, clone.DataInicio);
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_NumeroConvenio_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.NumeroConvenio, clone.NumeroConvenio);
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_ConvenioID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.ConvenioID, clone.ConvenioID);
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_NumeroDocumento_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.NumeroDocumento, clone.NumeroDocumento);
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_PrevisaoTermino_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.PrevisaoTermino, clone.PrevisaoTermino);
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_TipoAcaoInstitucionalValorID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.TipoAcaoInstitucionalValorID, clone.TipoAcaoInstitucionalValorID);
        }


        [Test]
        public void Ao_Clonar_A_MultiplaMensal_TipoDocumentoValorID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.TipoDocumentoValorID, clone.TipoDocumentoValorID);
        }

        [Test]
        public void Ao_Clonar_A_MultiplaMensal_ValorContrato_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServicoArtMultiplaMensal();
            var clone = original.Clone();

            Assert.AreEqual(original.ValorContrato, clone.ValorContrato);
        }



        private ObraServicoArtMultiplaMensal ObraServicoArtMultiplaMensal()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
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
                .ComPessoa(pessoa)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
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
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComProfissional(profissionalSistema)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArt(art)
                .Criar();
            art.Contratantes.Add(contratante);
            return ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComTipoDocumento(ETipoDocumento.CONTRATO)
                .ComNumeroDocumento("123456")
                .ComValorContrato(1000)
                .ComDataInicio(Today.AddDays(-1))
                .ComPrevisaoTermino(Today.AddDays(5))
                .ComContratante(contratante)
                .Criar();
        }
    }
}