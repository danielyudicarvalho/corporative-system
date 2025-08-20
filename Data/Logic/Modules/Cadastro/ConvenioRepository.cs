namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;

    public class ConvenioRepository : BaseRepositorio<Convenio, ECreaContext>, IConvenioRepository
    {
        public Convenio ObterConvenioPorTipoENumero(ETipoAcaoInstitucional tipoAcaoInstitucional, string numero)
        {
            return ObterUltimo(x => x.TipoAcaoInstitucionalValorID == tipoAcaoInstitucional && x.Numero == numero);
        }

        public bool ExisteConvenioPorTipoENumero(ETipoAcaoInstitucional tipoAcaoInstitucional, string numero)
        {
            return Existe(x => x.TipoAcaoInstitucionalValorID == tipoAcaoInstitucional && x.Numero == numero);
        }
    }
}