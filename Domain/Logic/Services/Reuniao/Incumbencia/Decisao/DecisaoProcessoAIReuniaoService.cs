namespace Domain.Logic.Services.Reuniao.Incumbencia.Decisao
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using Commons.Util;
    using Commons.Util.PDF;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Domain.Logic.Entities.Reuniao.Votacao;
    public partial class DecisaoReuniaoService
    {
        public Reuniao GerarDecisaoProcessoAI(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeGerarDecisaoProcessoAI();

            if (!reuniao.EhValido) return reuniao;

            foreach (var votacao in reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Where(x => x.ObterItensAtivosParaGerarDecisaoDeProcessoAI().Any()))
            {
                foreach (var item in votacao.ObterItensAtivosParaGerarDecisaoDeProcessoAI())
                {

                    var decisao = ConfigurarDecisaoProcessoAi(reuniao.ObterProximoNumeroDecisao(), item, reuniao, usuarioLogado);

                    if (decisao == null) return reuniao;

                    item.AdicionarDecicao(decisao);

                    if (item.EhValido) continue;

                    reuniao.AdicionarQuebrasDeRegra(item.ObterMensagens());
                    return reuniao;
                }
            }

            if (reuniao.EhValido && repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("As decisões foram gerardas com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível gerar as decisões!");

            return reuniao;
        }

        public Reuniao FinalizarDecisaoProcessoAI(Guid codigo, int reuniaoDecisaoItemID, string nomeBanco, UsuarioLogado usuarioLogado) {
            
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeEditarOuFinalizarDecisao(reuniaoDecisaoItemID);

            if (!reuniao.EhValido) return reuniao;

            var decisaoBD = reuniao.ObterDecisaoPorID(reuniaoDecisaoItemID);

            var julgamento = new ProcessoAIJulgamento
            {
                ProcessoAIJulgamentoID = decisaoBD.Item.Item.ProcessoAIJulgamentoID ?? 0,
                NumeroSessao = Convert.ToInt32(decisaoBD.Item.Votacao.Reuniao.Pauta.Agenda.Numero.SoNumeros()),
                TipoSessaoValorID =
                    decisaoBD.Item.Votacao.Reuniao.Pauta.Agenda.TipoReuniaoValorID == ETipoReuniao.Ordinária
                        ? ETipoSessao.Ordinária
                        : ETipoSessao.Extraordinária,
                SituacaoPenalidadeValorID = decisaoBD.SituacaoPenalidadeValorID,
                ProcessoMotivoID = decisaoBD.ProcessoMotivoID,
                DataDecisaoInstancia = decisaoBD.Item.Votacao.DataFinal?.Date,
                ExercicioSessao = decisaoBD.Exercicio,
                Anexo = new Anexo { Arquivo = decisaoBD.Texto.HtmlParaPdf("ecrea.creams.org.br"), NomeArquivo = $"Decisão nº {decisaoBD.Numero}.pdf" }
            };

            using (var scope = new TransactionScope())
            {
                var processo = processoAIService.InformarDecisaoInstancia(
                    decisaoBD.Item.Item.Julgamento.ProcessoAutoInfracaoID, julgamento,
                    decisaoBD.ObterUsuarioAssinadorID(), nomeBanco, usuarioLogado);

                if (!processo.EhValido)
                {
                    reuniao.AdicionarQuebrasDeRegra(processo.ObterMensagens());
                    return reuniao;
                }

                reuniao.FinalizarDecisao(reuniaoDecisaoItemID, processo.ProcessoAIJulgamentoValido.ProcessoAdmDocumentoID ?? 0, usuarioLogado.UsuarioID);

                if (!reuniao.EhValido) return reuniao;

                if (repository.Atualizar(reuniao))
                {
                    reuniao.AdicionarMensagemDeSucesso($"Decisão nº {decisaoBD.Numero} finalizada com sucesso!");
                    scope.Complete();
                }
                else
                {
                    reuniao.AdicionarQuebraDeRegra($"Não foi possível finalizar a decisão nº {decisaoBD.Numero}!");
                    scope.Dispose();
                }
            }

            return reuniao;
        }

        public Reuniao FinalizarDecisaoProcessoAI(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Reuniao reuniao = null;

            if (!reuniaoDecisaoItensIDs.Any())
            {
                reuniao = new Entities.Reuniao.Votacao.Reuniao();
                reuniao.AdicionarQuebraDeRegra("Nenhuma decisão foi informada para ser finalizda!");
                return reuniao;
            }

            foreach (var id in reuniaoDecisaoItensIDs)
            {
                reuniao = FinalizarDecisaoProcessoAI(codigo, id, nomeBanco, usuarioLogado);
                if(!reuniao.EhValido) break;
            }

            return reuniao;
        }

        private ReuniaoDecisaoItem ConfigurarDecisaoProcessoAi(int ultimoNumeroUtilizado, ReuniaoVotacaoItem item, Reuniao reuniao, UsuarioLogado usuarioLogado)
        {
            var parametros = new object[]
            {
                reuniao.ObterTituloDecisao(),
                reuniao.ObterDescricaoDecisaoOrdinaria(),
                reuniao.ObterDescricaoDecisaoExtraordinaria(),
                $"{reuniao.ObterSiglaArea()}/MS n.{ultimoNumeroUtilizado}/{reuniao.ObterExercicioReuniao()}",
                $"Processo nº {item.Item.Julgamento.ProcessoAutoInfracao.ObterNumeroProtocoloFormatado()}",
                $"{item.Item.Julgamento.ProcessoAutoInfracao.AutoInfracao.NomeAutuado.FormataNomePrimeirasLetrasUpperCase()}",
                $"{item.Item.Julgamento.ProcessoAutoInfracao.IrregularidadeFiscalizada.InfracaoPenalidade}",
                item.ObterTextoDecisao(),
                reuniao.ObterDataDeEncerramento().ToString("dd 'de' MMMM 'de' yyyy"),
                $"{item.Votacao.ObterParticipanteQuePresidiu().ObterParticipanteComTitulo()}</br>{item.Votacao.ObterParticipanteQuePresidiu().Participante.ObterNomeCargo()}{(reuniao.Pauta.Agenda.AreaID.HasValue ? " da "+reuniao.ObterSiglaArea() : null)}"
            };

            var mensagem =
                mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Decisão_de_Câmara,
                    parametros);

            if (!mensagem.EhValido)
            {
                reuniao.AdicionarQuebrasDeRegra(mensagem.ObterMensagens());
                return null;

            }

            return new ReuniaoDecisaoItem(ultimoNumeroUtilizado, reuniao.ObterExercicioReuniao(),
                mensagem.MensagemFormatada,
                item.Votacao.ObterParticipanteQuePresidiu().ReuniaoVotacaoParticipanteID,
                usuarioLogado.UsuarioID)
            {
                ProcessoMotivoID = item.Item.Julgamento.ProcessoAIJulgamentoRelator.ProcessoMotivoID,
                SituacaoPenalidadeValorID =
                    item.Item.Julgamento.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID
            };
        }
    }
}
