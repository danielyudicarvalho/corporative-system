namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo3
{
    using Builders.DividaAtiva;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DividaAtivaAdmFisicaPasso3ServiceTest : BaseDividaAtivaAdmFisicaTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>()));

            var dividaAtiva = _service.SalvarDadosPasso3(1, new DividaAtivaCartaCobranca(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_PréCadastro_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, DividaAtivaCartaCobrancaPasso3(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_O_Passo2_Não_Tenha_Sido_Preenchido_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.Anuidades.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, DividaAtivaCartaCobrancaPasso3(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_De_Vencimento_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.DataVencimento = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_De_Emissao_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.DataEmissao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_De_Vencimento_Tenha_Sido_Informada_E_Seja_Menor_Que_A_Data_Do_Recebimento_Do_Processo_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.DataVencimento = dividaAtiva.DataRecebimento.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_De_Emissao_Tenha_Sido_Informada_E_Seja_Menor_Que_A_Data_Do_Recebimento_Do_Processo_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.DataEmissao = dividaAtiva.DataRecebimento.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_De_Emissao_For_Maior_Que_A_Data_Do_Vencimento_Do_Processo_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.DataEmissao = (dividaAtivaCartaCobranca.DataVencimento ?? Today).AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_Da_Postagem_Do_AR_Tenha_Sido_Informada_E_Número_Do_AR_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.NumeroAR = null;
            dividaAtivaCartaCobranca.DataPostagemAR = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_Da_Postagem_Do_AR_Tenha_Sido_Informada_E_Seja_Menor_Que_A_Data_Do_Recebimento_Do_Processo_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.NumeroAR = "123456";
            dividaAtivaCartaCobranca.DataPostagemAR = dividaAtiva.DataRecebimento.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_Da_Postagem_Do_AR_Tenha_Sido_Informada_E_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.NumeroAR = "123456";
            dividaAtivaCartaCobranca.DataPostagemAR = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_Do_Recebimento_Do_AR_Tenha_Sido_Informada_E_A_Data_Da_Postagem_Do_AR_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.DataPostagemAR = null;
            dividaAtivaCartaCobranca.DataRecebimentoAR = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_Do_Recebimento_Do_AR_Tenha_Sido_Informada_E_Seja_Menor_Que_A_Data_Da_Postagem_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.NumeroAR = "123456";
            dividaAtivaCartaCobranca.DataPostagemAR = Today.AddDays(-1);
            dividaAtivaCartaCobranca.DataRecebimentoAR = dividaAtivaCartaCobranca.DataPostagemAR.Value.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Data_Do_Recebimento_Do_AR_Tenha_Sido_Informada_E_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo3()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.NumeroAR = "123456";
            dividaAtivaCartaCobranca.DataRecebimentoAR = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Não_A_Dívida_Ativa_Não_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobranca.NumeroAR = null;
            dividaAtivaCartaCobranca.DataRecebimentoAR = null;
            dividaAtivaCartaCobranca.DataPostagemAR = null;
            dividaAtivaCartaCobranca.DataVencimento = MinValue;
            dividaAtivaCartaCobranca.DataEmissao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Sim_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaPasso3();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobranca, 10, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Uma_Edição_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Sim_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataPostagemAR(Today.AddDays(-1))
                .ComDataRecebimentoAR(Today.AddDays(-1))
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, DividaAtivaCartaCobrancaPasso3(), 100, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Uma_Edição_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Sim_E_A_Cobrança_Esteja_Cancelada_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataPostagemAR(Today.AddDays(-2))
                .ComDataRecebimentoAR(Today.AddDays(-1))
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.CANCELADA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, DividaAtivaCartaCobrancaPasso3(), 10, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Uma_Edição_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Não_E_A_Cobrança_Esteja_Ativa_A_Dívida_Ativa_Não_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataPostagemAR(Today.AddDays(-2))
                .ComDataRecebimentoAR(Today.AddDays(-1))
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            var dividaAtivaCartaCobrancaPasso = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobrancaPasso.NumeroAR = null;
            dividaAtivaCartaCobrancaPasso.DataRecebimentoAR = null;
            dividaAtivaCartaCobrancaPasso.DataPostagemAR = null;
            dividaAtivaCartaCobrancaPasso.DataVencimento = MinValue;
            dividaAtivaCartaCobrancaPasso.DataEmissao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobrancaPasso, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Sim_Os_Campos_Salvos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobrancaPasso = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobrancaPasso.DataPostagemAR = Today;
            dividaAtivaCartaCobrancaPasso.DataRecebimentoAR = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobrancaPasso, 10, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.NumeroAR, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.NumeroAR);
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.DataVencimento, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataVencimento);
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.DataPostagemAR, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataPostagemAR);
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.DataRecebimentoAR, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataRecebimentoAR);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_Em_Uma_Edição_Em_Que_O_Campo_Foi_Gerada_Carta_De_Cobrança_Seja_Sim_Os_Campos_Salvos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var dividaAtiva = DividaAtiva();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataPostagemAR(Today.AddDays(-2))
                .ComDataRecebimentoAR(Today.AddDays(-1))
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            var dividaAtivaCartaCobrancaPasso = DividaAtivaCartaCobrancaPasso3();
            dividaAtivaCartaCobrancaPasso.DataPostagemAR = Today;
            dividaAtivaCartaCobrancaPasso.DataRecebimentoAR = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso3(1, dividaAtivaCartaCobrancaPasso, 10, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança));
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.NumeroAR, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.NumeroAR);
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.DataVencimento, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataVencimento);
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.DataPostagemAR, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataPostagemAR);
            Assert.AreEqual(dividaAtivaCartaCobrancaPasso.DataRecebimentoAR, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.DataRecebimentoAR);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Último_Passo_Da_Lista()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso3(1, DividaAtivaCartaCobrancaPasso3(), 10, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(dividaAtiva.UltimoPasso, dividaAtiva.Passos.LastOrDefault());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo3_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Passo3()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso3(1, DividaAtivaCartaCobrancaPasso3(), 10, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(EPassoDividaAtiva.Passo_3________Informações_da_Carta_de_Cobrança, dividaAtiva.UltimoPasso.PassoValorID);
        }

        private DividaAtivaCartaCobranca DividaAtivaCartaCobrancaPasso3()
        {
            return DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDataVencimento(DividaAtiva().DataRecebimento.AddDays(10))
                .ComDataEmissao(DividaAtiva().DataRecebimento.AddDays(1))
                .ComNumeroAR("AR123456BR")
                .Criar();
        }
        private DividaAtiva DividaAtiva()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("68987725383")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComNumeroProtocolo($"{Today.Year}123456789")
                .AdicionarInteressado(interessado)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(Today.Year - 4)
                .ComValorOriginal(500)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 4))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(Today.Year - 3)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 3))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(600)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo)
                .ComData(Today)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(547)
                .ComCep("99999999")
                .ComBairro("Bairro")
                .ComComplemento("Complemento")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("159")
                .Criar();
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(1)
                .ComDataAutuacao(Today.AddDays(-20))
                .ComValorDevido(500)
                .ComIrregularidadeFiscalizadaID(50)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                .ComDataTermoInicial(Today.AddDays(60))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today.AddDays(-10))
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDividaAtivaAI(dividaAtivaAI)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();
        }
    }
}