namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.DeslocamentoTerrestre;

    public interface IDiariaDeslocamentoTerrestreService : IBaseService<DiariaDeslocamentoTerrestre>
    {
        DiariaDeslocamentoTerrestre Inserir(DiariaDeslocamentoTerrestre deslocamentoTerrestre, bool cadastrarRetornoInvertendoMunicipio, UsuarioLogado usuarioLogado);
        DiariaDeslocamentoTerrestre ObterPorID(int diariaDeslocamentoTerrestreID);
        DiariaDeslocamentoTerrestre Ativar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado);
        DiariaDeslocamentoTerrestre Cancelar(int diariaDeslocamentoTerrestreID, UsuarioLogado usuarioLogado);
    }
}