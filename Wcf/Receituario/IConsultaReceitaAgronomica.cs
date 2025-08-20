namespace Wcf.Receituario
{
    using DataContract.ReceituarioService;
    using System.ServiceModel;

    [ServiceContract]
    public interface IConsultaReceitaAgronomica
    {
        [OperationContract]
        ConsultaReceita ConsultarReceita(string sysKey, string numeroReceita);
    }
}