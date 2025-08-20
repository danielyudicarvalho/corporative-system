namespace Test.Logic.Modules.Domain.Art
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ObraServicoArtTest : BaseDomainTest
    {
        private readonly decimal _valorFaixa1ObraServico = new decimal(82.94);
        private readonly decimal _valorFaixa2ObraServico = new decimal(145.15);
        private readonly decimal _valorFaixa3ObraServico = new decimal(218.54);
        private const int Faixa1 = 1;
        private const int Faixa2 = 2;
        private const int Faixa3 = 3;

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_Da_Celebração_Do_Contrato_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.DataCelebracaoContrato = MinValue;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.DataInicio = MinValue;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Seja_Menor_Que_A_Data_Da_Celebração_Do_Contrato_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.DataInicio = obraServico.DataCelebracaoContrato.AddDays(-1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_Da_Previsão_De_Término_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.PrevisaoTermino = MinValue;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_Da_Previsão_De_Término_Seja_Menor_Que_A_Data_De_Início_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.PrevisaoTermino = obraServico.DataInicio.AddDays(-1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Custo_Da_Obra_Ou_Valor_Contrato_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.CustoObraValorContrato = 0;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Tenha_Sido_Informado_E_O_Número_Do_Convênio_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.CONVÊNIO_DO_CREA;
            obraServico.NumeroConvenio = null;
            obraServico.Convenio = Convenio();

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Tenha_Sido_Informado_O_Convênio_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.CONVÊNIO_DO_CREA;
            obraServico.NumeroConvenio = "123456";
            obraServico.Convenio = null;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Tenha_Sido_Informado_E_O_Convênio_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.CONVÊNIO_DO_CREA;
            obraServico.NumeroConvenio = "1234556";
            obraServico.Convenio = Convenio();
            obraServico.Convenio.SituacaoValorID = ESituacao.CANCELADO;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Tenha_Sido_Informado_E_O_Convênio_Não_Esteja_Ativo_E_A_ART_Seja_De_Substituição_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.NumeroArtSubstituida = "123456";
            obraServico.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.CONVÊNIO_DO_CREA;
            obraServico.NumeroConvenio = "123456";
            obraServico.Convenio = Convenio();
            obraServico.Convenio.SituacaoValorID = ESituacao.CANCELADO;

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Tenha_Sido_Informado_E_A_ART_Possua_Empresa_Contratada_Diferente_Da_Empresa_Contratada_Do_Convênio_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.CONVÊNIO_DO_CREA;
            obraServico.NumeroConvenio = "123456";
            obraServico.Convenio = Convenio();
            obraServico.Convenio.EmpresaContratadaID++;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Da_Ação_Institucional_Tenha_Sido_Informado_E_A_ART_Possua_Empresa_Contratada_E_O_Convênio_Seja_Informado_E_A_ART_Seja_A_Posteriori_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.EhAposteriori = true;
            obraServico.TipoAcaoInstitucionalValorID = ETipoAcaoInstitucional.CONVÊNIO_DO_CREA;
            obraServico.NumeroConvenio = "123456";
            obraServico.Convenio = Convenio();

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Proprietário_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = 0;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Nome_Do_Proprietário_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.NomeProprietario = null;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Física_E_O_CPF_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = ETipoContratante.PESSOA_FÍSICA;
            obraServico.CpfCnpjProprietario = null;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Física_E_O_CPF_Do_Contratante_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = ETipoContratante.PESSOA_FÍSICA;
            obraServico.CpfCnpjProprietario = "12345678915";

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_De_Direito_Privado_E_O_CNPJ_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO;
            obraServico.CpfCnpjProprietario = null;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_Direito_Privado_E_O_CNPJ_Do_Contratante_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO;
            obraServico.CpfCnpjProprietario = "12345678998741";

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_De_Direito_Público_E_O_CNPJ_Do_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO;
            obraServico.CpfCnpjProprietario = null;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Tipo_Do_Contratante_Seja_Pessoa_Jurídica_Direito_Público_E_O_CNPJ_Do_Contratante_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.TipoProprietarioID = ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PÚBLICO;
            obraServico.CpfCnpjProprietario = "12345678998741";

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Nenhum_Endereço_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.Enderecos.Clear();

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Possua_Endereço_Duplicado_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.Enderecos.Add(obraServico.Enderecos.Last().Clone());

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Finalidade_Seja_Informada_E_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.FinalidadeArtID = 10;
            obraServico.FinalidadeArt = null;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Finalidade_Seja_Informada_E_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.FinalidadeArt.SituacaoValorID = ESituacaoFinalidadeArt.CANCELADA;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_De_Registro_Do_Profissional_E_A_ART_Não_Seja_Aposteriore_Ou_A_UF_Do_Registro_Do_Profissional_Seja_De_MS_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.Profissional.DataRegistro = Today.AddDays(-50);
            obraServico.ContratanteArt.Art.Profissional.UFRegistroID = EUF.MS;
            obraServico.DataInicio = obraServico.ContratanteArt.Art.Profissional.DataRegistro.Value.AddDays(-1);
            obraServico.DataCelebracaoContrato = obraServico.DataInicio.AddDays(-1);
            obraServico.PrevisaoTermino = obraServico.DataInicio.AddDays(1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_De_Registro_Do_Profissional_E_A_ART_Seja_Aposteriore_E_A_UF_Do_Registro_Do_Profissional_Seja_Diferente_De_MS_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.EhAposteriori = true;
            obraServico.ContratanteArt.Art.Profissional.DataRegistro = Today.AddDays(-50);
            obraServico.ContratanteArt.Art.Profissional.UFRegistroID = EUF.PR;
            obraServico.DataInicio = obraServico.ContratanteArt.Art.Profissional.DataRegistro.Value.AddDays(-1);
            obraServico.DataCelebracaoContrato = obraServico.DataInicio.AddDays(-1);
            obraServico.PrevisaoTermino = obraServico.DataInicio.AddDays(1);

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_Mais_Antiga_De_Colação_De_Grau_Do_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.DataInicio = obraServico.ContratanteArt.Art.Profissional.DataColacaoMaisAntiga.AddDays(-1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_Complementar_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            var artComplementar = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(147852)
                .ComDataConclusao(Today.AddDays(50))
                .Criar();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComArtComplementar(artComplementar)
                .ComDataConclusao(Today.AddDays(10))
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artComplementar.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_A_ART_Seja_De_Substituição_Do_Legado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.NumeroArtSubstituida = "123456";
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_Primeira_ART_Seja_Aposteriore_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .Aposteriori()
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_Primeira_ART_Seja_Substituição_Do_Sistema_Legado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComDataConclusao(Today.AddDays(50))
                .ComNumeroArtSubstituida("123456")
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artOriginal.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_Primeira_ART_Complementar_Seja_Aposteriore_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            var artComplementar = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(147852)
                .ComDataConclusao(Today.AddDays(50))
                .Aposteriori()
                .Criar();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComArtComplementar(artComplementar)
                .ComDataConclusao(Today.AddDays(10))
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artComplementar.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_De_Substituição_E_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_Complementar_E_Primeira_ART_Complementar_Seja_Substituição_Do_Sistema_Legado_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            var artComplementar = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(147852)
                .ComDataConclusao(Today.AddDays(50))
                .ComNumeroArtSubstituida("123456")
                .Criar();
            var artOriginal = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(159)
                .ComArtComplementar(artComplementar)
                .ComDataConclusao(Today.AddDays(10))
                .Criar();
            obraServico.ContratanteArt.Art.ArtSubstituida = artOriginal;
            obraServico.ContratanteArt.Art.ArtSubstituidaID = artOriginal.ArtID;
            obraServico.PrevisaoTermino = artComplementar.DataConclusao.Value.AddDays(-1);

            obraServico.EstadoValido();

            Assert.True(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Não_Seja_De_Substituição_Do_Legado_E_Não_Seja_Aposteriore_E_A_Data_De_Previsão_De_Término_Seja_Retroativa_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.PrevisaoTermino = Today.AddDays(-1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_Aposteriore_E_Não_Seja_Complementar_E_A_Data_De_Previsão_De_Término_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.EhAposteriori = true;
            obraServico.PrevisaoTermino = Today.AddDays(1);

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_ART_Seja_Aposteriore_E_Não_Seja_Complementar_E_A_Data_De_Previsão_De_Término_Seja_O_Dia_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var obraServico = ObraServico();
            obraServico.ContratanteArt.Art.EhAposteriori = true;
            obraServico.PrevisaoTermino = Today;

            obraServico.EstadoValido();

            Assert.False(obraServico.EhValido, obraServico.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Art_De_Obra_Serviço_Com_Valor_Do_Contrato_Menor_Ou_Igual_Á_8000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa1()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa1ObraServico);

            Assert.AreEqual(Faixa1, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Obra_Serviço_Com_Valor_Do_Contrato_Maior_Que_8000_Reais_E_Menor_Ou_Igual_Á_15000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa2()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa2ObraServico);

            Assert.AreEqual(Faixa2, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Obra_Serviço_Com_Valor_Do_Contrato_Maior_Que_15000_Reais_A_Posição_Da_Faixa_Deve_Ser_Faixa3()
        {
            var criterio = MontarCriterio();

            var faixaArt = criterio.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(_valorFaixa3ObraServico);

            Assert.AreEqual(Faixa3, faixaArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Obra_Serviço_Com_Valor_Do_Contrato_Menor_Ou_Igual_Á_8000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa1()
        {
            var valor = new decimal(8000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Obra_Serviço_Com_Valor_Do_Contrato_Maior_Que_8000_Reais_E_Menor_Ou_Igual_Á_15000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa2()
        {
            var valor = new decimal(9000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }

        [Test]
        public void Dada_Uma_Art_De_Obra_Serviço_Com_Valor_Do_Contrato_Maior_Que_15000_Reais_O_Valor_Do_Campo_FaixaCriterioCobrancaID_Deve_Ser_O_ID_Da_Faixa3()
        {
            var valor = new decimal(16000);
            var criterio = MontarCriterio();
            var faixaCriterio = criterio.ObterFaixaPeloIntervalo(valor);

            var faixaCriterioCobrancaIDArt = criterio.ObterFaixaCriterioCobrancaIDArtPeloValor(valor);

            Assert.AreEqual(faixaCriterio.FaixaCriterioCobrancaID, faixaCriterioCobrancaIDArt);
        }


        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_AtividadeRealizadaEscritorioProfissional_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.AtividadeRealizadaEscritorioProfissional,clone.AtividadeRealizadaEscritorioProfissional);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_CodigoObraPublica_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.CodigoObraPublica, clone.CodigoObraPublica);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_CpfCnpjProprietario_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.CpfCnpjProprietario, clone.CpfCnpjProprietario);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_CustoObraValorContrato_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.CustoObraValorContrato, clone.CustoObraValorContrato);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_DataCelebracaoContrato_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.DataCelebracaoContrato, clone.DataCelebracaoContrato);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_DataInicio_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.DataInicio, clone.DataInicio);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_Finalidade_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.Finalidade, clone.Finalidade);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_TipoProprietarioID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.TipoProprietarioID, clone.TipoProprietarioID);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_NomeProprietario_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.NomeProprietario, clone.NomeProprietario);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_NumeroContrato_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.NumeroContrato, clone.NumeroContrato);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_NumeroConvenio_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.NumeroConvenio, clone.NumeroConvenio);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_ConvenioID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.ConvenioID, clone.ConvenioID);
        }


        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_PrevisaoTermino_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.PrevisaoTermino, clone.PrevisaoTermino);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_TipoAcaoInstitucionalValorID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.TipoAcaoInstitucionalValorID, clone.TipoAcaoInstitucionalValorID);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_EhPericiaJudicial_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.EhPericiaJudicial, clone.EhPericiaJudicial);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_FinalidadeArtID_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            Assert.AreEqual(original.FinalidadeArtID, clone.FinalidadeArtID);
        }

        [Test]
        public void Ao_Clonar_A_Ora_E_Servico_Endereco_Devem_Corresponder_Ao_Original()
        {
            var original = ObraServico();
            var clone = ObraServico().Clone();

            foreach (var a in original.Enderecos )
            {
                Assert.True(clone.Enderecos.Any(x => 
                                                         x.Bairro == a.Bairro
                                                        && x.Cep == a.Cep
                                                        && x.Cidade == a.Cidade
                                                        && x.Complemento == a.Complemento
                                                        && x.Estado == a.Estado
                                                        && x.Logradouro == a.Logradouro
                                                        && x.MunicipioID == a.MunicipioID
                                                        && x.Numero == a.Numero
                                                        && x.PaisID == a.PaisID

                ));
            }
        }



        private CriterioCobranca MontarCriterio()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComFaixasParaArtObraServico(Today.Year, _valorFaixa1ObraServico, _valorFaixa2ObraServico, _valorFaixa3ObraServico)
                .ComAnoReferencia(Today.Year)
                .Criar();
        }
        private ObraServicoArt ObraServico()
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
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(1452)
                .ComNome("Empresa Contratada")
                .ComCnpj("02373174000125")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComProfissional(profissionalSistema)
                .ComEmpresaContratada(empresaContratada)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArt(art)
                .Criar();
            art.Contratantes.Add(contratante);
            var finalidade = FinalidadeArtBuilder
                .CriarUmaNovaFinalidadeArt()
                .ComFinalidadeArtID(159)
                .ComSituacao(ESituacaoFinalidadeArt.ATIVA)
                .ComDescricao("Finalidade")
                .Criar();
            var endereco = EnderecoArtBuilder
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
                .Criar();
            return ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-5))
                .ComPrevisaoTermino(Today.AddDays(30))
                .ComCustoObraValorContrato(5000)
                .ComTipoProprietario(ETipoContratante.PESSOA_FÍSICA)
                .ComCpfCnpjProprietario("31868316521")
                .ComNomeProprietario("Proprietário")
                .ComFinalidade(finalidade)
                .AdicionarEndereco(endereco)
                .ComContratante(contratante)
                .Criar();
        }
        private Convenio Convenio()
        {
            return ConvenioBuilder
                .CriarUmNovoConvenio()
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddDays(-100))
                .ComEmpresaContratada(ObraServico().ContratanteArt.Art.EmpresaContratada)
                .Criar();
        }
    }
}