namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Tipo_Da_Participação_Técnica_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.TipoParticipacaoTecnicaValorID = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_O_Tipo_Da_Participação_Técnica_Seja_Diferente_De_Individual_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTOR;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_Número_Do_Visto_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.NumeroVistoEmpresaContratada = "123456";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_Número_Do_Registro_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.NumeroRegistroEmpresaContratada = "123456";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_Nome_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.NomeEmpresaContratada = "123456";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_CNPJ_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.CnpjEmpresaContratada = "39965759000144";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_CNPJ_Da_Empresa_Contratada_E_Não_Tenha_Informado_O_Número_Do_Registro_E_Nem_O_Do_Visto_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.CnpjEmpresaContratada = "39965759000144";
            art.RazaoSocialEmpresaContratada = "Razão Social";
            art.NumeroRegistroEmpresaContratada = null;
            art.NumeroVistoEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_Em_Que_Possua_Contratante_Sem_Quantidade_Para_As_Atividades_Técnicas_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            art.Contratantes.ToList().ForEach(contratante => contratante.QuantidadeAtividades.Clear());

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_Em_Que_Possua_Contratante_Sem_Quantidade_Para_Todas_As_Atividades_Técnicas_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();
            var grupoArtPai = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(789789786)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura)
                .ComDescricao("Grupo ART Pai Teste")
                .ComNumeroDecisao("1234567414555")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .Criar();
            var grupoArt = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(105)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura)
                .ComDescricao("Grupo ART Teste")
                .ComNumeroDecisao("12345624354554")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .ComGrupoArtPai(grupoArtPai)
                .Criar();
            var tipoObraServicoArt = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(5645645)
                .ComDescricao("Tipo Obra/Serviço ART Teste")
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Engenharia_Civil_e_Agrimensura)
                .ComGrupoArt(grupoArt)
                .ComSituacao(ESituacaoTipoObraServicoArt.ATIVO)
                .ComCodigoCONFEA("10411")
                .ComCONFEAID(100)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(957236)
                .ComDescricao("Atividade ART Teste")
                .ComGrupoAtividadeArtID(EGrupoAtividadeArt.Atividade_02)
                .ComCodigoCONFEA(1745555)
                .Criar();
            var unidadeMedidaAtividadeArt = UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComDescricao("Medida Atividade ART Teste")
                .ComUnidadeAtividadeArtID(147852)
                .ComCodigoCONFEA(20)
                .Criar();
            var nivelOperacaoART = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComDescricao("Nível Teste")
                .ComNivelOperacaoArtID(147)
                .ComCodigoCONFEA(10)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(10)
                .ComArt(art)
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServicoArt)
                .ComUnidadeMedidaAtividadeArt(unidadeMedidaAtividadeArt)
                .ComNivelOperacaoArt(nivelOperacaoART)
                .ComQuantidade(200)
                .Criar();
            art.AtividadesTecnicas.Add(atividadeTecnica);

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Multipla_Mensal_E_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtMultiplaMensalValidaParaConfirmarEmissao();

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private Art ArtMultiplaMensalValidaParaConfirmarEmissao()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            art.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.INDIVIDUAL;
            art.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            art.EmpresaContratadaID = art.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(art.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            art.Profissional.Empresas.Add(quadroTecnico);
            var obraServicoArt = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComTipoDocumento(ETipoDocumento.CONTRATO)
                .ComNumeroDocumento("123456")
                .ComValorContrato(1000)
                .ComDataInicio(Today.AddDays(-1))
                .ComPrevisaoTermino(Today.AddDays(5))
                .ComContratante(art.Contratantes.First())
                .Criar();
            art.Contratantes.First().ObraServicoArtMultiplaMensal = obraServicoArt;
            obraServicoArt.ContratanteArt = art.Contratantes.First();
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(10)
                .ComAtividadeTecnicaArt(art.AtividadesTecnicas.First())
                .Criar();
            obraServicoArt.ContratanteArt.QuantidadeAtividades.Add(quantidade);
            art.ConfigurarCamposConclusao(_numeroArt, _usuarioLogado.UsuarioID);
            return art;
        }
    }
}