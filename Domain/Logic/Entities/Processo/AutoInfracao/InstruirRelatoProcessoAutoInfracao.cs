namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Julgamento;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeInstruir()
        {
            return ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && ProcessoAdministrativo.UsuarioAtribuicaoID.HasValue
                   && SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO
                   && !EstaBloqueadoParaDistribuicao();
        }

        public void Instruir(bool enviandoParaRelato, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInstruir(usuarioLogado);
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.InstrucaoTecnica.Instruir(enviandoParaRelato, instrucaoTecnicaTela, usuarioLogado.UsuarioID);
            if (!ProcessoAIJulgamentoValido.InstrucaoTecnica.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.InstrucaoTecnica.ObterMensagens());
                return;
            }

            if (!enviandoParaRelato) return;

            if (ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoDaPenalidadeEhDiligenciaOuDeclararSeImpedido)
            {
                AnalistaRelatorDiligenciaImpedimento = ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnico;
                AnalistaRelatorDiligenciaImpedimentoPessoaID = ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID;
                TipoDiligenciaImpedimentoValorID = ETipoDiligenciaImpedimentoProcessoAutoInfracao.Instrução_Técnica;
            }

            AtribuirSituacaoAdicionandoHistorico(ProcessoAIJulgamentoValido.InstrucaoTecnica.ObterSituacaoProcessoAIDeAcordoComInstrucao(), EAcaoProcessoAutoInfracao.Instrução_Técnica, usuarioLogado.UsuarioID);
        }

        public void VerificaSePodeInstruir(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO);
            if (!EhValido) return;

            VerificaSeFoiAtribuidoAoUsuarioLogado(usuarioLogado);
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            if (ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID == usuarioLogado.PessoaID) return;

            AdicionarQuebraDeRegra($"Somente o analista {ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnico.Nome} pode realizar a instrução técnica!");
        }

        public void AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(int usuarioID)
        {
            VerificaSePermiteAlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoValorID = ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA;
            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO, EAcaoProcessoAutoInfracao.Atualizar_Situação, usuarioID);
        }

        private void VerificaSePermiteAlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica()
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO);
            if (!ProcessoAIJulgamentoValidoID.HasValue)
            {
                AdicionarQuebraDeRegra("Processo não possui julgamento válido!");
                return;
            }

            ProcessoAIJulgamentoValido.VerificaSeInstrucaoTecnicaFoiAssinada();
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }
    }
}