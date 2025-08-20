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
    using static System.DateTime;
    public partial class DecisaoReuniaoService
    {
        public Reuniao GerarDecisaoProcessoAdministrativo(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeGerarDecisaoProcessoAdministrativo();

            if (!reuniao.EhValido) return reuniao;

            foreach (var votacao in reuniao.VotacoesComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .Where(x => x.ObterItensAtivosParaGerarDecisaoDeProcessoAdministrativo().Any()))
            {
                foreach (var item in votacao.ObterItensAtivosParaGerarDecisaoDeProcessoAdministrativo())
                {

                    var decisao = ConfigurarDecisaoProcessoAdministrativo(reuniao.ObterProximoNumeroDecisao(), item, reuniao, usuarioLogado);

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

        public Reuniao FinalizarDecisaoProcessoAdministrativo(Guid codigo, int reuniaoDecisaoItemID, string nomeBanco, UsuarioLogado usuarioLogado)
        {

            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeEditarOuFinalizarDecisao(reuniaoDecisaoItemID);

            if (!reuniao.EhValido) return reuniao;

            var decisaoBD = reuniao.ObterDecisaoPorID(reuniaoDecisaoItemID);

            if (!decisaoBD.Item.Item.EhProcessoAdm())
            {
                reuniao.AdicionarQuebraDeRegra("A decisão não é de processo do administrativo!");
                return reuniao;
            }

            var processoAdmID = decisaoBD.Item.Item.ProcessoAdministrativoID.HasValue
                ? decisaoBD.Item.Item.ProcessoAdministrativoID.Value
                : decisaoBD.Item.Item.Documento.ProcessoAdministrativoID;

            using (var scope = new TransactionScope())
            {
                var documento = documentoService.ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico.Processo_Administrativo);
                if (!documento.EhValido)
                {
                    reuniao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                    return reuniao;
                }
                var anexoDecisao = documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(processoAdmID,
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

        public Reuniao FinalizarDecisaoProcessoAdministrativo(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado)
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
                reuniao = FinalizarDecisaoProcessoAdministrativo(codigo, id, nomeBanco, usuarioLogado);
                if (!reuniao.EhValido) break;
            }

            return reuniao;
        }

        private ReuniaoDecisaoItem ConfigurarDecisaoProcessoAdministrativo(int ultimoNumeroUtilizado, ReuniaoVotacaoItem item, Reuniao reuniao, UsuarioLogado usuarioLogado)
        {

            var interessado = item.Item.ProcessoAdmDocumentoID.HasValue
                ? item.Item.Documento.Processo.ObterNomeInteressados() : item.Item.ProcessoAdministrativo.ObterNomeInteressados();

            var referencia = item.Item.ProcessoAdmDocumentoID.HasValue
                ? $"Documento id: { item.Item.Documento.ProcessoAdmDocumentoID} do Processo nº {item.Item.Documento.Processo.NumeroProtocoloFormatado}" : $"Processo nº {item.Item.ProcessoAdministrativo.NumeroProtocoloFormatado}";

            var ementa = item.Item.ProcessoAdmDocumentoID.HasValue
                ? item.Item.Documento.Titulo : item.Item.ProcessoAdministrativo.Assunto;

            var parametros = new object[]
            {
                reuniao.ObterTituloDecisao(),
                reuniao.ObterDescricaoDecisaoOrdinaria(),
                reuniao.ObterDescricaoDecisaoExtraordinaria(),
                $"{reuniao.ObterSiglaArea()}/MS n.{ultimoNumeroUtilizado}/{reuniao.ObterExercicioReuniao()}",
                referencia,
                interessado.FormataNomePrimeirasLetrasUpperCase(),
                ementa,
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
