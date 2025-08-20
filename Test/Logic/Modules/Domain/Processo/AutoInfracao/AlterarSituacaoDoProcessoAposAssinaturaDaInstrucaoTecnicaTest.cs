namespace Test.Logic.Modules.Domain.Processo.AutoInfracao
{
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using NUnit.Framework;
    using System;
    using System.Linq;

    public partial class ProcessoAutoInfracaoTest
    {
        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_A_Situacao_Do_Processo_Nao_For_AGUARDANDO_ASSINATURA_DA_INSTRUCAO_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO;

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.False(processo.EhValido,processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_Nao_Possuir_Julgamento_Valido_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.ProcessoAIJulgamentoValidoID = null;

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_O_Julgamento_Valido_Nao_Possuir_Instrucao_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica = null;

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_A_Instrucao_Nao_Possuir_Documento_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento = null;

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_O_Documento_Da_Instrucao_NAo_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.SituacaoValorID = ESituacaoProcessoAdmDocumento.PENDENTE;

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_E_O_Documento_Da_Instrucao_NAo_Estiver_Assinado_Retornar_Quebra_De_Regra()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.Assinaturas.First().DataAssinatura = null;

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Alterar_Situacao_Do_Processo_Apos_Assinatura_Da_InstrucaoTecnica_O_Processo_Deve_Ficar_Com_A_Situaco_Aguardando_Distribuicao()
        {
            var processo = ProcessoAIAlteraSitucaoInstrucaoTecnica();

            processo.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(1);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO,processo.SituacaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, processo.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Atualizar_Situação, processo.Historicos.Last().AcaoValorID);
            Assert.AreEqual(1, processo.Historicos.Last().UsuarioCadastroID);
        }



        private ProcessoAutoInfracao ProcessoAIAlteraSitucaoInstrucaoTecnica()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .Criar())
                .ComProcessoAIJulgamentoValido(ProcessoAIJulgamentoBuilder
                    .CriarUmNovoProcessoAIJulgamento()
                    .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                    .ComProcessoAIJulgamentoID(15)
                    .ComInstrucaoTecnica(ProcessoAIJulgamentoInstrucaoTecnicaBuilder.CriarUmaNovaInstrucaoTecnica()
                        .ComSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO)
                        .ComDocumento(ProcessoAdmDocumentoBuilder
                            .CriarUmNovoProcessoAdmDocumento()
                            .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                            .ComProcessoAdmDocumentoID(5)
                            .ComDataAssinatura(DateTime.Now)
                            .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                                .CriarUmNovoProcessoAdmControleAssinatura()
                                .ComSituacaoValorID(ESituacao.ATIVO)
                                .ComUsuarioDeveAssinarID(1)
                                .ComDataAssinatura(DateTime.Today)
                                .Criar())
                            .ComTexto("teste")
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();
        }
    }
}
