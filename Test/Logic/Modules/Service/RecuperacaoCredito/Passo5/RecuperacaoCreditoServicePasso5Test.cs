namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo5
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class RecuperacaoCreditoServicePasso5Test
    {
        private readonly IRecuperacaoCreditoService service;
        private readonly Mock<IRecuperacaoCreditoRepository> repository;
        private readonly Mock<IRecuperacaoCreditoCalendarioRepository> calendarioRepository;
        private readonly Mock<IPessoaRepository> pessoaRepository;
        private readonly Mock<INovoProcessoAdministrativoService> processoAdmService;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { PessoaID = 3, UsuarioID = 6 };
        private const string nomeBanco = "bancoTeste";
        private readonly Anexo _anexo = new Anexo();

        public RecuperacaoCreditoServicePasso5Test()
        {
            repository = new Mock<IRecuperacaoCreditoRepository>();
            calendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            pessoaRepository = new Mock<IPessoaRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);
            processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();

            documentoService = new Mock<IDocumentoService>();
            documentoService.Setup(x => x.ObterAtivoAutomaticoPorServicoIDTipoDocumento(It.IsAny<int>(), It.IsAny<ETipoDocumentoAutomatico>())).Returns(DocumentoBuilder.CriarUmNovoDocumento().ComDocumentoID(5).Criar());

            documentoProcessoAdmService.Setup(x => x.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .AdicionarDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Criar())
                    .ComProcessoAdministrativoID(5).Criar());

            documentoProcessoAdmService.Setup(x => x.SolicitarAssinaturaDocumento(It.IsAny<int>(), It.IsAny<IList<int>>(), It.IsAny<ProcessoAdmControleAssinatura>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .AdicionarDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento().ComProcessoAdmDocumentoID(5).ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Criar())
                    .ComProcessoAdministrativoID(5).Criar());

            service = new RecuperacaoCreditoService(repository.Object, calendarioRepository.Object,
                pessoaRepository.Object, processoAdmService.Object, documentoProcessoAdmService.Object,
                documentoService.Object, null);

        }

        [Test]
        public void Ao_Salvar_Passo_5_E_Não_Encontrar_A_Recuperação_De_Crédito_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var recuperacaoCredito = service.SalvarPasso5(0, _anexo, nomeBanco, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo_5_E_O_Passo_Não_For_Finalizar_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoPJValida();
            recuperacaoBD.PassoValorID = EPassoRecuperacaoCredito.Passo_3________Parcelamento;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);

            var recuperacaoCredito = service.SalvarPasso5(1, _anexo, nomeBanco, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Salvar_Passo_5_E_A_Situação_Não_For_Pendente_Retornar_Quebra_De_Regra()
        {
            var recuperacaoBD = RecuperacaoCreditoPJValida();
            recuperacaoBD.SituacaoValorID = ESituacaoRecuperacaoCredito.ATIVA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacaoBD);

            var recuperacaoCredito = service.SalvarPasso5(1, _anexo, nomeBanco, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Salvar_Passo_5_A_Situação_Da_Recuperação_Deve_Ser_Aguardando_Assinatura()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoPJValida());

            var recuperacaoCredito = service.SalvarPasso5(1, _anexo, nomeBanco, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA, recuperacaoCredito.SituacaoValorID);
            Assert.True(recuperacaoCredito.Situacoes.Any(x => x.SituacaoValorID == ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA));
        }

        [Test]
        public void Ao_Salvar_Passo_5_O_Mesmo_Deve_Possuir_ProcessoAdmDocumentoID()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(RecuperacaoCreditoPJValida());

            var recuperacaoCredito = service.SalvarPasso5(1, _anexo, nomeBanco, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.ProcessoAdmDocumentoID.HasValue);
        }

        private RecuperacaoCredito RecuperacaoCreditoPJValida()
        {
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComRecuperacaoCreditoCalendarioID(4)
                .ComExercicio(Today.Year)
                .ComDataInicio(Today.AddMonths(-1))
                .ComDataFim(Today.AddMonths(5))
                .ComDataLimiteDebito(new DateTime(Today.AddYears(-1).Year, 12, 31))
                .ComQuantidadeMaximaParcelas(12)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario.ATIVO)
                .ComDataCadastro(Today)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComCnpj("78232667000107")
                .ComNome("Devedor Teste")
                .ComRazaoSocial("Razao Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(500, calendario.DataLimiteDebito.Year)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(5)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSenha("sdfsfafsdfdsfadsfs")
                .ComPessoaID(empresa.PessoaID)
                .ComUsuarioGrupoAcessoPerfilEmpresa()
                .ComEmail("teste@teste.com")
                .Criar();
            empresa.GrupoAcessos.Add(usuario.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil.GrupoAcesso);
            var processo = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComServicoID((int)EServico.Recuperação_de_Crédito________Dívida_Ativa)
                .Criar();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.CADIN)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComPrimeiraAnuidade(calendario.DataLimiteDebito.Year - 1)
                .ComSegundaAnuidade(calendario.DataLimiteDebito.Year)
                .ComAno(calendario.DataLimiteDebito.Year)
                .ComValorTotalDevido(600)
                .ComValorInicialDevido(300)
                .ComValorAtualizado(400)
                .ComValorJurosMora(200)
                .ComNumeroProcesso("1543213213")
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComNumeroParcela(1)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today)
                .ComValor(100)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(10)
                .ComTotalDeParcelas(1)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComPessoa(empresa)
                .ComProcessoAdministrativo(processo)
                .ComRazaoSocial(empresa.RazaoSocial)
                .ComRecuperacaoCreditoCalendario(calendario)
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComPasso(EPassoRecuperacaoCredito.Passo_5________Finalizar)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComUsuarioRepresentanteLegalID(usuario.UsuarioID)
                .ComUsuarioColaboradorCREAID(4)
                .ComUsuarioPrimeiraTestemunhaID(6)
                .ComUsuarioSegundaTestemunhaID(9)
                .ComRecuperacaoCreditoID(1)
                .ComUsuarioCadastroID(12)
                .ComDataCadastro(Now)
                .ComTitulo(titulo)
                .AdicionarDividaAtiva(dividaAtiva)
                .AdicionarParcela(parcela)
                .Criar();
        }
    }
}