namespace Wcf.Confea.Interface
{
    using System.ServiceModel;
    using DataContract.ConfeaService;

    [ServiceContract]
    public interface IConsultaAnuidadeConfea
    {
        [OperationContract]
        ConsultaAnuidade ConsultaAnuidade(string sysKey, string rnp);

        [OperationContract]
        ConsultaAnuidade ConsultaAnuidadePorAno(string sysKey, string rnp, string ano);

        [OperationContract]
        ConsultaAnuidade ConsultaAnuidadeQuitadasNoMaximoTresExercicios(string sysKey, string rnp);

        [OperationContract]
        ConsultaAnuidade ConsultaAnuidadeQuitadaPorAno(string sysKey, string rnp, string ano);

        [OperationContract]
        ConsultaAnuidade ConsultaAnuidadeQuitada(string sysKey, string rnp);
    }
}
