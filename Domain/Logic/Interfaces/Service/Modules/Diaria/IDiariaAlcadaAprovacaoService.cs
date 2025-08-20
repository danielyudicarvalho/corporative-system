namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.AlcadaAprovacao;

    public interface IDiariaAlcadaAprovacaoService : IBaseService<DiariaAlcadaAprovacao>
    {
        DiariaAlcadaAprovacao Inserir(DiariaAlcadaAprovacao diariaAlcadaAprovacao, UsuarioLogado usuarioLogado);
        DiariaAlcadaAprovacao ObterParaEditar(int diariaAlcadaAprovacaoID);
        DiariaAlcadaAprovacao Editar(DiariaAlcadaAprovacao alcadaAprovacao, UsuarioLogado usuarioLogado);
        DiariaAlcadaAprovacao ObterPorID(int diariaAlcadaAprovacaoID);
        DiariaAlcadaAprovacao Ativar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado);
        DiariaAlcadaAprovacao Cancelar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado);
    }
}