namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using Builders.Art;
    using Builders.Atendimento.Certidao.PF;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.Entities.Art;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class NovaCertidaoPessoaFisicaTest
    {
        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_DataInicio_Deve_Corresponder_Ao_Campo_DataInicio_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().DataInicio == c.Art.Contratantes.First().ObraServicoArtMultiplaMensal.DataInicio));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_PrevisaoTermino_Deve_Corresponder_Ao_Campo_PrevisaoTermino_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().PrevisaoTermino == c.Art.Contratantes.First().ObraServicoArtMultiplaMensal.PrevisaoTermino));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_NumeroContrato_Deve_Corresponder_Ao_Campo_NumeroDocumento_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().NumeroContrato == c.Art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroDocumento));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_CustoObraValorContrato_Deve_Corresponder_Ao_Campo_ValorContrato_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().CustoObraValorContrato == c.Art.Contratantes.First().ObraServicoArtMultiplaMensal.ValorContrato));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_DataCelebracaoContratoObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => !c.DataCelebracaoContratoObraServico.HasValue));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_AcaoInstitucional_Deve_Corresponder_Ao_Campo_AcaoInstitucional_Descricao_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);
            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().AcaoInstitucional == c.Art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID.Descricao()));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_FinalidadeObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => string.IsNullOrWhiteSpace(c.FinalidadeObraServico)));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_NomeProprietarioObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => string.IsNullOrWhiteSpace(c.NomeProprietarioObraServico)));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_CpfCnpjProprietarioObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => string.IsNullOrWhiteSpace(c.CpfCnpjProprietarioObraServico)));
        }


        [Test]
        public void Ao_Emitir_Uma_Certidão_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Multipla_Mensal_O_Campo_Razao_Social_Deve_Ser_Igual_Ao_Da_Empresa_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtMultiplaMensal().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtMultiplaMensal);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.RazaoSocialEmpresaContratada == c.Art?.EmpresaContratada?.RazaoSocial));
        }

        private Art ArtMultiplaMensal()
        {
            var multiplaMensal = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComDataInicio(Today.AddDays(-50))
                .ComNumeroDocumento("1564646")
                .ComPrevisaoTermino(Today)
                .ComTipoAcaoInstitucional(ETipoAcaoInstitucional.CONVÊNIO_DO_CREA)
                .ComValorContrato(1520)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(1)
                .ComCpfCnpjContratante("77104545778")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA)
                .ComMultiplaMensal(multiplaMensal)
                .Criar();
            multiplaMensal.ContratanteArtID = contratante.ContratanteArtID;
            multiplaMensal.ContratanteArt = contratante;
            var grupoArtPai = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(1055)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao("Grupo ART Pai")
                .ComNumeroDecisao("1234567")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .Criar();
            var grupoArt = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(105)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao("Grupo ART")
                .ComNumeroDecisao("123456")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .ComGrupoArtPai(grupoArtPai)
                .Criar();
            var tipoObraServicoArt = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(10)
                .ComDescricao("Tipo Obra/Serviço ART")
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComGrupoArt(grupoArt)
                .ComSituacao(ESituacaoTipoObraServicoArt.ATIVO)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(10)
                .ComDescricao("Atividade ART")
                .ComGrupoAtividadeArtID(EGrupoAtividadeArt.Atividade_01)
                .Criar();
            var unidadeMedidaAtividadeArt = UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComDescricao("Unidade Medida Atividade ART")
                .ComUnidadeAtividadeArtID(1055)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServicoArt)
                .ComUnidadeMedidaAtividadeArt(unidadeMedidaAtividadeArt)
                .ComQuantidade(100)
                .Criar();
            var quantidadePorAtividade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComQuantidade(300)
                .ComAtividadeTecnicaArt(atividadeTecnica)
                .ComContratanteArt(contratante)
                .Criar();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(1452)
                .ComNome("Empresa Contratada")
                .ComRazaoSocial("Razão Empresa")
                .ComCnpj("02373174000125")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComNumero("1320160000096")
                .ComTipoArt(ETipoArt.MULTIPLA_MENSAL)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .ComProfissional(ProfissionalSistemaValido())
                .AdicionarContratante(contratante)
                .ComEmpresaContratada(empresaContratada)                
                .ComSituacao(ESituacaoART.BAIXADA)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComDataConclusao(Today.AddDays(-50))
                .ComDataBaixa(Today.AddDays(-20))
                .Criar();
            contratante.Art = art;
            contratante.ArtID = art.ArtID;
            contratante.QuantidadeAtividades.Add(quantidadePorAtividade);
            return art;
        }
    }
}