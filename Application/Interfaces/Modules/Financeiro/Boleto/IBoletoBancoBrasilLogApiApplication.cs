namespace Application.Interfaces.Modules.Financeiro.Boleto
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System.Net;

    public interface IBoletoBancoBrasilLogApiApplication : IBaseApplication<BoletoBancoBrasilLogApi>
    {
        void InserirLog(string acao, string json, string url, UsuarioLogado usuario);
        void InserirLog(string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario);
        void InserirLog(int boletoID, string acao, string json, string url, UsuarioLogado usuario);
        void InserirLog(int boletoID, string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario);


    }
}