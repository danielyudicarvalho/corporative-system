namespace Domain.Logic.Services.Reuniao.Votacao
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Linq;

    public partial class ReuniaoService
    {
        public Reuniao MoverItemOuSubitemParaCima(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.MoverItemOuSubitemParaCima(reuniaoItemID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "Subitem" : "Item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo} movido com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível mover o {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo}!");

            return reuniao;
        }

        public Reuniao MoverItemOuSubitemParaBaixo(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.MoverItemOuSubitemParaBaixo(reuniaoItemID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "Subitem" : "Item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo} movido com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível mover o {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo}!");

            return reuniao;
        }
    }
}