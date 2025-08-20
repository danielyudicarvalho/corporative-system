namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.Excluido = true;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.ProfissionalID++;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_A_ART_Não_Seja_Do_Tipo_Obra_Serviço_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Em_Que_A_ART_Não_Possua_Contratante_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.Contratantes.Clear();

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Realizado_O_Campo_EhAposteriori_Da_ART_Deve_Corresponder_Ao_Campo_EhAposteriori_Da_Obra_Serviço()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            var dadosObraServicoTela = DadosObraServicoTela();
            dadosObraServicoTela.PrevisaoTermino = Today.AddDays(-1);
            dadosObraServicoTela.DataInicio = dadosObraServicoTela.PrevisaoTermino.AddDays(-1);
            dadosObraServicoTela.DataCelebracaoContrato = dadosObraServicoTela.DataInicio.AddDays(-1);
            dadosObraServicoTela.EhAposteriori = true;

            art.InformarDadosObraServico(dadosObraServicoTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(dadosObraServicoTela.EhAposteriori, art.EhAposteriori);
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            var dadosObraServicoTela = DadosObraServicoTela();

            art.InformarDadosObraServico(dadosObraServicoTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(dadosObraServicoTela.DataCelebracaoContrato, art.Contratantes.First().ObraServicoArt.DataCelebracaoContrato);
            Assert.AreEqual(dadosObraServicoTela.DataInicio, art.Contratantes.First().ObraServicoArt.DataInicio);
            Assert.AreEqual(dadosObraServicoTela.PrevisaoTermino, art.Contratantes.First().ObraServicoArt.PrevisaoTermino);
            Assert.AreEqual(dadosObraServicoTela.EhAposteriori, art.Contratantes.First().ObraServicoArt.EhAposteriori);
            Assert.AreEqual(dadosObraServicoTela.EhPericiaJudicial, art.Contratantes.First().ObraServicoArt.EhPericiaJudicial);
            Assert.AreEqual(dadosObraServicoTela.NumeroContrato, art.Contratantes.First().ObraServicoArt.NumeroContrato);
            Assert.AreEqual(dadosObraServicoTela.CustoObraValorContrato, art.Contratantes.First().ObraServicoArt.CustoObraValorContrato);
            Assert.AreEqual(dadosObraServicoTela.CodigoObraPublica, art.Contratantes.First().ObraServicoArt.CodigoObraPublica);
            Assert.AreEqual(dadosObraServicoTela.TipoAcaoInstitucionalValorID, art.Contratantes.First().ObraServicoArt.TipoAcaoInstitucionalValorID);
            Assert.AreEqual(dadosObraServicoTela.NumeroConvenio, art.Contratantes.First().ObraServicoArt.NumeroConvenio);
            Assert.AreEqual(dadosObraServicoTela.Convenio?.ConvenioID, art.Contratantes.First().ObraServicoArt.ConvenioID);
            Assert.AreEqual(dadosObraServicoTela.TipoProprietarioID, art.Contratantes.First().ObraServicoArt.TipoProprietarioID);
            Assert.AreEqual(dadosObraServicoTela.CpfCnpjProprietario, art.Contratantes.First().ObraServicoArt.CpfCnpjProprietario);
            Assert.AreEqual(dadosObraServicoTela.NomeProprietario, art.Contratantes.First().ObraServicoArt.NomeProprietario);
            Assert.AreEqual(dadosObraServicoTela.FinalidadeArtID, art.Contratantes.First().ObraServicoArt.FinalidadeArt?.FinalidadeArtID);
            Assert.AreEqual(dadosObraServicoTela.Enderecos.Count, art.Contratantes.First().ObraServicoArt.Enderecos.Count);
            Assert.True(dadosObraServicoTela.Enderecos.All(e => art.Contratantes.First().ObraServicoArt.Enderecos.Any(end => end.ToString() == e.ToString())));
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Realizado_O_Passo_Atual_Deve_Ser_Passo_4_Dados_Da_Obra_Serviço()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Realizado_O_Maior_Passo_Deve_Ser_Passo_4_Dados_Da_Obra_Serviço()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_4________Dados_da_Obra__Serviço.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Dados_Da_Obra_Serviço_Realizado_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_4_Dados_Da_Obra_Serviço_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissaoNoPassoDaObraServico();
            art.MaiorPasso = (int)EPassoArtObraServico.Passo_5________Atividade_Técnica;
            art.MaiorPassoDescricao = EPassoArtObraServico.Passo_5________Atividade_Técnica.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;

            art.InformarDadosObraServico(DadosObraServicoTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private ObraServicoArt DadosObraServicoTela()
        {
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
                .Criar();
        }
        private Art ArtValidaParaContinuarEmissaoNoPassoDaObraServico()
        {
            var art = ArtValidaParaContinuarEmissao();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(10)
                .ComArt(art)
                .Criar();
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(150)
                .Criar();

            art.EmpresaContratada = empresaContratada;
            art.EmpresaContratadaID = empresaContratada.PessoaID;
            art.Contratantes.Add(contratante);
            return art;
        }
    }
}