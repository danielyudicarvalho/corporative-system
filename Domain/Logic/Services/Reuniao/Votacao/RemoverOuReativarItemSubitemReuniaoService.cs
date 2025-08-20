namespace Domain.Logic.Services.Reuniao.Votacao
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Linq;

    public partial class ReuniaoService
    {
        public Reuniao RemoverItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.RemoverItemOuSubitem(reuniaoItemID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "Subitem" : "Item")} {itemSubitem?.Resumo} removido com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível remover o {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo}!");

            return reuniao;
        }

        public Reuniao ReativarItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.ReativarItemOuSubitem(reuniaoItemID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "Subitem" : "Item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo} reativado com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível reativar o {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo}!");

            return reuniao;
        }
    }
}