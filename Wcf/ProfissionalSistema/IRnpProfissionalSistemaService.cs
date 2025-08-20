namespace Wcf.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Threading.Tasks;
    using System.ServiceModel;

    [ServiceContract]
    public interface IRnpProfissionalSistemaService
    {
        [OperationContract]
        Task<string> AtualizarRNP(string chaveAcesso);

        [OperationContract]
        Task<string> AtualizarRNPAtivosPorUfDeRegistro(EUF uf,string chaveAcesso);

        [OperationContract]
        Task<string> AtualizarRNPAtivosPorProfissionalID(int profissionalID, string chaveAcesso);
    }
}
