namespace Wcf.Fiscalizacao.Ficha
{
    using DataContract.Fiscalizacao.Ficha;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IFichaVisitaService
    {
        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/CadastrarFicha", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool CadastrarFicha(FichaVisitaMobile fichaVisita);

        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/CadastrarImagenFicha", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool CadastrarImagenFicha(AnexoFichaVisitaMobile anexoFichaVisita);

        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/CadastrarFichaV2", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool CadastrarFichaV2(FichaVisitaMobileV2 fichaVisita);

        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/CadastrarImagemFichaV2", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool CadastrarImagemFichaV2(AnexoFichaVisitaMobile anexoFichaVisita);
    }
}