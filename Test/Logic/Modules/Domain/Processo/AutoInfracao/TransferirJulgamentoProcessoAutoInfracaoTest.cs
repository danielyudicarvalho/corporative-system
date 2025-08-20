namespace Test.Logic.Modules.Domain.Processo.AutoInfracao
{
    using Builders.Cadastro;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class ProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Do_Processo_Administrativo_Não_Seja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Do_Processo_Administrativo_Seja_Ativo_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ATIVO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Não_Permita_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Seja_Aguardando_Distribuição_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Seja_Aguardando_Decisão_E_O_Nível_Da_Instância_Seja_Primeira_Instância_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Seja_Aguardando_Decisão_E_O_Nível_Da_Instância_Não_Seja_Primeira_Instância_Deve_Retornar_Quebra_De_Regra()
        {
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComNivelInstancia(ENivelInstanciaProcesso.Segunda_Instância)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Transferir_Julgamento_Em_Que_A_Situação_Seja_Aguardando_Relato_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;

            processoAutoInfracao.VerificaSePodeTransferirJulgamento();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Em_Que_O_Motivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Em_Que_A_Instância_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Em_Que_A_Instância_Tenha_Sido_Informada_E_Não_Seja_Da_Primeira_Instância_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var instancia = ProcessoAIInstanciaJulgadoraPrimeiraInstancia();
            instancia.Niveis.Clear();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(instancia)
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Em_Que_Os_Dados_Informados_Estejam_Validos_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Aguardando_Distribuição()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, processoAutoInfracao.SituacaoValorID);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Nova_Ação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Julgamento_Transferido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Julgamento_transferido, processoAutoInfracao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Julgamento_Ativo_O_O_Mesmo_Deve_Ser_Cancelado()
        {
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Any());
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Justificativa_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Justificativa_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
            Assert.AreEqual(processoAutoInfracaoTransferenciaJulgamento.Justificativa, processoAutoInfracao.Justificativa);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_O_Motivo_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Motivo_Informado_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, processoAutoInfracao.ProcessoMotivo);
            Assert.AreEqual(processoAutoInfracaoTransferenciaJulgamento.ProcessoMotivo, processoAutoInfracao.ProcessoMotivo);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Instância_Julgadora_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Instância_Julgadora_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, processoAutoInfracao.ProcessoAIInstanciaJulgadora);
            Assert.AreEqual(processoAutoInfracaoTransferenciaJulgamento.ProcessoAIInstanciaJulgadora, processoAutoInfracao.ProcessoAIInstanciaJulgadora);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_No_Histórico_Deve_Ser_Aguardando_Distribuição()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, processoAutoInfracao.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Nova_Ação_Do_Processo_De_Auto_De_Infração_No_Histórico_Deve_Ser_Julgamento_Transferido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Julgamento_transferido, processoAutoInfracao.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Justificativa_Do_Processo_De_Auto_De_Infração_No_Histórico_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Justificativa_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Historicos.Last().Justificativa));
            Assert.AreEqual(processoAutoInfracaoTransferenciaJulgamento.Justificativa, processoAutoInfracao.Historicos.Last().Justificativa);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_O_Motivo_Do_Processo_De_Auto_De_Infração_No_Histórico_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Motivo_Informado_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, processoAutoInfracao.Historicos.Last().ProcessoMotivo);
            Assert.AreEqual(processoAutoInfracaoTransferenciaJulgamento.ProcessoMotivo, processoAutoInfracao.Historicos.Last().ProcessoMotivo);
        }

        [Test]
        public void Dado_Transferir_Julgamento_Realizado_A_Instância_Julgadora_Do_Processo_De_Auto_De_Infração_No_Histórico_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Instância_Julgadora_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoParaTransferirJulgamento();
            var processoAutoInfracaoTransferenciaJulgamento = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIInstanciaJulgadora(ProcessoAIInstanciaJulgadoraPrimeiraInstancia())
                .ComProcessoMotivo(ProcessoMotivo())
                .ComJustificativa("Teste")
                .Criar();

            processoAutoInfracao.TransferirJulgamento(processoAutoInfracaoTransferenciaJulgamento, _usuarioLogado.UsuarioID);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, processoAutoInfracao.Historicos.Last().ProcessoAIInstanciaJulgadora);
            Assert.AreEqual(processoAutoInfracaoTransferenciaJulgamento.ProcessoAIInstanciaJulgadora, processoAutoInfracao.Historicos.Last().ProcessoAIInstanciaJulgadora);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValidoParaTransferirJulgamento()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
        }
        private ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadoraPrimeiraInstancia()
        {
            var nivel = ValorBuilder
                .CriarUmNovoValor()
                .ComValorID((int)ENivelInstanciaProcesso.Primeira_Instância)
                .ComDescricao(ENivelInstanciaProcesso.Primeira_Instância.Descricao())
                .Criar();
            return ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComDescricao("Primeira Instância")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .AdicionarNivel(nivel)
                .Criar();
        }
        private ProcessoMotivo ProcessoMotivo()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(1574)
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO)
                .ComDescricao(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO.Descricao())
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }
    }
}