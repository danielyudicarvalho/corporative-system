namespace Wcf.Receituario.Externa
{
    using Application.ViewModel.Receituario.Externa;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IReceitaAgronomicaExternaService
    {
        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/TransmitirReceitaAgronomica", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoReceitaAgroExternaViewModel TransmitirReceitaAgronomica(ReceitaAgroExternaRecebimentoViewModel receitaAgroExterna);

        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/ConsultarReceitaAgronomica", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoConsultaReceitaAgroExternaViewModel ConsultarReceitaAgronomica(ConsultaReceitaAgroExternaWbsViewModel consultaReceitaAgroExterna);
    }
}
