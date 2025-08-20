namespace Domain.Logic.Services.Diaria.Cotacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Cotacao;
    using Entities.Diaria.Solicitacao;
    using System;

    public partial class DiariaCotacaoPassagemService
    {
        public DiariaSolicitacao AutorizarEmissaoPassagem(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.AutorizarEmissaoPassagem(_autorizadorRepository.ObterUltimoAtivo(), usuarioLogado);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"Autorização para a solicitação nº {solicitacao.Protocolo?.ProtocoloFormatado} realizada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível autorizar a emissão da passagem para a solicitação nº {solicitacao.Protocolo?.ProtocoloFormatado}!");
            return solicitacao;
        }

        public DiariaSolicitacao RejeitarEmissaoPassagem(Guid codigo, DiariaCotacao rejeicao, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            rejeicao.Motivo = rejeicao.DiariaMotivoID.HasValue ? _motivoRepository.ObterPorID(rejeicao.DiariaMotivoID.Value) : null;
            solicitacao.RejeitarEmissaoPassagem(rejeicao, _autorizadorRepository.ObterUltimoAtivo(), usuarioLogado);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"Rejeição para a solicitação nº {solicitacao.Protocolo?.ProtocoloFormatado} realizada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível rejeitar a emissão da passagem para a solicitação nº {solicitacao.Protocolo?.ProtocoloFormatado}!");
            return solicitacao;
        }
    }
}