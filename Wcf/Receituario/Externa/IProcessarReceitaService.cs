using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Wcf.Receituario.Externa
{
    [ServiceContract]
    public interface IProcessarReceitaService
    {
        [OperationContract]
        List<string> Processar(int quantidade, string chaveAcesso);

        [OperationContract]
        Task<List<string>> ProcessarReceitasValidandoWbsIagro(int quantidade, string chaveAcesso);

        [OperationContract]
        List<string> Reprocessar(int quantidade, string chaveAcesso);

        //[OperationContract]
        //Task<Cultura> ObterCultura(int culturaID);

        //[OperationContract]
        //Task<PragaDiagnostico> ObterDiagnostico(int diagnosticoID);

        //[OperationContract]
        //Task<List<Produtos>> ObterProdutos(int culturaID, int pragaID);
    }
}
