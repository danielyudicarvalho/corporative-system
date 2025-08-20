namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Receituario;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_Em_Que_A_ART_Não_Seja_Complementar_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            art.ArtComplementar = null;
            art.ArtComplementarID = null;

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_E_A_ART_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            art.SituacaoValorID = ESituacaoART.CANCELADA;

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_E_A_ART_Possua_Bloco_De_Receita_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            var blocoReceita = BlocoReceitaAgronomicaBuilder
                .CriarUmNovoBlocoReceitaAgronomica()
                .ComSituacao(ESituacaoBlocoReceitaAgronomica.ATIVO)
                .Criar();
            art.BlocosReceitaAgronomica.Add(blocoReceita);

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_E_ART_Já_Tenha_Sido_Substituída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            var artSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .Criar();
            art.ArtsSubstitutas.Add(artSubstituida);

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();
            art.ProfissionalID++;

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Complementar_Pode_Ser_Substituída_E_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao();

            art.VerificaSeComplementarPodeSerSubstituida(_usuarioLogado.PessoaID);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_De_Registro_Do_Profissional_E_A_ART_Não_Seja_Aposteriore_Ou_A_UF_Do_Registro_Do_Profissional_Seja_De_MS_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            artComplementar.Profissional.DataRegistro = Today.AddDays(-50);
            artComplementar.Profissional.UFRegistroID = EUF.MS;
            var artTela = ArtComplementarTela();
            artTela.Contratantes.First().ObraServicoArt.DataInicio = artComplementar.Profissional.DataRegistro.Value.AddDays(-1);
            artTela.Contratantes.First().ObraServicoArt.DataCelebracaoContrato = artTela.Contratantes.First().ObraServicoArt.DataInicio.AddDays(-1);
            artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino = artTela.Contratantes.First().ObraServicoArt.DataInicio.AddDays(1);

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_A_Data_De_Início_Seja_Anterior_A_Data_Mais_Antiga_De_Colação_De_Grau_Do_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();
            artTela.Contratantes.First().ObraServicoArt.DataInicio = artComplementar.Profissional.DataColacaoMaisAntiga.AddDays(-1);
            artTela.Contratantes.First().ObraServicoArt.DataCelebracaoContrato = artTela.Contratantes.First().ObraServicoArt.DataInicio.AddDays(-1);

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();
            artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino = artComplementar.ArtComplementar.DataConclusao.Value.AddDays(-1);
            artTela.Contratantes.First().ObraServicoArt.DataInicio = artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino.AddDays(-1);

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_A_Data_De_Previsão_De_Término_Seja_Inferior_A_Data_De_Conclusão_Da_Primeira_ART_E_Primeira_ART_Seja_Aposteriore_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;

            artComplementar.ArtComplementar.EhAposteriori = true;
            var artTela = ArtComplementarTela();
            artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino = artComplementar.ArtComplementar.DataConclusao.Value.AddDays(-1);
            artTela.Contratantes.First().ObraServicoArt.DataInicio = artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino.AddDays(-1);
            artTela.Contratantes.First().ObraServicoArt.DataCelebracaoContrato = artTela.Contratantes.First().ObraServicoArt.DataInicio.AddDays(-1);

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_A_ART_Complementada_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;

            art.SubstituirArtComplementar(artComplementar, null, ArtComplementarTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_Contratante_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();
            art.Contratantes.Clear();

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_Tenha_Informado_Atividade_Técnica_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();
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
            var nivelOperacaoART = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComDescricao("Nível")
                .ComNivelOperacaoArtID(159)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComArt(artTela)
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServicoArt)
                .ComUnidadeMedidaAtividadeArt(unidadeMedidaAtividadeArt)
                .ComNivelOperacaoArt(nivelOperacaoART)
                .ComQuantidade(100)
                .Criar();
            artTela.AtividadesTecnicas.Add(atividadeTecnica);

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_ART_Substituída_Deve_Corresponder_A_ART_Complementar()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artComplementar, art.ArtSubstituida);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_ART_Complementar_Deve_Corresponder_A_ART_Complementar_Da_ART_Substituída()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artComplementar.ArtComplementar, art.ArtComplementar);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Número_Do_Contrato_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.NumeroContrato, art.Contratantes.First().ObraServicoArt.NumeroContrato);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Custo_Da_Obra_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.CustoObraValorContrato, art.Contratantes.First().ObraServicoArt.CustoObraValorContrato);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Data_Da_Celebração_Do_Contrato_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.DataCelebracaoContrato, art.Contratantes.First().ObraServicoArt.DataCelebracaoContrato);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Data_De_Início_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.DataInicio, art.Contratantes.First().ObraServicoArt.DataInicio);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Data_De_Previsão_De_Término_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino, art.Contratantes.First().ObraServicoArt.PrevisaoTermino);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_As_Atividades_Técnicas_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtComplementarValidaParaSubstituicao().Clone();
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            art.Profissional = artComplementar.Profissional;
            var artTela = ArtComplementarTela();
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
                .ComCodigoCONFEA("1")
                .ComCONFEAID(10)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(10)
                .ComDescricao("Atividade ART")
                .ComGrupoAtividadeArtID(EGrupoAtividadeArt.Atividade_01)
                .ComCodigoCONFEA(1)
                .Criar();
            var unidadeMedidaAtividadeArt = UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComDescricao("Unidade Medida Atividade ART")
                .ComUnidadeAtividadeArtID(1055)
                .ComCodigoCONFEA(1)
                .Criar();
            var nivelOperacaoART = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComDescricao("Nível")
                .ComNivelOperacaoArtID(159)
                .ComCodigoCONFEA(1)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComArt(artTela)
                .ComAtividadeArt(atividadeArt)
                .ComTipoObraServicoArt(tipoObraServicoArt)
                .ComUnidadeMedidaAtividadeArt(unidadeMedidaAtividadeArt)
                .ComNivelOperacaoArt(nivelOperacaoART)
                .ComQuantidade(100)
                .Criar();
            artTela.AtividadesTecnicas.Add(atividadeTecnica);

            art.SubstituirArtComplementar(artComplementar, artComplementar.ArtComplementar, artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.AtividadesTecnicas.Count, art.AtividadesTecnicas.Count);
            Assert.True(artTela.AtividadesTecnicas.All(atividadeTela => art.AtividadesTecnicas.Any(atividade => atividade.GetHashCode(atividadeTela))));
        }

        private Art ArtComplementarTela()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComArtComplementar(artComplementar.ArtComplementar)
                .ComArtSubstituida(artComplementar)
                .ComObservacao(artComplementar.Observacao)
                .AdicionarContratante(artComplementar.Contratantes.First())
                .ComProfissional(artComplementar.Profissional)
                .ComTipoArt(artComplementar.TipoArtValorID)
                .Criar();

            art.Contratantes.First().Art = art;
            return art;
        }
        private Art ArtComplementarValidaParaSubstituicao()
        {
            var artComplementada = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(ProfissionalSistemaValidoParaEmissao())
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComDataConclusao(Today.AddDays(-10))
                .Criar();
            var obraServicoArt = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComNumeroContrato("123456")
                .ComCustoObraValorContrato(1000)
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-9))
                .ComPrevisaoTermino(Today)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(159)
                .ComObraServico(obraServicoArt)
                .Criar();
            obraServicoArt.ContratanteArt = contratante;
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(artComplementada.ArtID + 10)
                .ComArtComplementar(artComplementada)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(ProfissionalSistemaValidoParaEmissao())
                .ComObservacao("Observação")
                .AdicionarContratante(contratante)
                .ComTipoArt(artComplementada.TipoArtValorID)
                .ComDataConclusao(artComplementada.DataConclusao.Value.AddDays(2))
                .Criar();

            contratante.Art = art;
            return art;
        }
    }
}