namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Entities.Poco.Diaria.Solicitacao;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class AtualizarSituacaoDiariaSolicitacaoService
    {
        private void GerarProcessos(AtualizarDiariaSolicitacaoPoco atualizacao, DiariaSolicitacao diaria, UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.PertenceAhArea(EArea.SETOR_FINANCEIRO_E_CONTÁBIL))
            {
                atualizacao.Mensagens.Add($"O usuário {usuarioLogado.Nome} não pertence ao {EArea.SETOR_FINANCEIRO_E_CONTÁBIL.Descricao()} para {ESituacaoDiariaSolicitacao.GERAR_PROCESSO.Descricao()}!");
                return;
            }

            GearProcessoAdmSolicitandoAssinaturaVinculandoNaSolicitacao(diaria, usuarioLogado);
            atualizacao.AdicionarMensagem(diaria.ObterMensagensPorExtenso(), diaria.EhValido);
        }
        private void GearProcessoAdmSolicitandoAssinaturaVinculandoNaSolicitacao(DiariaSolicitacao diaria, UsuarioLogado usuarioLogado)
        {
            var processoAdm = MontarProcessoAdministrativo(diaria);

            using (var transacao = new TransactionScope())
            {
                processoAdm = _processoAdmService.Novo(processoAdm, diaria.Protocolo, usuarioLogado);

                if (processoAdm.EhValido && !processoAdm.UsuarioRecebimentoAtualID.HasValue)
                    processoAdm = _receberProcessoAdmService.Receber(processoAdm.ProcessoAdministrativoID, usuarioLogado);

                if (processoAdm.EhValido)
                {
                    foreach (var anexo in diaria.AnexosAtivos.OrderBy(x => x.Ordem))
                    {
                        processoAdm = AnexarDocumentoProcessoAdm(processoAdm, anexo, usuarioLogado);
                        if (!processoAdm.EhValido) break;
                    }
                }

                TramitarProcessoAdmParaSetorFinanceiro(processoAdm, usuarioLogado);

                if (!processoAdm.EhValido)
                {
                    processoAdm.LimparMensagem(ETipoMensagem.SUCESSO);
                    diaria.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                    transacao.Dispose();
                    return;
                }

                diaria.InformarProcessoAdministrativo(processoAdm, usuarioLogado.UsuarioID);

                if (diaria.EhValido && _repository.Atualizar(diaria))
                {
                    diaria.AdicionarMensagemDeSucesso($"Processo administrativo da solicitação nº {diaria.Protocolo?.ProtocoloFormatado} gerado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    diaria.AdicionarQuebraDeRegra($"Não foi possível gerar o processo administrativo da solicitação nº {diaria.Protocolo?.ProtocoloFormatado}!");
                    transacao.Dispose();
                }
            }
        }
        private ProcessoAdministrativo MontarProcessoAdministrativo(DiariaSolicitacao diaria)
        {
            var processoAdministrativo = new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                Assunto = $"Concessão de diária nº {diaria.Protocolo.ProtocoloFormatado}",
                AreaAtualID = (int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL,
                AreaInteressadaID = (int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL,
                AreaOrigemID = (int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL,
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Digital,
                ServicoID = (int)EServico.Processo_de_Pagamento________Diárias,
                Interessados = new List<ProcessoAdmInteressado> { new ProcessoAdmInteressado(diaria.PessoaFisica) }
            };
            return processoAdministrativo;
        }
        private ProcessoAdministrativo AnexarDocumentoProcessoAdm(ProcessoAdministrativo processoAdministrativo, DiariaSolicitacaoAnexo solicitacaoAnexo, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                processoAdministrativo.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return processoAdministrativo;
            }

            processoAdministrativo = _documentoProcessoAdmService.AnexarDocumentoExistente(new ProcessoAdmDocumento(processoAdministrativo.ProcessoAdministrativoID, solicitacaoAnexo.TipoAnexoValorID.Descricao(), documento.DocumentoID, null) { SumarioAnexoID = solicitacaoAnexo.SumarioAnexoID }, usuarioLogado);
            if (!processoAdministrativo.EhValido || !solicitacaoAnexo.UsuarioDeveAssinarID.HasValue) return processoAdministrativo;

            var processoAdmControleAssinatura = new ProcessoAdmControleAssinatura
            {
                TipoAssinaturaValorID = solicitacaoAnexo.TipoAssinaturaValorID ?? 0,
                UsuarioDeveAssinarID = solicitacaoAnexo.UsuarioDeveAssinarID ?? 0,
                ProcessoAdmDocumentoID = processoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID
            };

            processoAdministrativo = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(processoAdministrativo.ProcessoAdministrativoID, solicitacaoAnexo.ObterUsuariosIDsQueDevemAssinar(), processoAdmControleAssinatura, usuarioLogado);
            return processoAdministrativo;
        }
        private void TramitarProcessoAdmParaSetorFinanceiro(ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado)
        {
            if (!processoAdministrativo.EhValido || processoAdministrativo.AreaAtualID == (int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL) return;

            var tramitar = new ProcessoAdmTramitar(EArea.SETOR_FINANCEIRO_E_CONTÁBIL, processoAdministrativo.ProcessoAdministrativoID);
            var processoTramite = _tramitarProcessoAdmService.Tramitar(tramitar, usuarioLogado);
            if (!processoTramite.EhValido)
            {
                processoAdministrativo.AdicionarQuebrasDeRegra(processoTramite.ObterMensagens());
                return;
            }

            if (!usuarioLogado.PertenceAhArea(EArea.SETOR_FINANCEIRO_E_CONTÁBIL)) return;

            processoTramite = _receberProcessoAdmService.Receber(processoTramite.ProcessoAdministrativoID, usuarioLogado);
            if (processoTramite.EhValido) return;

            processoAdministrativo.AdicionarQuebrasDeRegra(processoTramite.ObterMensagens());
        }
    }
}