namespace Domain.Logic.Services.Diaria.DevolucaoValor
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Entities.Diaria.SolicitacaoDevolucao;
    using System;
    using System.Transactions;

    public partial class DiariaDevolucaoSolicitacaoService
    {
        public DiariaSolicitacao ObterParaSolicitarDevolucaoValor(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePodeSolicitarDevolucaoValores();
            return solicitacao;
        }

        public DiariaSolicitacao SolicitarDevolucaoValor(Guid codigo, DiariaDevolucaoValor devolucaoSolicitacao, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            devolucaoSolicitacao.MotivoDevolucao = _motivoRepository.ObterPorID(devolucaoSolicitacao.DiariaMotivoDevolucaoID);
            solicitacao.SolicitarDevolucaoValor(devolucaoSolicitacao, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (solicitacao.DeveConfigurarDevolucaoComAnaliseValidaDaPrestacaoConta())
            {
                using (var transacao = new TransactionScope())
                {
                    solicitacao.EhValido = _repository.Atualizar(solicitacao);
                    if (solicitacao.EhValido)
                    {
                        solicitacao.ConfigurarDevolucaoComAnaliseValidaDaPrestacaoConta(solicitacao.DevolucaoValorValida, usuarioLogado.UsuarioID);
                        if (!solicitacao.EhValido) return solicitacao;

                        solicitacao.EhValido = _repository.Atualizar(solicitacao);
                        if (solicitacao.EhValido) transacao.Complete();
                    }
                }
            }
            else
                solicitacao.EhValido = _repository.Atualizar(solicitacao);

            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso("Solicitação de devolução de valores realizada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra("Não foi possível solicitar a devolução de valores!");

            return solicitacao;
        }

        public DiariaSolicitacao CancelarSolicitacaoDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.CancelarSolicitacaoDevolucaoValor(usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso("Solicitação de devolução de valores cancelada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra("Não foi possível cancelar a solicitação de devolução de valores!");

            return solicitacao;
        }

        public DiariaSolicitacao ObterParaRealizarDevolucaoValor(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePodeRealizarDevolucaoValores();
            return solicitacao;
        }

        public DiariaSolicitacao RealizarDevolucaoValor(Guid codigo, DiariaDevolucaoValorItem devolucaoValorItem, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                solicitacao.RealizarDevolucaoValor(devolucaoValorItem, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                if (!_repository.Atualizar(solicitacao))
                {
                    solicitacao.AdicionarQuebraDeRegra("Não foi possível realizar a devolução de valores!");
                    return solicitacao;
                }

                SalvarComprovantePagamento(solicitacao, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.AdicionarMensagemDeSucesso("Devolução de valores realizada com sucesso!");
                transacao.Complete();
            }

            return solicitacao;
        }

        private void SalvarComprovantePagamento(DiariaSolicitacao solicitacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var anexo = solicitacao.DevolucaoValorValida.DevolucaoItemValida.ComprovantePagamento;
            if (anexo == null || anexo.Arquivo.Length <= 0)
            {
                solicitacao.AdicionarQuebraDeRegra("Comprovante de pagamento não informado!");
                return;
            }

            anexo.PreencherCamposNomeChavePrimariaTabela(typeof(DiariaDevolucaoValorItem).FullName, solicitacao.DevolucaoValorValida.DevolucaoItemValida.DiariaDevolucaoValorItemID);
            _anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!anexo.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                return;
            }

            solicitacao.DevolucaoValorValida.DevolucaoItemValida.SumarioAnexoID = anexo.SumarioAnexo.SumarioAnexoID;

            if (!_repository.Atualizar(solicitacao))
                solicitacao.AdicionarQuebraDeRegra("Não foi possível anexar o Comprovante de pagamento!");
        }
    }
}