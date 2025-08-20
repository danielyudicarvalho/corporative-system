using System.ServiceModel;
using Wcf.DataContract.IAGROService.AgrotoxicoCulturas;

namespace Wcf.IAGRO
{    
    [ServiceContract]
    public interface IIAGROService
    {
        [OperationContract]
        ConsultaCulturas ConsultaCulturas(string sysKey);        
    }
}