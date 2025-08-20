using Test.Logic.Builders.Financeiro;
using Test.Logic.Builders.Financeiro.Boleto;

namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Termo
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Test.Logic.Builders.Cadastro.Endereco;
    using Test.Logic.Builders.Cadastro.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class TermoInscricaoDividaAtivaServiceTest : BaseDividaAtivaAdmServiceTest
    {
        private const string BancoDeArquivo = "bdTeste";
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;
        private readonly ITermoInscricaoDividaAtivaService service;
        private readonly Mock<IDividaAtivaLivroRepository> livroRepository;

        public TermoInscricaoDividaAtivaServiceTest()
        {
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            documentoService = new Mock<IDocumentoService>();
            livroRepository = new Mock<IDividaAtivaLivroRepository>();
            service = new TermoInscricaoDividaAtivaService(_repository.Object, dividaAtivaMemoriaCalculoService.Object, documentoProcessoAdmService.Object, documentoService.Object,livroRepository.Object);
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_Não_For_Possível_Obter_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var dividaAtiva = service.Gerar(0, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_Nao_Possuir_Livro_Ativo_Para_O_Exercicio_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();

            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio());
            
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_Nao_For_Possivel_Criar_Um_Novo_Documento_No_Processo_Adm_Do_Livro_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();

            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());

            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdmDocumento {EhValido = false});

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_O_Processo_Adm_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);

            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());

            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());

            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Situacao_Da_Divida_Nao_For_Notificacao_Gerada_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Mesma_Estiver_Em_Pagamento_E_Possuir_Boleto_Gerado_E_Nao_Vencido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.SaldoGuia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();

            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Mesma_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(Today.AddDays(5))
                .ComDividaAtivaCartaCobrancaID(159852)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .ComPagamento(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(0)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PAGO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            var memoriaCalculoDividaAtivaAI = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaAI.ValorOriginal)
                .ComValorAtualizado(dividaAtiva.DividaAtivaAI.ValorDevido)
                .ComCalculo("Cálculo")
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();

            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Mesma_Estiver_Com_A_Situacao_De_Pagamento_Em_Parcelamento_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();

            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID =
                ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;

            dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Notificacao_De_Inscricao_Nao_Possuir_Postagem_Deve_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Mesma_Estiver_Em_Pagamento_E_Possuir_Boleto_Gerado_E_Vencido_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .ComBoletoID(1456)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(159666)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento.AddDays(-1))
                .ComExercicio(Today.Year)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159635)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .ComSaldo(guia.SaldoGuia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();

            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Data_De_Recebimento_Do_AR_Acrescida_30_Dias_E_Maior_Que_A_Data_Atual_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.UltimoControlePostagem
                .DataRecebimento = Today.AddDays(-29);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Data_De_Publicacao_Em_Diario_Oficial_Acrescida_30_Dias_E_Maior_Que_A_Data_Atual_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.UltimoControlePostagem
                .DataRecebimento = null;

            dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID =
                ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL;

            dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.DataPublicacao =
                Today.AddDays(-29);

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_O_Interessado_Do_Processo_Adm_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Interessados.Last().Pessoa.Restricoes.Add(restricao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());

            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_Ea_Fase_Não_For_Administrativa_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.FaseValorID = EFaseDividaAtiva.Executiva;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);

            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());

            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_Endereço_De_Correspondência_Não_For_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var termoView = TermoView();
            termoView.EnderecoCorrespondenciaID = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, termoView, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_O_Usuario_Assinador_Não_For_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaTeste();
            var termoView = TermoView();
            termoView.UsuarioAssinadorID = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, termoView, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_E_A_Situacao_For_Carta_De_Cobranoaca_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            dividaAtiva.DividaAtivaCobrancaValida = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_O_Endereco_De_Correspondencia_ID_Deve_Corresponder_Ao_Informado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(TermoView().EnderecoCorrespondenciaID,dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.EnderecoCorrespondenciaID);
        }


        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_O_Usuario_Assinador_ID_Deve_Corresponder_Ao_Informado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(TermoView().UsuarioAssinadorID, dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.UsuarioAssinadorID);
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_A_Ultima_Cobranca_Valida_Deve_Ser_Termo_De_Inscricao()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao != null);
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_A_Memoria_De_Calculo_Foi_Gerada()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID,TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Any());
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_Verifica_Se_O_Se_Data_E_Usuario_De_Atualizacao_Foi_Gravado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DataAtualizacao.HasValue);
            Assert.True(dividaAtiva.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, dividaAtiva.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_Informando_Um_Novo_Endereco_Retornar_Sucesso()
        {
            var dividaAtiva = DividaTeste();

            var notificacaoTela = TermoView();
            notificacaoTela.EnderecoCorrespondenciaID = 0;
            notificacaoTela.EnderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComLogradouro("Rua Teste")
                .ComNumero("151")
                .ComBairro("Bairro Teste")
                .ComMunicipioID(15)
                .ComCep(" 79010480")
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());

            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, notificacaoTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.EnderecoCorrespondencia != null);
        }


        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_Verifica_Se_O_Se_Data_Emissao_E_Hoje()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.DataEmissao.Date);
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_Verifica_Se_O_Histórico_Foi_Criado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.Any(x => x.AcaoValorID == EAcaoDividaAtiva.Termo_de_Inscrição_Gerado));
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_O_Valor_Da_Cobranca_Deve_Ser_Igual_A_Somatoria_Da_Memoria_De_Calculo_Gerada()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.DividaAtivaCobrancaValida.Valor, dividaAtiva.DividaAtivaCobrancaValida.MemoriasDeCalculos.Sum(x => x.MemoriaCalculo.ValorAtualizado));
        }


        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_A_Mesma_Deve_Possuir_Um_Protocolo_Do_Tipo_Generico_Gerado()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProtocolo.Genérico, dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.Protocolo.TipoProtocoloValorID);
        }

        [Test]
        public void Ao_Gerar_Termo_De_Inscricao_O_Mesmo_Deve_Possuir_O__Processo_Adm_Preenchido()
        {
            var dividaAtiva = DividaTeste();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaAtiva);
            dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoProcessoAI(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            livroRepository.Setup(x => x.ObterUltimoAtivoDoExercicio()).Returns(LivroExercicio());
            documentoProcessoAdmService
                .Setup(d => d.NovoDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()))
                .Returns(DocumentoPendente());
            dividaAtiva = service.Gerar(dividaAtiva.DividaAtivaID, TermoView(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumentoID > 0);
            Assert.AreEqual(ESituacaoProcessoAdmDocumento.PENDENTE, dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumento.SituacaoValorID);
        }

        private DividaAtivaTermoInscricao TermoView()
        {
            return DividaAtivaTermoInscricaoBuilder
                .CriarNovoTermo()
                .ComEnderecoCorrespondenciaID(1)
                .ComUsuarioAssinadorID(6)
                .Criar();
        }
        private DividaAtivaMemoriaCalculo MemoriaTeste()
        {
            return DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComCalculo("Teste")
                .ComUsuarioCadastroID(5)
                .ComValorOriginal(900)
                .ComValorAtualizado(1000)
                .ComDataCadastro(Now)
                .Criar();
        }

        private ProcessoAdmDocumento DocumentoPendente()
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComProcessoAdministrativoID(1)
                .ComTitulo("Teste")
                .ComTexto("teste teste")
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }


        private ProcessoAdministrativo RetornoAnexo()
        {
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            return ProcessoAdministrativoBuilder
                 .CriarUmNovoProcessoAdministrativo()
                 .ComProcessoAdministrativoID(1)
                 .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                 .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                 .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                 .ComAssunto("Assunto")
                 .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                 .AdicionarDocumento(documento)
                 .Criar();
        }

        private DividaAtivaLivro LivroExercicio()
        {
            return DividaAtivaLivroBuilder
                .CrirNovoLivro()
                .ComDividaAtivaLivroID(5)
                .ComExercicio(Today.Year)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(2)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .Criar();
        }

        private DividaAtiva DividaTeste()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("65035520846")
                .ComPessoa(pessoaFisica)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuario)
                .AdicionarInteressado(interessado)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            var auto = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComValorDevido(500)
                .ComValorOriginal(450)
                .ComDataAutuacao(Today.AddYears(-2))
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Now.AddDays(-15))
                .ComDividaAtivaID(1)
                .ComDividaAtivaAI(auto)
                .ComDividaAtivaCobrancaValida(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComNotificacaoInscricao(DividaAtivaNotificacaoInscricaoBuilder
                        .CriarUmaNovaNotificacaoDeInscricao()
                        .ComDataEmissao(Today.AddDays(-60))
                        .ComProcessoAdmPostagem(
                            ProcessoAdmPostagemBuilder
                                .CriarUmNovoProcessoAdmPostagem()
                                .ComSituacaoPostagem(ESituacaoPostagem.RECEBIDO_AR)
                                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                                .ComUltimoControlePostagem(ControlePostagemBuilder
                                    .CriarUmNovoControlePostagem()
                                    .ComDataRecebimento(Today.AddDays(-31))
                                    .Criar())
                                .Criar()
                            )
                        .Criar())
                    .Criar())
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();
        }
    }
}