namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System;
    using System.Linq;

    public partial class Reuniao
    {
        internal void VerificaSePodePedirVistasParaItemOuSubItem(int reuniaoItemID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = ItensAtivos.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            if (!itemOuSubitem.Filhos.Any()) return;

            AdicionarQuebraDeRegra($"O {(itemOuSubitem.ReuniaoItemPaiID.HasValue ? "subitem" : "item")} {itemOuSubitem.Resumo} não pode ter vistas solicitada porque o mesmo possui itens filhos!");
        }

        internal void PedirVistas(int reuniaoItemID, Guid codigoParticipante, int usuarioID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = ItensAtivos.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if(itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            itemOuSubitem.PedirVistas(ParticipantesAtivos.FirstOrDefault(p => p.Codigo == codigoParticipante), usuarioID);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }

        internal void RemoverPedidoVistas(int reuniaoItemID, int usuarioID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = Itens.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            itemOuSubitem.RemoverPedidoVistas(usuarioID);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }
    }
}