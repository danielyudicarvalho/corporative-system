namespace Domain.Logic.Services.Diaria.Prestacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class PrestacaoContaDiariaService
    {
        public DiariaSolicitacao Confirmar(List<Guid> solicitacoes, UsuarioLogado usuarioLogado)
        {
            var solicitacaoRetorno = new DiariaSolicitacao();

            foreach (var diaria in solicitacoes.Select(id => Confirmar(id, null, usuarioLogado)))
            {
                solicitacaoRetorno.AdicionarMensagens(diaria.ObterMensagens());
            }

            return solicitacaoRetorno;
        }

        public DiariaSolicitacao Confirmar(Guid diariaSolicitacaoID, string observacao, UsuarioLogado usuarioLogado)
        {
            var diaria = ObterPorGuid(diariaSolicitacaoID);
            if (!diaria.EhValido) return diaria;

            diaria.ConfirmarPrestacaoDeContas(_usuarioRepository.ObterPorID(usuarioLogado.UsuarioID), observacao);
            if (!diaria.EhValido) return diaria;

            if (_repository.Atualizar(diaria))
                diaria.AdicionarMensagemDeSucesso($"Prestação de contas da solicitação nº {diaria.Protocolo.ProtocoloFormatado} confirmada com sucesso!");
            else
                diaria.AdicionarQuebraDeRegra($"Não foi possível confirmar Prestação de contas da solicitação nº {diaria.Protocolo.ProtocoloFormatado}!");

            return diaria;
        }

        public DiariaSolicitacao Refazer(Guid diariaSolicitacaoID, string observacao, UsuarioLogado usuarioLogado)
        {
            var diaria = ObterPorGuid(diariaSolicitacaoID);
            if (!diaria.EhValido) return diaria;

            diaria.RefazerPrestacaoDeContaContas(_usuarioRepository.ObterPorID(usuarioLogado.UsuarioID), observacao);
            if (!diaria.EhValido) return diaria;

            if (_repository.Atualizar(diaria))
                diaria.AdicionarMensagemDeSucesso($"Prestação de contas da solicitação nº {diaria.Protocolo.ProtocoloFormatado} foi rejeitada com sucesso!");
            else
                diaria.AdicionarQuebraDeRegra($"Não foi possível rejeitar Prestação de contas da solicitação nº {diaria.Protocolo.ProtocoloFormatado}!");

            return diaria;
        }
    }
}