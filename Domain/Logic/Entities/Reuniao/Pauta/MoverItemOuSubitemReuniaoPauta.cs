namespace Domain.Logic.Entities.Reuniao.Pauta
{
    using ConstantTypes;
    using System.Linq;

    public partial class ReuniaoPauta
    {
        internal void MoverItemOuSubItemParaCima(int reuniaoPautaItemID, int usuarioID)
        {
            VerificaSePodeMoverItemOuSubItemParaBaixoOuParaCima(reuniaoPautaItemID);
            if (!EhValido) return;

            var itemOuSubItem = ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemID);
            var menorOrdem = ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == itemOuSubItem.ReuniaoPautaItemPaiID).Min(x => x.Ordem);

            if (itemOuSubItem.Ordem == menorOrdem)
            {
                AdicionarQuebraDeRegra($"O {(itemOuSubItem.ReuniaoConfiguradorPautaID.HasValue ? "item" : "subitem")} {itemOuSubItem.Resumo} já possui a menor ordem dos {(itemOuSubItem.ReuniaoConfiguradorPautaID.HasValue ? "itens" : "subitens")}!");
                return;
            }

            itemOuSubItem.AtualizarOrdem(ItensAtivos.OrderBy(i => i.Ordem).Last(x => x.ReuniaoPautaItemPaiID == itemOuSubItem.ReuniaoPautaItemPaiID && x.Ordem < itemOuSubItem.Ordem), usuarioID);
        }

        internal void MoverItemOuSubItemParaBaixo(int reuniaoPautaItemID, int usuarioID)
        {
            VerificaSePodeMoverItemOuSubItemParaBaixoOuParaCima(reuniaoPautaItemID);
            if (!EhValido) return;

            var itemOuSubItem = ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemID);
            var maiorOrdem = ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == itemOuSubItem.ReuniaoPautaItemPaiID).Max(x => x.Ordem);

            if (itemOuSubItem.Ordem == maiorOrdem)
            {
                AdicionarQuebraDeRegra($"O {(itemOuSubItem.ReuniaoConfiguradorPautaID.HasValue ? "item" : "subitem")} {itemOuSubItem.Resumo} já possui a maior ordem dos {(itemOuSubItem.ReuniaoConfiguradorPautaID.HasValue ? "itens" : "subitens")}!");
                return;
            }

            itemOuSubItem.AtualizarOrdem(ItensAtivos.OrderBy(i => i.Ordem).First(x => x.ReuniaoPautaItemPaiID == itemOuSubItem.ReuniaoPautaItemPaiID && x.Ordem > itemOuSubItem.Ordem), usuarioID);
        }

        private void VerificaSePodeMoverItemOuSubItemParaBaixoOuParaCima(int reuniaoPautaItemID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            if (!EhValido) return;

            VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!EhValido) return;

            var itemOuSubItem = ItensAtivos.FirstOrDefault(x => x.ReuniaoPautaItemID == reuniaoPautaItemID);
            if (itemOuSubItem == null)
            {
                AdicionarQuebraDeRegra("O item ou subitem informado não foi localizado!");
                return;
            }

            itemOuSubItem.VerificaSeEstaComSituacao(ESituacaoReuniaoPautaItem.ATIVO);
            if (itemOuSubItem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubItem.ObterMensagens());
        }
    }
}