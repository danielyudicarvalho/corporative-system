namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Reuniao.Pauta;

    public interface IReuniaoPautaService : IBaseService<ReuniaoPauta>
    {
        ReuniaoPauta ObterPorID(int reuniaoPautaID);
        ReuniaoPauta Inserir(int agendaReuniaoID, UsuarioLogado usuarioLogado);
        ReuniaoPauta Cancelar(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        ReuniaoPauta InserirItem(ReuniaoPautaItem item, UsuarioLogado usuarioLogado);
        ReuniaoPauta InserirItensProcessoAI(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        ReuniaoPauta InserirItensProcessoAtendimento(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        ReuniaoPautaItem ObterItemParaEditar(int reuniaoPautaID, int reuniaoPautaItemID);
        ReuniaoPauta EditarItem(ReuniaoPautaItem item, UsuarioLogado usuarioLogado);
        ReuniaoPauta CancelarItem(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado);
        ReuniaoPauta MoverItemOuSubItemParaCima(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado);
        ReuniaoPauta MoverItemOuSubItemParaBaixo(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado);
    }
}