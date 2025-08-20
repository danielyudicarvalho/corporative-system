namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using Builders.Art;
    using Builders.Atendimento.Certidao.PF;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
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
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_DataInicio_Deve_Corresponder_Ao_Campo_DataInicio_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().DataInicio == c.Art.Contratantes.First().VinculoContratual.DataInicio));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_PrevisaoTermino_Deve_Corresponder_Ao_Campo_PrevisaoTermino_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            
            _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.First().PrevisaoTermino == c.Art.Contratantes.First().VinculoContratual.PrevisaoTermino));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_NumeroContrato_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.All(x => string.IsNullOrWhiteSpace(x.NumeroContrato))));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_CustoObraValorContrato_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.All(x => !x.CustoObraValorContrato.HasValue)));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_DataCelebracaoContratoObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => !c.DataCelebracaoContratoObraServico.HasValue));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_AcaoInstitucional_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.All(x => string.IsNullOrWhiteSpace(x.AcaoInstitucional))));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_FinalidadeObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => string.IsNullOrWhiteSpace(c.FinalidadeObraServico)));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_NomeProprietarioObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => string.IsNullOrWhiteSpace(c.NomeProprietarioObraServico)));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_CpfCnpjProprietarioObraServico_Não_Deve_Estar_Preenchido()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
          _artRepository.Setup(x=>x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => string.IsNullOrWhiteSpace(c.CpfCnpjProprietarioObraServico)));
        }


        [Test]
        public void Ao_Emitir_Uma_Certidão_Em_Que_Tipo_Da_Certidão_Seja_Cat_E_A_ART_Seja_De_Cargo_Função_O_Campo_Razao_Social_Deve_Ser_Igual_A_Empresa_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtCargoFuncao().ArtID).ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
            _artRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtCargoFuncao);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.RazaoSocialEmpresaContratada == c.Art.EmpresaContratada.RazaoSocial));

        }


        private Art ArtCargoFuncao()
        {
            var vinculoContratual = VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComDataInicio(Today.AddDays(-50))
                .ComPrevisaoTermino(Today)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(1)
                .ComCpfCnpjContratante("77104545778")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA)
                .ComCargoFuncao(vinculoContratual)
                .Criar();
            vinculoContratual.ContratanteArtID = contratante.ContratanteArtID;
            vinculoContratual.ContratanteArt = contratante;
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
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(1452)
                .ComNome("Empresa Contratada")
                .ComRazaoSocial("Razao empresa")
                .ComCnpj("02373174000125")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComNumero("1320160000014")
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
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
            return art;
        }
    }
}