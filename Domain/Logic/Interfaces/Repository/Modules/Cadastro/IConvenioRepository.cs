namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Architecture;
    using ConstantTypes;
    using Entities.Cadastro;

    public interface IConvenioRepository : IBaseRepositorio<Convenio>
    {
        Convenio ObterConvenioPorTipoENumero(ETipoAcaoInstitucional tipoAcaoInstitucional, string numero);
        bool ExisteConvenioPorTipoENumero(ETipoAcaoInstitucional tipoAcaoInstitucional, string numero);
    }
}