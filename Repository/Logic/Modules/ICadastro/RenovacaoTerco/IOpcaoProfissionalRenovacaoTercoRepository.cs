namespace Repository.Logic.Modules.ICadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Architecture;

    public interface IOpcaoProfissionalRenovacaoTercoRepository : IBaseRepositorio<OpcaoProfissionalRenovacaoTerco>
    {
        bool OptouPeloTituloPorCalendario(int profissionalSistemaID, int calendarioRenovacaoTercoID);
        bool OptouPelaEntidadeClassePorCalendario(int profissionalSistemaID, int calendarioRenovacaoTercoID);
    }
}