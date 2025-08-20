namespace Domain.Logic.Services.Diaria.DevolucaoValor
{
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Entities.Diaria.SolicitacaoDevolucao;
    using Entities.Processo.Administrativo.Documento;
    using System;
    using System.Transactions;

    public partial class DiariaDevolucaoSolicitacaoService
    {
        public DiariaSolicitacao Deferir(Guid id, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(id);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.DeferirDevolucaoDeValores(usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                SalvarComprovantePagamentoNoProcessoAdm(solicitacao, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                if (_repository.Atualizar(solicitacao))
                {
                    solicitacao.AdicionarMensagemDeSucesso("Devolução de valores deferida com sucesso!");
                    transacao.Complete();
                }
                else
                    solicitacao.AdicionarQuebraDeRegra("Não foi possível deferir a devolução de valores!");
            }

            return solicitacao;
        }

        public DiariaSolicitacao Rejeitar(Guid id, DiariaDevolucaoValorItem devolucaoValor, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(id);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.RejeitarDevolucaoDeValores(devolucaoValor, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso("Devolução de valores rejeitada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra("Não foi possível rejeitar a devolução de valores!");

            return solicitacao;
        }

        private void SalvarComprovantePagamentoNoProcessoAdm(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            if (solicitacao.InformouComprovantaDaDevolucaoNaPrestacaoDeContas() && !solicitacao.DevolucaoValorValida.DevolucaoItemValida.SumarioAnexoID.HasValue) return;

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(solicitacao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return;
            }

            var processoAdministrativo = _documentoProcessoAdministrativoService.AnexarDocumentoExistente(new ProcessoAdmDocumento(solicitacao.ProcessoAdministrativoID ?? 0, "Comprovante de Pagamento da Devolução de Valores", documento.DocumentoID, solicitacao.DevolucaoValorValida.DevolucaoItemValida.SumarioAnexoID ?? 0), usuarioLogado);
            if (processoAdministrativo.EhValido) return;

            solicitacao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
        }
    }
}