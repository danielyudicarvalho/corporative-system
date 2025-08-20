namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.CADIN
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.Postagem;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtualizarInformacoesCADINDividaAtivaAdmServiceTest : BaseCADINDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_O_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.InformarDataCADIN(1, InformarDataCADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, InformarDataCADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_O_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_CADIN_Ou_Aguardando_Prazo_CADIN_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CDA_GERADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, InformarDataCADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_O_Processo_De_Dívida_Ativa_Que_Não_Possua_Cobrança_Ativa_Do_Tipo_CADIN_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.Cobrancas.ToList().ForEach(c => c.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, InformarDataCADINTela(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_O_Tipo_Da_Data_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_A_Data_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.Data = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_A_Data_Tenha_Sido_Informada_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.Data = MinValue;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_A_Data_Seja_Futura_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.Data = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_E_Informar_A_Data_Seja_Menor_Que_A_Data_Do_Último_Histórico_Deve_Retornar_Quebra_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var dataInclusao = Today.AddDays(-1);
            var historicoInclusao = DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComAcao(EAcaoDividaAtivaCADIN.Atualizar_Data)
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData(dataInclusao)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.Historicos.Add(historicoInclusao);
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.Data = dataInclusao.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Invalida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.Justificativa = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_O_CADIN_Deve_Possuir_Histórico_Valido()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, InformarDataCADINTela(), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.CADIN.Historicos.Any(historico => historico.AcaoValorID == EAcaoDividaAtivaCADIN.Atualizar_Data));
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_O_CADIN_Deve_Possuir_Histórico_Com_As_Informações_Informadas_Pelo_Usuário()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.CADIN.Historicos.Any(historico => historico.TipoDataValorID == informarDataCADINTela.TipoDataValorID && historico.Data == informarDataCADINTela.Data && historico.Justificativa == informarDataCADINTela.Justificativa));
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Inclusão_E_A_Data_Seja_Maior_Que_A_Data_Do_Recebimento_Do_AR_Acrescida_De_90_Dias_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_CADIN()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN;
            var dataCadastroAR = Now.AddDays(-100);
            var dataRecebimentoAR = dataCadastroAR.AddDays(2);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(dataCadastroAR)
                .ComDataPostagem(dataRecebimentoAR.AddDays(-1))
                .ComDataRecebimento(dataRecebimentoAR)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComUltimoControlePostagem(controle)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem = processoAdmPostagem;
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Inclusão;
            informarDataCADINTela.Data = dataRecebimentoAR.AddDays(91);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CADIN, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Inclusão_E_A_Data_Seja_Maior_Que_A_Data_Do_Recebimento_Do_AR_Acrescida_De_90_Dias_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_Atualiza_Situação_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN;
            var dataCadastroAR = Now.AddDays(-100);
            var dataRecebimentoAR = dataCadastroAR.AddDays(2);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(dataCadastroAR)
                .ComDataPostagem(dataRecebimentoAR.AddDays(-1))
                .ComDataRecebimento(dataRecebimentoAR)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComUltimoControlePostagem(controle)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem = processoAdmPostagem;
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Inclusão;
            informarDataCADINTela.Data = dataRecebimentoAR.AddDays(91);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CADIN, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Inclusão_E_A_Data_Seja_Maior_Que_A_Data_Da_Publicação_Em_Diário_Oficial_Acrescida_De_90_Dias_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_CADIN()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN;
            var dataPublicacao = Now.AddDays(-92);
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComDataPublicacao(dataPublicacao)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem = processoAdmPostagem;
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Inclusão;
            informarDataCADINTela.Data = dataPublicacao.AddDays(91);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Inclusão_E_A_Data_Seja_Maior_Que_A_Data_Da_Publicação_Em_Diário_Oficial_Acrescida_De_90_Dias_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_Atualiza_Situação_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN;
            var dataPublicacao = Now.AddDays(-92);
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComDataPublicacao(dataPublicacao)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem = processoAdmPostagem;
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Inclusão;
            informarDataCADINTela.Data = dataPublicacao.AddDays(91);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Inclusão_E_A_Data_Seja_Menor_Que_A_Data_Do_Recebimento_Do_AR_Acrescida_De_90_Dias_A_Situação_Do_Processo_De_Dívida_Ativa_Não_Deve_Ser_Alterada()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN;
            var situacaoOriginal = dividaAtiva.SituacaoValorID;
            var dataCadastroAR = Now.AddDays(-100);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(dataCadastroAR)
                .ComDataPostagem(dataCadastroAR.AddDays(1))
                .ComDataRecebimento(dataCadastroAR.AddDays(2))
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComUltimoControlePostagem(controle)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem = processoAdmPostagem;
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Inclusão;
            informarDataCADINTela.Data = (controle.DataRecebimento ?? Today).AddDays(50);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoOriginal, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Inclusão_E_A_Data_Seja_Menor_Que_A_Data_Da_Publicação_Em_Diário_Oficial_Acrescida_De_90_Dias_A_Situação_Do_Processo_De_Dívida_Ativa_Não_Deve_Ser_Alterada()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN;
            var situacaoOriginal = dividaAtiva.SituacaoValorID;
            var dataPublicacao = Now.AddDays(-92);
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComProcessoAdmPostagemID(15645)
                .ComDataPublicacao(dataPublicacao)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.CADIN.ProcessoAdmPostagem = processoAdmPostagem;
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Inclusão;
            informarDataCADINTela.Data = dataPublicacao.AddDays(40);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(situacaoOriginal, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_O_Processo_De_Dívida_Ativa_Não_Deve_Possuir_Cobrança_De_CADIN_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN));
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_E_O_Processo_De_Dívida_Não_Possua_Cobrança_Anterior_Válida_O_Campo_DividaAtivaCobrancaValidaID_Do_Processo_De_Dívida_Ativa_Não_Deve_Estar_Preenchido()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.DividaAtivaCobrancaValidaID.HasValue);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaCobrancaValida);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_E_O_Processo_De_Dívida_Não_Possua_Cobrança_Anterior_Válida_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_Gerado()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.GERADO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_E_O_Processo_De_Dívida_Possua_Carta_De_Cobrança_Gerada_O_Campo_DividaAtivaCobrancaValidaID_Do_Processo_De_Dívida_Ativa_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Cobrança_Da_Carta_De_Cobrança()
        {
            var dividaAtiva = DividaAtivaValida();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1555)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1555)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);
            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValidaID.HasValue);
            Assert.AreEqual(cobranca.DividaAtivaCobrancaID, dividaAtiva.DividaAtivaCobrancaValidaID);
            Assert.AreEqual(cobranca, dividaAtiva.DividaAtivaCobrancaValida);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_E_O_Processo_De_Dívida_Possua_CDA_Gerada_O_Campo_DividaAtivaCobrancaValidaID_Do_Processo_De_Dívida_Ativa_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Cobrança_De_CDA()
        {
            var dividaAtiva = DividaAtivaValida();
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComCertidaoDividaAtiva(cda)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValidaID.HasValue);
            Assert.AreEqual(cobranca.DividaAtivaCobrancaID, dividaAtiva.DividaAtivaCobrancaValidaID);
            Assert.AreEqual(cobranca, dividaAtiva.DividaAtivaCobrancaValida);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_E_O_Processo_De_Dívida_Possua_Carta_De_Cobrança_Gerada_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_Carta_De_Cobrança_Gerada()
        {
            var dividaAtiva = DividaAtivaValida();
            var cartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(1555)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1555)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComCartaCobranca(cartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_E_O_Processo_De_Dívida_Possua_CDA_Gerada_A_Situação_Do_Processo_De_Dívida_Ativa_Deve_Ser_CDA_Gerada()
        {
            var dividaAtiva = DividaAtivaValida();
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCertidaoDividaAtiva(cda)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.CDA_GERADA, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Data_CADIN_Realizado_Em_Que_A_Data_Seja_De_Exclusão_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_Retirado_Do_CADIN_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            var informarDataCADINTela = InformarDataCADINTela();
            informarDataCADINTela.TipoDataValorID = ETipoDataCADIN.Exclusão;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarDataCADIN(dividaAtiva.DividaAtivaID, informarDataCADINTela, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Retirado_do_CADIN, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        private DividaAtivaCADINHistorico InformarDataCADINTela()
        {
            return DividaAtivaCADINHistoricoBuilder
                .CriarUmNovoHistorico()
                .ComJustificativa("Justificativa")
                .ComTipoData(ETipoDataCADIN.Inclusão)
                .ComData(Today)
                .Criar();
        }
        private DividaAtiva DividaAtivaValida()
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
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(157456)
                .ComDataEnvio(Today.AddDays(-150))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCADIN(cadin)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComDataRecebimento(Today.AddDays(-200))
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.CADIN)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            cobranca.Dividas.Add(dividaAtiva);
            return dividaAtiva;
        }
    }
}