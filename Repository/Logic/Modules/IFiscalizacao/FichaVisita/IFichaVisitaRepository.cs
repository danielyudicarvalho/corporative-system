namespace Repository.Logic.Modules.IFiscalizacao.FichaVisita
{
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IFichaVisitaRepository : IBaseRepositorio<FichaVisita>
    {
        EnderecoFiscalizacao ObterEnderecoContratante(string cpfCnpj);
        EnderecoFiscalizacao ObterEnderecoProprietario(string cpfCnpj);
        FichaVisita ObterFichaPorNumeroFichaVisitaMobile(string numeroFichaVisitaMobile);
        IQueryable<FichaVisita> ObterFichasDeVisitaConcluidasQuePodemGerarComunicado(int? fiscalPessoaID);
        FichaVisita ObterPorProcessoAdministrativoID(int processoAdministrativoID);
    }
}