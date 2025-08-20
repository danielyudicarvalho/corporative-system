namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System.Linq;

    public partial class Reuniao
    {
        internal void VerificaSePodeInserirItemOuSubitemOuEditarItemOuSubitem(int? reuniaoItemID)
        {
            VerificaSeReuniaoEstaEmAndamentoNaoPossuindoItemAguardandoVotacaoOuEmVotacao();
            if (!EhValido) return;

            if (!reuniaoItemID.HasValue) return;

            var itemOuSubitem = Itens.FirstOrDefault(i => i.ReuniaoItemID == reuniaoItemID);
            if (itemOuSubitem == null)
            {
                AdicionarQuebraDeRegra("Item/Subitem não encontrado!");
                return;
            }

            itemOuSubitem.VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ATIVO);
            if (itemOuSubitem.EhValido) return;

            AdicionarQuebrasDeRegra(itemOuSubitem.ObterMensagens());
        }

        internal void EditarItem(int reuniaoItemID, string resumo, EAcaoReuniaoPautaItem? acaoValorID, int usuarioID)
        {
            VerificaSePodeInserirItemOuSubitemOuEditarItemOuSubitem(reuniaoItemID);
            if (!EhValido) return;

            var itemSubItem = Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            itemSubItem.Editar(resumo, acaoValorID, usuarioID);
            if (itemSubItem.EhValido)
                InformarUsuarioDataAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(itemSubItem.ObterMensagens());
        }

        internal void InserirItemSubitem(int? reuniaoItemPaiID, EAcaoReuniaoPautaItem acaoValorID, string resumo, int usuarioID)
        {
            VerificaSePodeInserirItemOuSubitemOuEditarItemOuSubitem(reuniaoItemPaiID);
            if (!EhValido) return;

            ReuniaoItem itemSubItem;
            if (reuniaoItemPaiID.HasValue)
            {
                var itemPai = Itens.First(i => i.ReuniaoItemID == reuniaoItemPaiID.Value);
                itemSubItem = new ReuniaoItem(itemPai, itemPai.Filhos.Select(i => i.Ordem).DefaultIfEmpty(0).Max() + 1, itemPai.Nivel + 1, acaoValorID, resumo, usuarioID);
            }
            else
                itemSubItem = new ReuniaoItem(null, Itens.Where(i => !i.ReuniaoItemPaiID.HasValue).Select(i => i.Ordem).DefaultIfEmpty(0).Max() + 1, 1, acaoValorID, resumo, usuarioID);

            itemSubItem.EstadoValidoInserirItemSubItem();
            if (itemSubItem.EhValido)
            {
                if (Itens.Any(x => x.Resumo == itemSubItem.Resumo && x.Nivel == itemSubItem.Nivel))
                {
                    AdicionarQuebraDeRegra($"O resumo {itemSubItem.Resumo} já foi adicionado!");
                    return;
                }

                InformarUsuarioDataAtualizacao(usuarioID);
                Itens.Add(itemSubItem);
                return;
            }

            AdicionarQuebrasDeRegra(itemSubItem.ObterMensagens());
        }
    }
}