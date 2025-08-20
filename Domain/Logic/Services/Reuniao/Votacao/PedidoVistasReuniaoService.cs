namespace Domain.Logic.Services.Reuniao.Votacao
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Linq;

    public partial class ReuniaoService
    {
        public ReuniaoItem ObterItemParaPedirVistas(Guid codigo, int reuniaoItemID)
        {
            var item = new ReuniaoItem();

            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido)
            {
                item.AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
                return item;
            }

            reuniao.VerificaSePodePedirVistasParaItemOuSubItem(reuniaoItemID);
            if (reuniao.EhValido) return reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            item.AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
            return item;
        }

        public Reuniao PedirVistas(Guid codigo, int reuniaoItemID, Guid codigoParticipante, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.PedirVistas(reuniaoItemID, codigoParticipante, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);
            var nomeParticipante = reuniao.ParticipantesAtivos.First(i => i.Codigo == codigoParticipante).Usuario?.Nome;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"Pedido de vistas do {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo} para o participante {nomeParticipante} realizado com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível solicitar vistas do {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo} para o participante {nomeParticipante}!");

            return reuniao;
        }

        public Reuniao RemoverPedidoVistas(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.RemoverPedidoVistas(reuniaoItemID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"Pedido de vistas do {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo} removido com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível remover o pedido de vistas do {((itemSubitem?.ReuniaoItemPaiID.HasValue ?? false) ? "subitem" : "item")} {itemSubitem?.OrdemCompleta} - {itemSubitem?.Resumo}!");

            return reuniao;
        }
    }
}