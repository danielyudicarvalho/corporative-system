namespace Test.Logic.Modules.Service.Art
{
    using Builders.Art;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Art;
    using global::Domain.Logic.Services.Art;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtTest : BaseServiceTest
    {
        private readonly IArtService _service;
        private readonly Mock<IArtRepository> _repositorio;

        public ArtTest()
        {
            var pessoaJuridicaRepository = new Mock<IPessoaJuridicaRepository>();
            var profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();

            _repositorio = new Mock<IArtRepository>();
            var repositorioCriterioCobranca = new Mock<ICriterioCobrancaRepository>();

            _repositorio.Setup(_ => _.Atualizar(It.IsAny<Art>())).Returns(true);

            _service = new ArtService(_repositorio.Object, repositorioCriterioCobranca.Object, profissionalSistemaRepository.Object, pessoaJuridicaRepository.Object);
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_E_Nao_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = _service.ValidarImpressaoArt(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_E_O_Usuario_Logado_Nao_For_O_Autor_Da_Art_E_Nem_Funcionario_Do_Crea_Retornar_Quebra_De_Regra()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtValidaParaImpressao());

            var art = _service.ValidarImpressaoArt(10, new UsuarioLogado { UsuarioID = 6666, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO });

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_E_Informar_Um_Contratante_Que_Nao_Eh_Da_Art_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtValidaParaImpressao();
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoArt(10, _usuarioLogado, new List<int> { 1 });

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_A_Situacao_Da_Art_For_Diferente_De_Ativa_Baixada_Ou_Concluída_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoArt(10, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_Que_Nao_E_A_Posteriori_E_A_Situacao_Da_Art_For_CONCLUÍDA_E_O_Boleto_Estiver_Vencido_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.SituacaoValorID = ESituacaoART.CONCLUÍDA;
            artBD.TituloFinanceiro.Guias.First().DataVencimento = Today.AddDays(-1);
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoArt(10, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_A_Posteriori_E_A_Situacao_Da_Art_For_CONCLUÍDA_E_O_Boleto_Estiver_Vencido_Retornar_Sucesso()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.SituacaoValorID = ESituacaoART.CONCLUÍDA;
            artBD.EhAposteriori = true;
            artBD.TituloFinanceiro.Guias.First().DataVencimento = Today.AddDays(-1);
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoArt(10, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_Baixada_Retornar_Sucesso()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.SituacaoValorID = ESituacaoART.BAIXADA;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoArt(10, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_Da_Art_Ativa_Retornar_Sucesso()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.SituacaoValorID = ESituacaoART.ATIVA;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoArt(10, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_Nao_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = _service.ValidarImpressaoBoleto(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_O_Usuario_Logado_Nao_For_O_Autor_Da_Art_E_Nem_Funcionario_Do_Crea_Retornar_Quebra_De_Regra()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtValidaParaImpressao());

            var art = _service.ValidarImpressaoBoleto(10, new UsuarioLogado { UsuarioID = 6666, GrupoAcessoID = (int)EGrupoAcesso.EXTERNO });

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_A_Mesma_Nao_Possuir_Boleto_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.TituloFinanceiro.Guias.First().Boleto = null;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoBoleto(10, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_O_Boleto_Estiver_Vencido_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.TituloFinanceiro.Guias.First().Boleto.DataVencimento = Today.AddDays(-1);
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoBoleto(10, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_O_Boleto_Nao_Estiver_Pendente_Ou_Baixado_Manual_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.TituloFinanceiro.Guias.First().Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoBoleto(10, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_O_Boleto_Estiver_PENDENTE_Retornar_Sucesso()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.TituloFinanceiro.Guias.First().Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoBoleto(10, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Impressao_De_Boleto_Da_Art_E_O_Boleto_Estiver_BAIXADO_MANUAL_Retornar_Sucesso()
        {
            var artBD = ArtValidaParaImpressao();
            artBD.TituloFinanceiro.Guias.First().Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_MANUAL;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = _service.ValidarImpressaoBoleto(10, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private Art ArtValidaParaImpressao()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComNumero($"13{Today.Year}123456")
                .ComProfissional(ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(_usuarioLogado.PessoaID)
                    .Criar())
                .ComTituloFinanceiro(TituloBuilder
                    .CriarUmTitulo()
                    .ComTituloID(147)
                    .ComSituacao(ESituacaoTitulo.ATIVO)
                    .ComValor(500)
                    .ComPagamento(500)
                    .ComSaldo(0)
                    .AdicionarGuia(GuiaBuilder
                        .CriarUmaGuia()
                        .ComGuiaID(10)
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComCriterioCobrancaID(157)
                        .ComValor(500)
                        .ComBoleto(BoletoBuilder
                            .CriarUmNovoBoleto()
                            .ComBoletoID(10)
                            .ComValor(500)
                            .ComSituacao(ESituacaoBoleto.PENDENTE)
                            .ComDataVencimento(Today)
                            .Criar())
                        .Criar())
                    .Criar())
                .ComSituacao(ESituacaoART.ATIVA)
                .Criar();
        }
    }
}