namespace Application.Interfaces.Modules.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;

    public interface IConvenioApplication : IBaseApplication<Convenio>
    {
        bool ExisteConvenioPorTipoENumero(ETipoAcaoInstitucional tipoAcaoInstitucional, string numero);
    }
}