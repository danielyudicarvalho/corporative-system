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
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_DataInicio_Deve_Corresponder_Ao_Campo_DataInicio_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().DataInicio == c.Art.Contratantes.First().ObraServicoArt.DataInicio));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_PrevisaoTermino_Deve_Corresponder_Ao_Campo_PrevisaoTermino_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().PrevisaoTermino == c.Art.Contratantes.First().ObraServicoArt.PrevisaoTermino));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_NumeroContrato_Deve_Corresponder_Ao_Campo_NumeroContrato_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().NumeroContrato == c.Art.Contratantes.First().ObraServicoArt.NumeroContrato));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_CustoObraValorContrato_Deve_Corresponder_Ao_Campo_CustoObraValorContrato_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().CustoObraValorContrato == c.Art.Contratantes.First().ObraServicoArt.CustoObraValorContrato));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_DataCelebracaoContratoObraServico_Deve_Corresponder_Ao_Campo_DataCelebracaoContratoObraServico_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.DataCelebracaoContratoObraServico == c.Art.Contratantes.First().ObraServicoArt.DataCelebracaoContrato));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_AcaoInstitucional_Deve_Corresponder_Ao_Campo_AcaoInstitucional_Descricao_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().AcaoInstitucional == c.Art.Contratantes.First().ObraServicoArt.TipoAcaoInstitucionalValorID.Descricao()));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_FinalidadeObraServico_Deve_Corresponder_Ao_Campo_Finalidade_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.FinalidadeObraServico == c.Art.Contratantes.First().ObraServicoArt.Finalidade));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_FinalidadeObraServico_Deve_Corresponder_Ao_Campo_Descrição_Da_Finalidade_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var artObraServico = ArtObraServico();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
              .ComArtID(artObraServico.ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArt = FinalidadeArtBuilder
                .CriarUmaNovaFinalidadeArt()
                .ComFinalidadeArtID(10)
                .ComDescricao("Finalidade Teste")
                .Criar();
            artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArtID = artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArt.FinalidadeArtID;
            artObraServico.Contratantes.First().ObraServicoArt.Finalidade = null;
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(artObraServico);
            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.FinalidadeObraServico == artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArt.Descricao));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_E_A_Finalidade_Da_ART_Seja_Outros_O_Campo_FinalidadeObraServico_Deve_Corresponder_Ao_Campo_Descrição_Da_Finalidade_Da_ART_Concatenado_Com_A_Finalidade_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var artObraServico = ArtObraServico();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(artObraServico.ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .ComArtID(artObraServico.ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArt = FinalidadeArtBuilder
                .CriarUmaNovaFinalidadeArt()
                .ComFinalidadeArtID((int)EFinalidadeArt.Outro)
                .ComDescricao(EFinalidadeArt.Outro.Descricao())
                .Criar();
            artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArtID = artObraServico.Contratantes.First().ObraServicoArt.FinalidadeArt.FinalidadeArtID;
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(artObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.FinalidadeObraServico == $"{EFinalidadeArt.Outro.Descricao()} - {artObraServico.Contratantes.First().ObraServicoArt.Finalidade}"));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_NomeProprietarioObraServico_Deve_Corresponder_Ao_Campo_NomeProprietario_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.NomeProprietarioObraServico == c.Art.Contratantes.First().ObraServicoArt.NomeProprietario));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Obra_Serviço_O_Campo_CpfCnpjProprietarioObraServico_Deve_Corresponder_Ao_Campo_CpfCnpjProprietario_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
               .ComArtID(ArtObraServico().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.CpfCnpjProprietarioObraServico == c.Art.Contratantes.First().ObraServicoArt.CpfCnpjProprietario));
        }

        private Art ArtObraServico()
        {
            var obraServicoArt = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComNumeroContrato("123456")
                .ComCustoObraValorContrato(1000)
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComTipoAcaoInstitucional(ETipoAcaoInstitucional.ORGÃO_PUBLICO)
                .ComDataInicio(Today.AddDays(-9))
                .ComPrevisaoTermino(Today)
                .ComFinalidade("Finalidade")
                .ComNomeProprietario("Nome Proprietário")
                .ComCpfCnpjProprietario("63378735643")
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(1)
                .ComCpfCnpjContratante("77104545778")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA)
                .ComObraServico(obraServicoArt)
                .Criar();
            obraServicoArt.ContratanteArtID = contratante.ContratanteArtID;
            obraServicoArt.ContratanteArt = contratante;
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
            var tipoObraServico = TipoObraServicoArtBuilder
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
            var nivelOperacao = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComDescricao("Nível")
                .ComNivelOperacaoArtID(159)
                .ComCodigoCONFEA(1)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServico)
                .ComUnidadeMedidaAtividadeArt(unidadeMedidaAtividadeArt)
                .ComNivelOperacaoArt(nivelOperacao)
                .ComQuantidade(100)
                .Criar();

            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(1452)
                .ComNome("Empresa Contratada")
                .ComRazaoSocial("Razão Social Empresa")
                .ComCnpj("02373174000125")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComNumero("1320160000001")
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .ComProfissional(ProfissionalSistemaValido())
                .AdicionarContratante(contratante)
                .ComEmpresaContratada(empresaContratada)
                .ComCnpjEmpresaContratada(empresaContratada.CpfCnpj)
                .ComNomeEmpresaContratada(empresaContratada.Nome)
                .ComRazaoSocialEmpresaContratada(empresaContratada.RazaoSocial)
                .ComSituacao(ESituacaoART.BAIXADA)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComDataConclusao(Today.AddDays(-50))
                .ComDataBaixa(Today.AddDays(-20))
                .Criar();
            contratante.Art = art;
            contratante.ArtID = art.ArtID;

            return art;
        }
    }
}