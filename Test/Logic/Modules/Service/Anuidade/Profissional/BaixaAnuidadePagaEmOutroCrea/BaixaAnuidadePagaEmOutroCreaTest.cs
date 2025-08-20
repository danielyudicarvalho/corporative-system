namespace Test.Logic.Modules.Service.Anuidade.Profissional.BaixaAnuidadePagaEmOutroCrea
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Services.Anuidade.BaixaAnuidadeOutroCrea;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class BaixaAnuidadePagaEmOutroCreaTest
    {
        private readonly ISolicitacaoBaixaAnuidadeService _service;
        private readonly Mock<ISolicitacaoBaixaAnuidadeRepository> _repositorioSolicitacaoBaixaAnuidade;
        private readonly Mock<IProfissionalSistemaRepository> _repositorioProfissionalSistema;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", GrupoAcessoID = 1, UsuarioID = 10, PessoaID = 1 };

        public BaixaAnuidadePagaEmOutroCreaTest()
        {
            _repositorioSolicitacaoBaixaAnuidade = new Mock<ISolicitacaoBaixaAnuidadeRepository>();
            _repositorioProfissionalSistema = new Mock<IProfissionalSistemaRepository>();
            var criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            var repositorioFeriado = new Mock<IFeriadoRepository>();
            var protocoloService = new Mock<IProtocoloService>();
            var anexoService = new Mock<IAnexoService>();


            ConfigurarMok(repositorioFeriado, protocoloService, anexoService);

            _service = new SolicitacaoBaixaAnuidadeService(_repositorioSolicitacaoBaixaAnuidade.Object, repositorioFeriado.Object, protocoloService.Object, _repositorioProfissionalSistema.Object, criterioCobrancaRepository.Object, anexoService.Object);
        }

        [Test]
        public void Dado_Profissional_Inativo_Ao_Chamar_Método_PodeRealizarSolicitação_Deve_Permitir_Realizar_A_Solicitação()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .Criar();
            _repositorioProfissionalSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var solicitacaoBaixaAnuidade = _service.PodeRealizarSolicitacao(profissionalSistema);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Ativo_Ao_Chamar_Método_PodeRealizarSolicitação_Deve_Permitir_Realizar_A_Solicitação()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            _repositorioProfissionalSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var solicitacaoBaixaAnuidade = _service.PodeRealizarSolicitacao(profissionalSistema);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Anuidades_Ja_Vinculadas_A_Solicitação_Ao_Chamar_Método_PodeRealizarSolicitação_Não_Deve_Permitir_Realizar_A_Solicitação()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeVinculadaSolicitacaoDeBaixaDeAnuidadePagaEmOutroCrea(Today.Year - 2)
                .ComAnuidadeVinculadaSolicitacaoDeBaixaDeAnuidadePagaEmOutroCrea(Today.Year - 1)
                .ComAnuidadeVinculadaSolicitacaoDeBaixaDeAnuidadePagaEmOutroCrea(Today.Year)
                .Criar();
            _repositorioProfissionalSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var solicitacaoBaixaAnuidade = _service.PodeRealizarSolicitacao(profissionalSistema);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Solicitação_Ativa_E_Com_Parcelas_Em_Aberto_Ao_Chamar_Método_PodeRealizarSolicitação_Não_Deve_Permitir_Realizar_A_Solicitação()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComSolicitacaoDeBaixaDeAnuidadePagaEmOutroCreaEmAberto(new List<int> { Today.Year, Today.Year - 1 })
                .Criar();
            _repositorioProfissionalSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var solicitacaoBaixaAnuidade = _service.PodeRealizarSolicitacao(profissionalSistema);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Crea_De_Pagamento_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                //.ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                .ComDataDoPagamento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Exercícios_De_Pagamento_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComDataDoPagamento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                //.ComAnos(new List<int> { Today.Year })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_Exercícios_De_Pagamento_Com_Intervalo_Maiores_Que_Dois_Exercícios_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComDataDoPagamento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .ComAnos(new List<int> { Today.Year, Today.Year - 2 })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Anexos_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComDataDoPagamento(Today)
                .ComAnos(new List<int> { Today.Year })
                //.ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_ProfissionalSistemaID_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                .ComDataDoPagamento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Esteja_Parcelada_Sem_Data_Do_Primeiro_Vencimento_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                .Parcelada()
                .ComTotalParcelas(5)
                .ComParcelasJaPagas(new List<int> { 1 })
                //.ComDataDoPrimeiroVencimento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Esteja_Parcelada_Sem_Total_De_Parcelas_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                .Parcelada()
                //.ComTotalParcelas(5)
                .ComParcelasJaPagas(new List<int> { 1 })
                .ComDataDoPrimeiroVencimento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Esteja_Parcelada_Sem_Parcelas_Já_Pagas_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                .Parcelada()
                .ComTotalParcelas(5)
                //.ComParcelasJaPagas(new List<int> { 1 })
                .ComDataDoPrimeiroVencimento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Esteja_Parcelada_Sem_Data_De_Pagamento_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                //.ComDataDoPagamento(Today)
                .ComAnexos(new List<Anexo> { new Anexo() })
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_As_Parcelas_Geradas_Não_Tenham_Histórico_Não_Deve_Permitir_Salvar_A_Solicitação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder
                .CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComConselhoRegional(EConselhoRegional.CREA___AC)
                .ComAnos(new List<int> { Today.Year })
                .ComAnexos(new List<Anexo> { new Anexo() })
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Parcelada()
                .ComTotalParcelas(5)
                .ComDataDoPrimeiroVencimento(Today)
                .Criar();

            solicitacaoBaixaAnuidade = _service.Inserir(solicitacaoBaixaAnuidade, string.Empty, _usuarioLogado);
            var todasAsParcelasTemHistorico = solicitacaoBaixaAnuidade.ParcelasValidas.All(p => p.Historico.Any());

            Assert.True(todasAsParcelasTemHistorico, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        private void ConfigurarMok(Mock<IFeriadoRepository> repositorioFeriado, Mock<IProtocoloService> protocoloService, Mock<IAnexoService> anexoService)
        {
            anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(new Protocolo { NumeroProtocolo = "20170000000", TipoProtocoloValorID = ETipoProtocolo.Baixa_Anuidade, Tipo = "B" });
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.Inserir(It.IsAny<SolicitacaoBaixaAnuidade>())).Returns(true);
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade().Criar());
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.Atualizar(It.IsAny<SolicitacaoBaixaAnuidade>())).Returns(true);
            repositorioFeriado.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Now);
            _repositorioProfissionalSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaBuilder.CriarUmNovoProfissional().ComSituacao(ESituacaoProfissionalSistema.ATIVO).Criar());
        }
    }
}