namespace Domain.Logic.Services.Reuniao.Pauta
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Pauta;
    using System.Linq;

    public partial class ReuniaoPautaService
    {
        public ReuniaoPauta MoverItemOuSubItemParaBaixo(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.MoverItemOuSubItemParaBaixo(reuniaoPautaItemID, usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            return AtualizarAposMoverItemOuSubItem(pauta, reuniaoPautaItemID);
        }

        public ReuniaoPauta MoverItemOuSubItemParaCima(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.MoverItemOuSubItemParaCima(reuniaoPautaItemID, usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            return AtualizarAposMoverItemOuSubItem(pauta, reuniaoPautaItemID);
        }

        private ReuniaoPauta AtualizarAposMoverItemOuSubItem(ReuniaoPauta pauta, int reuniaoPautaItemID)
        {
            var itemOuSubItem = pauta.Itens.First(i => i.ReuniaoPautaItemID == reuniaoPautaItemID);
            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso($"O {(itemOuSubItem.ReuniaoConfiguradorPautaID.HasValue ? "item" : "subitem")} {itemOuSubItem.Resumo} foi movido com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra($"Não foi possível mover o {(itemOuSubItem.ReuniaoConfiguradorPautaID.HasValue ? "item" : "subitem")} {itemOuSubItem.Resumo}!");

            return pauta;
        }
    }
}