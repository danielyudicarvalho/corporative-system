namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao BloquearBeneficiarioPorDevolucaoValor(List<Guid> solicitacoesBloqueio, UsuarioLogado usuarioLogado)
        {
            var solicitacaoRetorno = new DiariaSolicitacao();

            solicitacaoRetorno = VerificaSeInformouSolicitacaoParaBloqueio(solicitacaoRetorno, solicitacoesBloqueio);
            if (!solicitacaoRetorno.EhValido) return solicitacaoRetorno;

            foreach (var solicitacao in solicitacoesBloqueio.Select(ObterPorGuid))
            {
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.BloquearBeneficiarioPorDevolucaoValor(usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                AtualizarSolicitacaoBloqueioBeneficiario(solicitacao);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacaoRetorno.AdicionarMensagens(solicitacao.ObterMensagens());
            }

            return solicitacaoRetorno;
        }

        public DiariaSolicitacao DesbloquearBeneficiarioPorDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.DesbloquearBeneficiarioPorDevolucaoValor(usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.EhValido = _repository.Atualizar(solicitacao);
            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso($"O desbloqueio do beneficiário da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado} foi realizado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível realizar o desbloqueio do beneficiário da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado}!");
            return solicitacao;
        }

        private DiariaSolicitacao VerificaSeInformouSolicitacaoParaBloqueio(DiariaSolicitacao solicitacaoRetorno, List<Guid> solicitacoesBloqueio)
        {
            if (solicitacoesBloqueio.Any() && solicitacoesBloqueio.All(s => s != Guid.Empty)) return solicitacaoRetorno;

            solicitacaoRetorno.AdicionarQuebraDeRegra("Obrigatório informar ao menos uma solicitação de diária!");
            return solicitacaoRetorno;
        }
        private void AtualizarSolicitacaoBloqueioBeneficiario(DiariaSolicitacao solicitacao)
        {
            solicitacao.EhValido = _repository.Atualizar(solicitacao);
            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso($"O bloqueio do beneficiário da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado} foi realizado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível realizar o bloqueio do beneficiário da solicitação de diária {solicitacao.Protocolo?.ProtocoloFormatado}!");
        }
    }
}