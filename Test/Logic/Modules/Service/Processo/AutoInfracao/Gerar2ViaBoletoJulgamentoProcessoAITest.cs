namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class Gerar2ViaBoletoJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_Situação_Diferente_De_Julgado_Ou_Apresentar_Recurso_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Processo_Administrativo_Esteja_Com_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Processo_De_Auto_De_Infração_Não_Possua_Julgamento_Ativo_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Último_Julgamento_Ativo_Não_Possua_Titulo_Financeiro_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j =>
            {
                j.Titulo = null;
                j.TituloID = null;
            });
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Titulo_Financeiro_Do_Último_Julgamento_Ativo_Não_Esteja_Ativo_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_O_Titulo_Financeiro_Do_Último_Julgamento_Ativo_Não_Possua_Boleto_Não_Deve_Permitir_Gerar_2ª_Via_De_Boleto()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Titulo.Guias.ToList().ForEach(g => g.SituacaoValorID = ESituacaoGuia.CANCELADO));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.GerarSegundaViaBoleto(1, Now, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj(CpfCnpjInteressado)
                .ComNome($"Interessado {CpfCnpjInteressado}")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComNossoNumero("123456789")
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(-1))
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(Today.Year)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID(1)
                .PodendoGerarSegundaViaBoleto()
                .ComDescricao("Tipo Critério Cobrança")
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarGuia(guia)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
    }
}