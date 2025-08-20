namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System.Linq;

    public partial class Reuniao 
    {
        internal void RemoverItemOuSubitem(int reuniaoItemID, int usuarioID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = Itens.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            itemOuSubitem.Remover(usuarioID);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }

        internal void ReativarItemOuSubitem(int reuniaoItemID, int usuarioID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            var itemOuSubitem = Itens.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            itemOuSubitem.Reativar(usuarioID);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }
    }
}