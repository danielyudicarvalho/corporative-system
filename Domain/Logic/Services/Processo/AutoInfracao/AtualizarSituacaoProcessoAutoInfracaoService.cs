namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Processo;
    using Entities.Processo.AutoInfracao;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao AtualizarSituacao(ProcessoAutoInfracao processoAutoInfracaoTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoTela.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.Justificativa = processoAutoInfracaoTela.Justificativa;
            processoAutoInfracao = AtribuirProcessoMotivo(processoAutoInfracao, processoAutoInfracaoTela);
            processoAutoInfracao.VerificaSePodeAtualizarSituacao(processoAutoInfracaoTela.SituacaoValorID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;


            if (processoAutoInfracaoTela.SituacaoValorID == ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA
                && !processoAutoInfracao.DividasAtiva.Any())
            {
                var dataTermoInicial = _calculoDataTermoInicialDividaAtivaAIService.CalcularDataTermoInicialDividaAtivaAI(processoAutoInfracao.ProcessoAIJulgamentoValido.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial());
                if (dataTermoInicial > Today)
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra($"Só e permitido encaminhar para dívida ativiar a partir do dia {dataTermoInicial.DateToStr()}!");
                    return processoAutoInfracao;
                }
            }

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao = ProcedimentoAtualizar(processoAutoInfracao, processoAutoInfracaoTela.SituacaoValorID, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                var novaSituacao = processoAutoInfracaoTela.SituacaoValorID;
                if (novaSituacao == ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA && processoAutoInfracao.DividasAtiva.Any())
                {
                    novaSituacao = ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA;
                    processoAutoInfracao.DividasAtiva.First().AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.REANÁLISE_REALIZADA, EAcaoDividaAtiva.Atualizar_Situação, usuarioLogado.UsuarioID);
                    if (!processoAutoInfracao.DividasAtiva.First().EhValido)
                    {
                        processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                        processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.DividasAtiva.First().ObterMensagens());
                        return processoAutoInfracao;
                    }
                }

                processoAutoInfracao.AtribuirSituacaoAdicionandoHistorico(novaSituacao, EAcaoProcessoAutoInfracao.Atualizar_Situação, usuarioLogado.UsuarioID);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem($"Situação do processo {processoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado} atualizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAutoInfracao.AdicionarMensagem($"Não foi possível atualizar a situação do processo {processoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado}!", ETipoMensagem.ERRO);

            return processoAutoInfracao;
        }

        public ProcessoMotivo ObterProcessoMotivoNulidadeUltimoJulgamento(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return new ProcessoMotivo();

            var ultimoJulgamentoValido = processoAutoInfracao.ProcessoAIJulgamentoValido;
            return ultimoJulgamentoValido?.SituacaoPenalidadeValorID != ESituacaoPenalidade.Nulidade ? new ProcessoMotivo() : ultimoJulgamentoValido.ProcessoMotivo;
        }

        private ProcessoAutoInfracao AtribuirProcessoMotivo(ProcessoAutoInfracao processoAutoInfracao, ProcessoAutoInfracao processoAutoInfracaoTela)
        {
            if (processoAutoInfracao.ProcessoAIJulgamentoValido?.SituacaoPenalidadeValorID == ESituacaoPenalidade.Nulidade && processoAutoInfracaoTela.SituacaoValorID == ESituacaoProcessoAutoInfracao.NULIDADE)
            {
                processoAutoInfracao.ProcessoMotivoID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID;
                processoAutoInfracao.ProcessoMotivo = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivo;
                return processoAutoInfracao;
            }

            processoAutoInfracao.ProcessoMotivoID = processoAutoInfracaoTela.ProcessoMotivoID;
            processoAutoInfracao.ProcessoMotivo = !processoAutoInfracao.ProcessoMotivoID.HasValue ? null : _processoMotivoRepository.ObterPorID(processoAutoInfracao.ProcessoMotivoID);
            return processoAutoInfracao;
        }
    }
}