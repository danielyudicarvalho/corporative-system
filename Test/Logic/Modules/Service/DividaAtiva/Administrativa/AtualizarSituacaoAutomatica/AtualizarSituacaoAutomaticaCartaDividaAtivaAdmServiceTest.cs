namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.AtualizarSituacaoAutomatica
{
    using Builders.Cadastro.Postagem;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoAutomaticaDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Carta_De_Cobrança_Sem_Data_Do_Recebimento_Do_AR_Físico_A_Data_De_Vencimento_Da_Carta_De_Cobrança_Não_Deve_Sofrer_Alteração()
        {
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1574)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(cartaCobranca)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var dataVencimentoOriginal = dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dataVencimentoOriginal, dividaAtivaAtualizada.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Carta_De_Cobrança_Com_Data_Do_Recebimento_Do_AR_Físico_A_Nova_Data_De_Vencimento_Da_Carta_De_Cobrança_Deve_Ser_Data_Do_Recebimento_Do_AR_Acrescida_De_20_Dias()
        {
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1574)
                .ComDataRecebimentoAR(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(cartaCobranca)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var novaDataVencimento = (cartaCobranca.DataRecebimentoAR ?? MinValue).AddDays(20);
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(novaDataVencimento, dividaAtivaAtualizada.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Data_Vencimento_Carta_Cobrança, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Carta_De_Cobrança_Sem_Data_Do_Recebimento_Do_AR_E_Sem_Data_Da_Publicação_A_Data_De_Vencimento_Da_Carta_De_Cobrança_Não_Deve_Sofrer_Alteração()
        {
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .Criar();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1574)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var dataVencimentoOriginal = dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dataVencimentoOriginal, dividaAtivaAtualizada.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Carta_De_Cobrança_Com_Data_Do_Recebimento_Do_AR_A_Nova_Data_De_Vencimento_Da_Carta_De_Cobrança_Deve_Ser_A_Data_Do_Recebimento_Do_AR_Acrescida_De_20_Dias()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(147852)
                .ComDataRecebimento(Today)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComUltimoControlePostagem(controlePostagem)
                .Criar();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1574)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var novaDataVencimento = (controlePostagem.DataRecebimento ?? MinValue).AddDays(20);
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(novaDataVencimento, dividaAtivaAtualizada.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Data_Vencimento_Carta_Cobrança, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Carta_De_Cobrança_Com_Data_Da_Publicação_A_Nova_Data_De_Vencimento_Da_Carta_De_Cobrança_Deve_Ser_Data_Da_Publicação_Acrescida_De_20_Dias()
        {
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComDataPublicacao(Today)
                .Criar();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1574)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var novaDataVencimento = (processoAdmPostagem.DataPublicacao ?? MinValue).AddDays(20);
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(novaDataVencimento, dividaAtivaAtualizada.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Data_Vencimento_Carta_Cobrança, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Carta_De_Cobrança_Com_Data_De_Vencimento_Preenchida_A_Data_De_Vencimento_Da_Carta_De_Cobrança_Não_Deve_Sofrer_Alteração()
        {
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .Criar();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1574)
                .ComDataVencimento(Today.AddDays(1))
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(cartaCobranca)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var dataVencimentoOriginal = dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento;
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());
            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dataVencimentoOriginal, dividaAtivaAtualizada.DividaAtivaCobrancaValida.CartaCobranca.DataVencimento);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
    }
}