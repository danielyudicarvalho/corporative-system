namespace Wcf.Indicador.Divida
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IIndicadorDividaAtivaService
    {
        [OperationContract]
        string Processar(string sysKey);
    }
}
