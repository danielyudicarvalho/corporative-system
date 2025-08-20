namespace Wcf.ProfissionalSistema
{
    using DataContract.ProfissionalSistema;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IProfissionalSistemaService
    {
        [OperationContract, WebGet(UriTemplate = "/ObterProfissionais/json?sysKey={sysKey}&id={id}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoProfissionalMobile ObterProfissionais(string sysKey, string id);

        [OperationContract, WebGet(UriTemplate = "/ObterTotalProfissionais/{sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoProfissionalMobile ObterTotalProfissionais(string sysKey);

        [OperationContract, WebGet(UriTemplate = "/ObterProfissionaisV2/{sysKey}/{profissionalSistemaGerencialJsonID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoProfissionalMobile ObterProfissionaisV2(string sysKey, string profissionalSistemaGerencialJsonID);

        [OperationContract, WebGet(UriTemplate = "/ObterProfissionalValidoParaEmissaoDeReceitaPorCpf/json?chaveAcesso={chaveAcesso}&cpf={cpf}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoProfissionalParaEmissaoDeReceita ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(string chaveAcesso, string cpf);

        [OperationContract, WebGet(UriTemplate = "/ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro/json?chaveAcesso={chaveAcesso}&ufRegistro={ufRegistro}&numeroRegistro={numeroRegistro}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoProfissionalParaEmissaoDeReceita ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(string chaveAcesso, EUF ufRegistro, string numeroRegistro);
    }
}