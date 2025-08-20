namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Fiscalizacao;
    using System.Linq;

    public interface IIrregularidadeFiscalizadaRepository :IBaseRepositorio<IrregularidadeFiscalizada>
    {
        IQueryable<IrregularidadeFiscalizada> ObterTodasAtivas();
        IQueryable<IrregularidadeFiscalizada> ObterAtivasPorTipoPessoa(ETipoPessoa tipoPessoaValorID);
        IQueryable<IrregularidadeFiscalizada> ObterAtivasECanceladasPorTipoPessoa(ETipoPessoa tipoPessoaValorID);
    }
}