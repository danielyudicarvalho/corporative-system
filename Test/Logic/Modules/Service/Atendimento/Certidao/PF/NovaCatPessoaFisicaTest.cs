namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using global::Domain.Logic.ConstantTypes.Galera;
    using global::Domain.Logic.Entities.Galera;
    using Test.Logic.Builders.SistemaLegado.Art;
    using Builders.Atendimento.Certidao.PF;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Art;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class NovaCertidaoPessoaFisicaTest
    {
        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Em_Que_O_Tipo_Da_Certidão_Seja_Acervo_Técnico_sem_registro_Ou_Acervo_Técnico_com_registro_E_Não_Tenha_Informado_Ao_Menos_Uma_ART_Não_Deve_Permitir_Emitir_Certidão()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Emitir_Certidão_Em_Que_O_Numero_Da_ART_Informada_Pertencer_Ao_Ecrea_E_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Emitir_Certidão_De_Acervo_Técnico()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoAcervoTecnico = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProfissionalPessoaID(profissionalSistema.PessoaID)
                .AdicionarCat(certidaoAcervoTecnico)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Emitir_Certidão_Em_Que_O_Numero_Da_ART_Informada_Pertencer_Ao_Legado_E_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Emitir_Certidão_De_Acervo_Técnico()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoAcervoTecnico = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComNumero("1154545454")
                .ComArtID(5)
                .ComOrigemArtValorID(EOrigemArt.Legado)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProfissionalPessoaID(profissionalSistema.PessoaID)
                .AdicionarCat(certidaoAcervoTecnico)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            artLegadoRepository.Setup(x => x.ObterPorID( It.IsAny<int>()));

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Emitir_Certidão_Em_Que_O_Numero_Da_ART_Informada_Pertencer_Ao_Legado_E_A_Mesma_Estiver_Baixada_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var certidaoAcervoTecnico = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(4444)
                .ComOrigemArtValorID(EOrigemArt.Legado)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProfissionalPessoaID(profissionalSistema.PessoaID)
                .AdicionarCat(certidaoAcervoTecnico)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            artLegadoRepository.Setup(x => x.ObterPorID( It.IsAny<int>())).Returns(ArtLegado(ESituacaoArtGalera.VÁLIDA));

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Em_Que_A_ART_Informada_Não_Esteja_Baixada_Não_Deve_Permitir_Emitir_Certidão_De_Acervo_Técnico()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var art = ArtObraServico();
            art.SituacaoValorID = ESituacaoART.ATIVA;
            var certidaoAcervoTecnico = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProfissionalPessoaID(profissionalSistema.PessoaID)
                .AdicionarCat(certidaoAcervoTecnico)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Emitir_Uma_Certidão_Em_Que_A_ART_Informada_Não_Pertenca_Ao_Profissional_Não_Deve_Permitir_Emitir_Certidão_De_Acervo_Técnico()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var art = ArtObraServico();
            art.ProfissionalID = 656565;
            var certidaoAcervoTecnico = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProfissionalPessoaID(profissionalSistema.PessoaID)
                .AdicionarCat(certidaoAcervoTecnico)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Emitir_Uma_Certidao_Cat_Com_ART_Do_ECrea_O_Campo_Origem_Art_Valor_ID_Deve_Ser_ECrea()

        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);
            
           certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(EOrigemArt.eCrea, certidaoPessoaFisica.Cats.First().OrigemArtValorID);
        }

        [Test]
        public void Ao_Emitir_Uma_Certidao_Cat_Com_ART_Do_Legado_O_Campo_Origem_Art_Valor_ID_Deve_Ser_Legado()

        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtLegado(ESituacaoArtGalera.BAIXADA).ArtID.ToString().StrToInt32())
                .ComOrigemArtValorID(EOrigemArt.Legado)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            artLegadoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ArtLegado(ESituacaoArtGalera.BAIXADA));

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(EOrigemArt.Legado, certidaoPessoaFisica.Cats.First().OrigemArtValorID);
        }

        [Test]
        public void Ao_Emitir_Uma_Certidao_Cat_Com_ART_Do_Legado_Os_Campos_Correspondentes_A_ART_Nao_Certidao_Devem_Corresponder_A_Art_Informada()
        {
            var art = ArtLegado(ESituacaoArtGalera.BAIXADA);
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(art.ArtID.ToString().StrToInt32())
                .ComOrigemArtValorID(EOrigemArt.Legado)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);

            artLegadoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ArtLegado(ESituacaoArtGalera.BAIXADA));

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(art.NumeroArt, certidaoPessoaFisica.Cats.First().Numero);
            Assert.AreEqual(art.TipoArtValorID.Descricao(), certidaoPessoaFisica.Cats.First().Tipo);
            Assert.AreEqual(art.DataART, certidaoPessoaFisica.Cats.First().DataRegistro);
            Assert.AreEqual(art.DataBaixa, certidaoPessoaFisica.Cats.First().DataBaixa);
            Assert.AreEqual(art.TipoRegistro.Descricao(), certidaoPessoaFisica.Cats.First().FormaRegistro);
            Assert.AreEqual(art.TipoParticipacao.Descricao(), certidaoPessoaFisica.Cats.First().ParticipacaoTecnica);
            Assert.AreEqual(art.EmpresaContratada?.RazaoSocial, certidaoPessoaFisica.Cats.First().NomeEmpresaContratada);
            Assert.AreEqual(art.EmpresaContratada?.CNPJ, certidaoPessoaFisica.Cats.First().CnpjEmpresaContratada);

            Assert.AreEqual(art.ObjetoContrato, certidaoPessoaFisica.Cats.First().FinalidadeObraServico);
            Assert.AreEqual(art.CpfCnpjProprietario, certidaoPessoaFisica.Cats.First().CpfCnpjProprietarioObraServico);
            Assert.AreEqual(art.NomeProprietario, certidaoPessoaFisica.Cats.First().NomeProprietarioObraServico);
            Assert.AreEqual(art.Observacao, certidaoPessoaFisica.Cats.First().Observacao);
            Assert.AreEqual(art.LogradouroObra, certidaoPessoaFisica.Cats.First().EnderecoObra);
            Assert.AreEqual(art.BairroObra, certidaoPessoaFisica.Cats.First().BairroObra);
            Assert.AreEqual(art.CepObra, certidaoPessoaFisica.Cats.First().CepObra);
            Assert.AreEqual(art.MunicipioEnderecoObra?.Cidade, certidaoPessoaFisica.Cats.First().CidadeObra);
            Assert.AreEqual(art.MunicipioEnderecoObra?.Cidade, certidaoPessoaFisica.Cats.First().UFObra);

        }


        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_DataValidade_Deve_Ser_Nulo()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(null, certidaoPessoaFisica.DataValidade);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_Todas_As_Cats_Devem_Possuir_Contratante()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.Any()));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_Todos_Os_Contratantes_Das_Cats_Devem_Possuir_Atividades()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Contratantes.Any() && c.Contratantes.All(cont => cont.Atividades.Any())));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_Todos_Os_Campos_Da_Atividade_Devem_Corresponder_Ao_Da_Atividade_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            var atividadeArt = ArtObraServico().AtividadesTecnicas.First();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);
            var atividadeCat = certidaoPessoaFisica.Cats.First().Contratantes.First().Atividades.First();

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(atividadeArt.AtividadeArt.Descricao, atividadeCat.DescricaoAtividadeArt);
            Assert.AreEqual(atividadeArt.TipoObraServicoArt.GrupoArt.Descricao, atividadeCat.DescricaoGrupoArt);
            Assert.AreEqual(atividadeArt.TipoObraServicoArt.GrupoArt.GrupoArtPai?.Descricao, atividadeCat.DescricaoGrupoArtPai);
            Assert.AreEqual(atividadeArt.TipoObraServicoArt.Descricao, atividadeCat.DescricaoTipoObraServicoArt);
            Assert.AreEqual(atividadeArt.TipoObraServicoArtComplemento?.Descricao, atividadeCat.DescricaoTipoObraServicoArtComplementar);
            Assert.AreEqual(atividadeArt.UnidadeMedidaAtividadeArt.Descricao, atividadeCat.DescricaoUnidadeAtividadeArt);
            Assert.AreEqual(atividadeArt.NivelOperacaoArt?.Descricao, atividadeCat.DescricaoNivelAtividadeArt);
            Assert.AreEqual(atividadeArt.Quantidade, atividadeCat.Quantidade);
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_Numero_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Campo_Numero_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => !string.IsNullOrWhiteSpace(c.Numero)));
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Numero == c.Art.Numero));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_Tipo_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Campo_TipoArtValorID_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => !string.IsNullOrWhiteSpace(c.Tipo)));
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Tipo == c.Art.TipoArtValorID.Descricao()));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_DataRegistro_Deve_Corresponder_Ao_Campo_DataConclusao_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.DataRegistro == c.Art.DataConclusao));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_DataBaixa_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Campo_DataBaixa_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.DataBaixa.HasValue));
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.DataBaixa == c.Art.DataBaixa));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_FormaRegistro_Deve_Estar_Preenchido_E_Deve_Corresponder_A_FormaDeRegistro_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => !string.IsNullOrWhiteSpace(c.FormaRegistro)));
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.FormaRegistro == c.Art.ObterFormaDeRegistroDaART()));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_ParticipacaoTecnica_Deve_Corresponder_Ao_Campo_TipoParticipacaoTecnicaValorID_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.ParticipacaoTecnica == c.Art.TipoParticipacaoTecnicaValorID.Descricao()));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_EmpresaContratadaID_Deve_Corresponder_Ao_Campo_EmpresaContratadaID_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.EmpresaContratadaID == c.Art.EmpresaContratadaID));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_NomeEmpresaContratada_Deve_Corresponder_Ao_Campo_EmpresaContratada_Nome_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.NomeEmpresaContratada == c.Art.EmpresaContratada?.Nome));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_CnpjEmpresaContratada_Deve_Corresponder_Ao_Campo_EmpresaContratada_CpfCnpj_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.CnpjEmpresaContratada == c.Art.EmpresaContratada?.CpfCnpj));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_NomeEmpresaContratada_Deve_Corresponder_Ao_Campo_NomeEmpresaContratada_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.NomeEmpresaContratada == c.Art.NomeEmpresaContratada));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_CnpjEmpresaContratada_Deve_Corresponder_Ao_Campo_CnpjEmpresaContratada_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ArtObraServico);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.CnpjEmpresaContratada == c.Art.CnpjEmpresaContratada));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_NumeroArtVinculada_Deve_Corresponder_Ao_Campo_NumeroArtVinculada_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var art = ArtObraServico();
            art.NumeroArtVinculada = "12345656465";
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.NumeroArtVinculada == c.Art.NumeroArtVinculada));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_NumeroArtSubstituida_Deve_Corresponder_Ao_Campo_NumeroArtSubstituida_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var art = ArtObraServico();
            art.NumeroArtSubstituida = "12345656465";
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.NumeroArtSubstituida == c.Art.NumeroArtSubstituida));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_O_Campo_Observacao_Deve_Corresponder_Ao_Campo_Observacao_Da_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var art = ArtObraServico();
            art.Observacao = "Observacao";
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArtID(ArtObraServico().ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .ComProfissionalPessoaID(10)
                .Criar();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.Cats.All(c => c.Observacao == c.Art.Observacao));
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_O_Tipo_Da_Certidão_Seja_Cat_A_Quantidade_De_Contratantes_Deve_Ser_O_Total_De_Contratantes_De_Cada_ART()
        {
            var profissionalSistema = ProfissionalSistemaValido();
            var art = ArtObraServico();
            var art2 = ArtObraServico();
            var cat = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArt(art)
                .ComArtID(art.ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var cat2 = CertidaoAcervoTecnicoBuilder
                .CriarUmaNovaCertidaoAcervoTecnico()
                .ComArt(art2)
                .ComArtID(art2.ArtID)
                .ComOrigemArtValorID(EOrigemArt.eCrea)
                .Criar();
            var certidaoPessoaFisica = CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_sem_registro)
                .AdicionarCat(cat)
                .AdicionarCat(cat2)
                .ComProfissionalPessoaID(10)
                .Criar();
            var totalContratantes = certidaoPessoaFisica.Cats.Select(x => x.Art.Contratantes.Count).Sum();
            _profissionalSistemaService.Setup(_ => _.ObterProfissionalValidoParaEmissaoDeCertidao(It.IsAny<int>(), It.IsAny<ETipoCertidaoPF>())).Returns(profissionalSistema);
             _artRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            certidaoPessoaFisica = _service.Nova(certidaoPessoaFisica, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(totalContratantes, certidaoPessoaFisica.Cats.Select(x => x.Contratantes.Count).Sum());
        }

        private ArtSistemaLegado ArtLegado(ESituacaoArtGalera situacao)
        {
            var atividadeTecnica = ArtAtividadeSistemaLegadoBuilder
                .CriarUmaNovaAtividadeTecnica()
                .ComAtividadeArtID(123)
                .ComAtividade(10)
                .ComCodigo("A123")
                .ComNivel(10)
                .ComQuantidade(100)
                .ComUnidade(10)
                .ComAtividadeArt(new AtividadeArtSistemaLegado{Descricao = "Atividade"})
                .ComUnidadeMedida(new UnidadeMedidaArtSistemaLegado {Descricao = "Unidade"})
                .Criar();

            return ArtSistemaLegadoBuilder
                .CriarUmaNovaArt()
                .ComNumeroArt("8989989898")
                .ComArtID(100)
                .ComProfissionalID(ProfissionalSistemaValido().PessoaID)
                .ComTituloProfissionalSistema(10)
                .ComEmpresaID(10)
                .ComTelefoneProfissionalSistema("6799999999")
                .ComEmailProfissionalSistema("teste@gmail.com")
                .ComSistema("S")
                .ComContratante("Contratante")
                .ComCpfCnpjContratante("555.142.973-30")
                .ComTelefoneContratante("6708907897987")
                .ComCepContratante("79072246")
                .ComEnderecoContratante("Endereço Contratante")
                .ComBairroContratante("Bairro Contratante")
                .ComCidadeContratante(1)
                .ComCpfCnpjProprietario("555.142.973-30")
                .ComNomeProprietario("Proprietário")
                .ComTelefoneProprietario("6709878977896786")
                .ComModeloArt(EModeloARTGalera.ART)
                .ComTipoArt(ETipoArtGalera.CARGO_FUNÇÃO)
                .ComSetor(ESetorArtSistemaLegado.Não_Informado)
                .ComAtribuicao(EAtribuicaoArtSistemaLegado.Dentro_das_Atribuiçöes)
                .ComAutarquia(EAutarquiaArtSistemaLegado.Estadual)
                .ComTipoParticipacao(ETipoParticipacaoArtSistemaLegado.CO___AUTOR)
                .ComTipoVinculo(ETipoVinculoArtSistemaLegado.AUTÔNOMO)
                .ComTipoRegistro(ETipoRegistroArtSistemaLegado.COMPLEMENTAÇÃO)
                .ComEntidade(10)
                .ComNumeroArtVinculada("43'5476314732")
                .ComLogradouroObra("Logradouro")
                .ComBairroObra("Bairro Obra")
                .ComCepObra("79072246")
                .ComTelefoneObra("6708990890890")
                .ComCidadeEnderecoObra(1)
                .ComValorPago(100)
                .ComValorContrato(5000)
                .ComHonorario("3798")
                .ComAreaTotal(10)
                .ComSituacaoAtual(situacao)
                .ComDataART(Today)
                .ComDataBaixa(Today)
                .ComDataCadastro(Today)
                .ComDataPagamento(Today)
                .ComDataSituacao(Today)
                .ComMotivoSituacaoAtual("Motivo")
                .ComObservacao("Observação")
                .ComObjetoContrato("Objeto")
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();
        }
    }
}