namespace Domain.Logic.Services.Diaria.Prestacao
{
    using System.Linq;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria;
    using Entities.Diaria.PrestacaoConta;
    using Entities.Diaria.Solicitacao;
    using Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Transactions;
    public partial class PrestacaoContaDiariaService
    {
        public DiariaSolicitacao ObterParaAnalisarPrestacaoConta(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePodeAnalisarPrestacaoConta();
            return solicitacao;
        }

        public DiariaSolicitacao Analisar(Guid codigo, DiariaPrestacaoContaAnalise analise, Anexo anexoRelatorioViagem, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            analise = ObterMotivos(analise);
            if (!analise.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(analise.ObterMensagens());
                return solicitacao;
            }

            solicitacao.AnalisarPrestacaoConta(analise, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                if (solicitacao.PrestacaoContaValida.AnaliseValida.SituacaoValorID == ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA)
                    AnexarRelatorioViagemNoProcessoAdministrativo(solicitacao, anexoRelatorioViagem, nomeBanco, usuarioLogado);

                if (!solicitacao.EhValido) return solicitacao;

                if (_repository.Atualizar(solicitacao))
                {
                    solicitacao.AdicionarMensagemDeSucesso($"Prestação de contas nº {solicitacao.PrestacaoContaValida.Protocolo?.ProtocoloFormatado} {analise.SituacaoValorID.Descricao().ToLower()} com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    var acao = analise.SituacaoValorID == ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA ? "deferir" : "rejeitar";
                    solicitacao.AdicionarQuebraDeRegra($"Não foi possível {acao} a prestação de contas nº {solicitacao.PrestacaoContaValida.Protocolo?.ProtocoloFormatado}!");
                    transacao.Dispose();
                }
            }

            return solicitacao;
        }

        private DiariaPrestacaoContaAnalise ObterMotivos(DiariaPrestacaoContaAnalise analise)
        {
            if (analise.SituacaoValorID == ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA) return analise;

            var motivos = new List<DiariaMotivo>();
            foreach (var motivoTela in analise.Motivos)
            {
                var motivo = _motivoRepository.ObterPorID(motivoTela.DiariaMotivoID);
                if (motivo == null)
                {
                    analise.AdicionarQuebraDeRegra("Não foi possível obter um dos motivos informados!");
                    return analise;
                }

                motivos.Add(motivo);
            }

            analise.Motivos = motivos;
            return analise;
        }

        private void AnexarRelatorioViagemNoProcessoAdministrativo(DiariaSolicitacao diariaSolicitacao, Anexo anexoRelatorioViagem, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(diariaSolicitacao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                diariaSolicitacao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            var processoAdm = _documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(diariaSolicitacao.ProcessoAdministrativoID ?? 0, anexoRelatorioViagem.NomeAnexoSemExtensao, documento.DocumentoID, anexoRelatorioViagem), nomeBanco, usuarioLogado);
            if (processoAdm.EhValido)
            {
                int index = 1;
                foreach (var anexo in diariaSolicitacao.PrestacaoContaValida.AnexosRelatorioPrestacao)
                {
                    processoAdm = _documentoProcessoAdmService.AnexarDocumentoExistente(new ProcessoAdmDocumento(diariaSolicitacao.ProcessoAdministrativoID ?? 0, $"Anexo prestação de Contas {index}", documento.DocumentoID, anexo.SumarioAnexoID), usuarioLogado);
                    if (!processoAdm.EhValido) break;

                    index++;
                }

                if (processoAdm.EhValido &&
                    diariaSolicitacao.PrestacaoContaValida.Itens.Any(x => x.AnexosRoteiro.Any()))
                {
                    foreach (var item in diariaSolicitacao.PrestacaoContaValida.Itens)
                    {
                        foreach (var anexo in item.AnexosRoteiro)
                        {
                            processoAdm = _documentoProcessoAdmService.AnexarDocumentoExistente(new ProcessoAdmDocumento(diariaSolicitacao.ProcessoAdministrativoID ?? 0, $"Anexo prestação de Contas {index}", documento.DocumentoID, anexo.SumarioAnexoID), usuarioLogado);
                            if (!processoAdm.EhValido) break;

                            index++;
                        }
                    }
                }
            }

            if (!processoAdm.EhValido) diariaSolicitacao.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
        }
    }
}