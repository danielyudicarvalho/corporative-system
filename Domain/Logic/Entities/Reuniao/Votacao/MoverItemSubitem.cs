namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System.Linq;

    public partial class Reuniao 
    {
        internal void MoverItemOuSubitemParaCima(int reuniaoItemID, int usuarioID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = Itens.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            var menorOrdem = Itens.Where(x => x.ReuniaoItemPaiID == itemOuSubitem.ReuniaoItemPaiID).Min(x => x.Ordem);
            if (itemOuSubitem.Ordem == menorOrdem)
            {
                AdicionarQuebraDeRegra($"O {(!itemOuSubitem.ReuniaoItemPaiID.HasValue ? "item" : "subitem")} {itemOuSubitem.Resumo} já possui a menor ordem dos {(!itemOuSubitem.ReuniaoItemPaiID.HasValue ? "itens" : "subitens")}!");
                return;
            }

            itemOuSubitem.AtualizarOrdem(Itens.OrderBy(i => i.Ordem).Last(x => x.ReuniaoItemPaiID == itemOuSubitem.ReuniaoItemPaiID && x.Ordem < itemOuSubitem.Ordem), usuarioID);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }

        internal void MoverItemOuSubitemParaBaixo(int reuniaoItemID, int usuarioID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = Itens.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            var maiorOrdem = Itens.Where(x => x.ReuniaoItemPaiID == itemOuSubitem.ReuniaoItemPaiID).Max(x => x.Ordem);
            if (itemOuSubitem.Ordem == maiorOrdem)
            {
                AdicionarQuebraDeRegra($"O {(!itemOuSubitem.ReuniaoItemPaiID.HasValue ? "item" : "subitem")} {itemOuSubitem.Resumo} já possui a maior ordem dos {(!itemOuSubitem.ReuniaoItemPaiID.HasValue ? "itens" : "subitens")}!");
                return;
            }

            itemOuSubitem.AtualizarOrdem(Itens.OrderBy(i => i.Ordem).First(x => x.ReuniaoItemPaiID == itemOuSubitem.ReuniaoItemPaiID && x.Ordem > itemOuSubitem.Ordem), usuarioID);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }
    }
}