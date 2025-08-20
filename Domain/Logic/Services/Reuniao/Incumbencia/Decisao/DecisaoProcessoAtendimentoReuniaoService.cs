namespace Domain.Logic.Services.Reuniao.Incumbencia.Decisao
{
    using System.Transactions;
    using System;
    using System.Linq;
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System.Collections.Generic;
    using Commons.Util.PDF;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    public partial class DecisaoReuniaoService
    {
        public Reuniao GerarDecisaoProcessoAtendimento(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeGerarDecisaoProcessoAtendimento();

            if (!reuniao.EhValido) return reuniao;

            foreach (var votacao in reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Where(x => x.ObterItensAtivosParaGerarDecisaoDeProcessoAtendimento().Any()))
            {
                foreach (var item in votacao.ObterItensAtivosParaGerarDecisaoDeProcessoAtendimento())
                {

                    var decisao = ConfigurarDecisaoProcessoAtendimento(reuniao.ObterProximoNumeroDecisao(), item, reuniao, usuarioLogado);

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

        public Reuniao FinalizarDecisaoProcessoAtendimento(Guid codigo, int reuniaoDecisaoItemID, string nomeBanco, UsuarioLogado usuarioLogado)
        {

            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeEditarOuFinalizarDecisao(reuniaoDecisaoItemID);

            if (!reuniao.EhValido) return reuniao;

            var decisaoBD = reuniao.ObterDecisaoPorID(reuniaoDecisaoItemID);

            if (!decisaoBD.Item.Item.ProcessoAtendimentoID.HasValue)
            {
                reuniao.AdicionarQuebraDeRegra("A decisão não é de processo do atendimento!");
                return reuniao;
            }

            var processoAtendimento = decisaoBD.Item.Item.ProcessoAtendimento;

            using (var scope = new TransactionScope())
            {
                if (!processoAtendimento.ProcessoAdministrativoID.HasValue)
                {

                    var areaID = reuniao.Pauta.ObterAreaID();

                     processoAtendimento =  areaID != 0 ? processoAtendimentoService.GerarProcessoAdm(decisaoBD.Item.Item.ProcessoAtendimentoID ?? 0,areaID, usuarioLogado) :  processoAtendimentoService.GerarProcessoAdm(decisaoBD.Item.Item.ProcessoAtendimentoID ?? 0, usuarioLogado);
                     if (!processoAtendimento.EhValido)
                     {
                         reuniao.AdicionarQuebrasDeRegra(processoAtendimento.ObterMensagens());
                         return reuniao;
                     }
                }

                var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAtendimento.Solicitacao.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
                if (!documento.EhValido)
                {
                    reuniao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                    return reuniao;
                }
                var anexoDecisao = documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(processoAtendimento.ProcessoAdministrativoID ?? 0,
                    $"{reuniao.ObterTituloDecisao()} nº {decisaoBD.Numero}", documento.DocumentoID,
                    new Anexo
                    {
                        Arquivo = decisaoBD.Texto.HtmlParaPdf("ecrea.creams.org.br"),
                        NomeArquivo = $"Decisão nº {decisaoBD.Numero}.pdf"
                    }), nomeBanco, usuarioLogado);
                if (!anexoDecisao.EhValido)
                {
                    reuniao.AdicionarQuebrasDeRegra(anexoDecisao.ObterMensagens());
                    return reuniao;
                }

                anexoDecisao = documentoProcessoAdmService.SolicitarAssinaturaDocumento(
                    anexoDecisao.ProcessoAdministrativoID, new List<int> {decisaoBD.ObterUsuarioAssinadorID()},
                    new ProcessoAdmControleAssinatura(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL, anexoDecisao.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID), usuarioLogado);

                if (!anexoDecisao.EhValido)
                {
                    reuniao.AdicionarQuebrasDeRegra(anexoDecisao.ObterMensagens());
                    return reuniao;
                }

                reuniao.FinalizarDecisao(reuniaoDecisaoItemID, anexoDecisao.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID, usuarioLogado.UsuarioID);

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

        public Reuniao FinalizarDecisaoProcessoAtendimento(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Reuniao reuniao = null;

            if (!reuniaoDecisaoItensIDs.Any())
            {
                reuniao = new Reuniao();
                reuniao.AdicionarQuebraDeRegra("Nenhuma decisão foi informada para ser finalizda!");
                return reuniao;
            }

            foreach (var id in reuniaoDecisaoItensIDs)
            {
                reuniao = FinalizarDecisaoProcessoAtendimento(codigo, id, nomeBanco, usuarioLogado);
                if (!reuniao.EhValido) break;
            }

            return reuniao;
        }

        private ReuniaoDecisaoItem ConfigurarDecisaoProcessoAtendimento(int ultimoNumeroUtilizado, ReuniaoVotacaoItem item, Reuniao reuniao, UsuarioLogado usuarioLogado)
        {
            var parametros = new object[]
            {
                reuniao.ObterTituloDecisao(),
                reuniao.ObterDescricaoDecisaoOrdinaria(),
                reuniao.ObterDescricaoDecisaoExtraordinaria(),
                $"{reuniao.ObterSiglaArea()}/MS n.{ultimoNumeroUtilizado}/{reuniao.ObterExercicioReuniao()}",
                $"Processo nº {item.Item.ProcessoAtendimento.ObterNumeroProtocoloFormatado()}",
                $"{item.Item.ProcessoAtendimento.Solicitacao.Pessoa.Nome.FormataNomePrimeirasLetrasUpperCase()}",
                $"{item.Item.ProcessoAtendimento.Solicitacao.Servico.Descricao}",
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
                usuarioLogado.UsuarioID);
        }
    }
}
