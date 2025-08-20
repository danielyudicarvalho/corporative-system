namespace Repository.Logic.Modules.IFiscalizacao
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IIrregularidadeFiscalizadaRepository : IBaseRepositorio<IrregularidadeFiscalizada>
    {
        IQueryable<IrregularidadeFiscalizada> ObterTodasAtivas();
        IQueryable<IrregularidadeFiscalizada> ObterAtivasPorTipoPessoa(ETipoPessoa tipoPessoaValorID);
    }
}