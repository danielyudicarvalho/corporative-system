namespace Wcf.Financeiro
{
    using System.ServiceModel;
    using System.Threading.Tasks;
    using DataContract.Financeiro;

    [ServiceContract]
    public interface IAnuidadeEmpresaProfissionalService
    {
        [OperationContract]
        void AtualizarParcelasAnuidade(string sysKey);

        [OperationContract]
        void InserirAnuidades(string sysKey);

        [OperationContract]
        Task<AnuidadeProcessamento> InserirAnuidadesConfea(string sysKey, string chaveDeAcessoConfea);

        [OperationContract]
        string AtualizarAnuidadesBaixadasPorRetornoOnline(string chaveAcesso);
    }
}