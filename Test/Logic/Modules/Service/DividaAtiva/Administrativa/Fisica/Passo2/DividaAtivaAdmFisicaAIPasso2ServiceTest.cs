namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo2
{
    using Builders.DividaAtiva;
    using Builders.Fiscalizacao;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso2ServiceTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_Nenhum_Campo_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Autuação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataAutuacao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Valor_Original_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.ValorOriginal = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Valor_Devido_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.ValorDevido = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Valor_Devido_Seja_Menor_Que_O_Valor_Original_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.ValorDevido = dividaAtivaAutoInfracao.DividaAtivaAI.ValorOriginal - 1;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Infração_Da_Penalidade_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.IrregularidadeFiscalizadaID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Publicação_Tenha_Sido_Informada_E_As_Informações_De_AR_Tenham_Sido_Informadas_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Publicação_Não_Tenha_Sido_Informada_E_As_Informações_De_AR_Não_Tenham_Sido_Informadas_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Autuação_Seja_Maior_Que_A_Data_Do_Recebimento_Do_Processo_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataAutuacao = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Recebimento_Do_AR_Tenha_Sido_Informado_E_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Publicação_Tenha_Sido_Informada_E_Seja_Menor_Que_A_Data_Da_Autuação_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = dividaAtivaAutoInfracao.DividaAtivaAI.DataAutuacao.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Publicação_Tenha_Sido_Informada_E_E_O_Tipo_Da_Publicação_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = dividaAtivaAutoInfracao.DividaAtivaAI.DataAutuacao.AddDays(-1);
            dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Da_Publicação_Tenha_Sido_Informada_E_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_61_Dias_A_Partir_Da_Data_Da_Publicação_E_A_Instância_Julgadora_Não_Seja_Confea_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = Today;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial.Value.AddDays(60);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_30_Dias_A_Partir_Da_Data_Da_Publicação_E_A_Instância_Julgadora_Seja_Confea_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = Today;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial.Value.AddDays(29);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_60_Dias_A_Partir_Da_Data_Do_Recebimento_AR_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR = Today;
            dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR.Value.AddDays(59);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_61_Dias_A_Partir_Da_Data_Do_Recebimento_AR_E_A_Instância_Julgadora_Não_Seja_Confea_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR = Today;
            dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR.Value.AddDays(60);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_30_Dias_A_Partir_Da_Data_Do_Recebimento_AR_E_A_Instância_Julgadora_Seja_Confea_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR = Today;
            dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR.Value.AddDays(29);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Juros_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataInicioJuros = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Juros_Seja_Menor_Que_A_Data_Do_Termo_Inicial_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataInicioJuros = dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Endereço_Do_Autuado_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Cep_Do_Endereço_Do_Autuado_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Cep = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Logradouro_Do_Endereço_Do_Autuado_Que_Não_Seja_Caixa_Postal_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Logradouro = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Bairro_Do_Endereço_Do_Autuado_Que_Não_Seja_Caixa_Postal_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Bairro = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_MunicipioID_Do_Endereço_Do_Autuado_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.MunicipioID = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_O_Número_Do_Endereço_Do_Autuado_Que_Não_Seja_Caixa_Postal_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Numero = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_De_Infração_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_30_Dias_A_Partir_Da_Data_Da_Publicação_E_A_Instância_Julgadora_Seja_Confea_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.DataAutuacao = Today.AddYears(-5);
            dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial = Today.AddYears(-4);
            dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial = dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial.Value.AddDays(30);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }



        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_A_Data_Da_Prescrição_Deve_Ser_A_Data_Do_Termo_Inicial_Acrescida_De_5_Anos()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            var dataPrescricao = dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial.AddYears(5);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dataPrescricao, dividaAtiva.DividaAtivaAI.DataPrescricao);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_A_Situação_Deve_Ser_Ativa()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaAI.ATIVA, dividaAtiva.DividaAtivaAI.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_A_Data_De_Cadastro_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaAI.DataCadastro.Date);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_O_Usuário_De_Cadastro_Deve_Ser_O_Usuário_Logado()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracao);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.DividaAtivaAI.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_Em_Uma_Edição_A_Data_De_Atualização_Deve_Estar_Preenchida_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracaoAlterar);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaAI.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, dividaAtiva.DividaAtivaAI.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_Em_Uma_Edição_O_Usuário_De_Atualização_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracaoAlterar);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.DividaAtivaAI.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_Em_Que_Foi_Informada_Caixa_Postal_O_Endereço_Deve_Ser_De_Caixa_Postal_E_Todos_Os_Campos_DO_Endereço_Devem_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Logradouro = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Numero = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Bairro = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Complemento = null;
            dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.CaixaPostal = "123456";
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracaoAlterar);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Cep, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Cep);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.MunicipioID, dividaAtiva.DividaAtivaAI.EnderecoAutuado.MunicipioID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.CaixaPostal, dividaAtiva.DividaAtivaAI.EnderecoAutuado.CaixaPostal);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Logradouro);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Numero);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Bairro);
            Assert.AreEqual(null, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Complemento);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_DividaAtivaAI_Realizado_Todos_Os_Campos_Devem_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracaoAlterar);
            _processoAIInstanciaJulgadoraRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara));

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Cep, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Cep);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Logradouro, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Logradouro);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Numero, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Numero);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Bairro, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Bairro);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.Complemento, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Complemento);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.MunicipioID, dividaAtiva.DividaAtivaAI.EnderecoAutuado.MunicipioID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.EnderecoAutuado.CaixaPostal, dividaAtiva.DividaAtivaAI.EnderecoAutuado.CaixaPostal);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.DataAutuacao, dividaAtiva.DividaAtivaAI.DataAutuacao);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.ValorDevido, dividaAtiva.DividaAtivaAI.ValorDevido);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.ValorOriginal, dividaAtiva.DividaAtivaAI.ValorOriginal);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.IrregularidadeFiscalizadaID, dividaAtiva.DividaAtivaAI.IrregularidadeFiscalizadaID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.SituacaoPenalidadeValorID, dividaAtiva.DividaAtivaAI.SituacaoPenalidadeValorID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.DataTermoInicial, dividaAtiva.DividaAtivaAI.DataTermoInicial);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.DataInicioJuros, dividaAtiva.DividaAtivaAI.DataInicioJuros);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.DataPrescricao, dividaAtiva.DividaAtivaAI.DataPrescricao);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.DataPublicacaoDiarioOficial, dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID, dividaAtiva.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.NumeroAR, dividaAtiva.DividaAtivaAI.NumeroAR);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.DataRecebimentoAR, dividaAtiva.DividaAtivaAI.DataRecebimentoAR);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.TipoProcessoValorID, dividaAtiva.DividaAtivaAI.TipoProcessoValorID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.ProcessoAIInstanciaJulgadoraID, dividaAtiva.DividaAtivaAI.ProcessoAIInstanciaJulgadoraID);
            Assert.AreEqual(dividaAtivaAutoInfracao.DividaAtivaAI.Resumo, dividaAtiva.DividaAtivaAI.Resumo);
        }

        private DividaAtiva DividaAtivaAutoInfracaoPasso2()
        {
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComCep("99999998")
                .ComBairro("Bairro Alterado")
                .ComComplemento("Complemento Alterado")
                .ComLogradouro("Logradouro Alterado")
                .ComMunicipioID(11)
                .ComNumero("Número")
                .Criar();
            var dataPublicacao = Today.AddMonths(-5);
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDataAutuacao(Today.AddYears(-1))
                .ComDataPublicacaoDiarioOficial(dataPublicacao)
                .ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial.Federal)
                .ComValorOriginal(500)
                .ComValorDevido(600)
                .ComIrregularidadeFiscalizadaID(60)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_máximo)
                .ComDataTermoInicial(dataPublicacao.AddDays(70))
                .ComDataInicioJuros(dataPublicacao.AddDays(150))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComTipoProcesso(ETipoProcessoAutoInfracao.Revel)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComResumo("Resumo")
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComDividaAtivaAI(dividaAtivaAI)
                .Criar();
        }
        private DividaAtiva DividaAtivaAutoInfracao()
        {
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_1________Dados_Cadastrais)
                .ComData(Today)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();
        }
        private DividaAtiva DividaAtivaAutoInfracaoAlterar()
        {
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
                .ComDataAutuacao(Today)
                .ComValorOriginal(400)
                .ComValorDevido(500)
                .ComIrregularidadeFiscalizadaID(50)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                .ComDataTermoInicial(Today.AddDays(60))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComDataPublicacaoDiarioOficial(Today)
                .ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial.Estadual)
                .ComTipoProcesso(ETipoProcessoAutoInfracao.Com_Defesa)
                .ComProcessoAIInstanciaJulgadoraID(159)
                .ComResumo("Resumo resumo")
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .ComDividaAtivaAI(dividaAtivaAI)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();
        }
        private ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadora)
        {
            return ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(125422)
                .ComTipoProcessoAIInstanciaJulgadora(tipoInstanciaJulgadora)
                .Criar();
        }
    }
}