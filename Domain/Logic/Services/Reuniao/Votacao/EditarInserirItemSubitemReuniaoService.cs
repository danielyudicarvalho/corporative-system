namespace Domain.Logic.Services.Reuniao.Votacao
{
    using ConstantTypes.Reuniao;
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Linq;

    public partial class ReuniaoService
    {
        public Reuniao ObterParaEditarItemSubitem(Guid codigo, int reuniaoItemID)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeInserirItemOuSubitemOuEditarItemOuSubitem(reuniaoItemID);
            return reuniao;
        }

        public Reuniao EditarItem(Guid codigo, int reuniaoItemID, string resumo, EAcaoReuniaoPautaItem? acaoValorID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.EditarItem(reuniaoItemID, resumo, acaoValorID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var itemSubitem = reuniao.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{(itemSubitem.ReuniaoItemPaiID.HasValue ? "Subitem" : "Item")} {itemSubitem.OrdemCompleta} atualizado com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível atualizado o {(itemSubitem.ReuniaoItemPaiID.HasValue ? "Subitem" : "Item")} {itemSubitem.OrdemCompleta}!");

            return reuniao;
        }

        public Reuniao ObterParaInserirItemSubitem(Guid codigo, int? reuniaoItemPaiID)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeInserirItemOuSubitemOuEditarItemOuSubitem(reuniaoItemPaiID);
            return reuniao;
        }

        public Reuniao InserirItemSubitem(Guid codigo, int? reuniaoItemPaiID, EAcaoReuniaoPautaItem acaoValorID, string resumo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.InserirItemSubitem(reuniaoItemPaiID, acaoValorID, resumo, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{(reuniaoItemPaiID.HasValue ? "Subitem" : "Item")} {resumo} inserido com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível inserir o {(reuniaoItemPaiID.HasValue ? "subitem" : "item")} {resumo}!");

            return reuniao;
        }
    }
}