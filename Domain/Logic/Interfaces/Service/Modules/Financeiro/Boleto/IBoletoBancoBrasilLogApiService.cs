namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using System.Net;

    public interface IBoletoBancoBrasilLogApiService : IBaseService<BoletoBancoBrasilLogApi>
    {
        BoletoBancoBrasilLogApi InserirLog(string acao, string json, string url, UsuarioLogado usuario);
        BoletoBancoBrasilLogApi InserirLog(string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario);
        BoletoBancoBrasilLogApi InserirLog(int boletoID, string acao, string json, string url, UsuarioLogado usuario);
        BoletoBancoBrasilLogApi InserirLog(int boletoID, string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario);
    }
}