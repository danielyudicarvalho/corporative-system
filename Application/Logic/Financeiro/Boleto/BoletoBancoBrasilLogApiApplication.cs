namespace Application.Logic.Financeiro.Boleto
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Modules.Financeiro.Boleto;
    using System.Net;

    public class BoletoBancoBrasilLogApiApplication : BaseApplication<BoletoBancoBrasilLogApi>, IBoletoBancoBrasilLogApiApplication
    {
        private readonly IBoletoBancoBrasilLogApiService _service;

        public BoletoBancoBrasilLogApiApplication(IBoletoBancoBrasilLogApiService service)
        {
            _service = service;
        }

        public void InserirLog(string acao, string json, string url, UsuarioLogado usuario)
        {
            Entidade = _service.InserirLog(acao, json, url, usuario);
        }

        public void InserirLog(string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario)
        {
            Entidade = _service.InserirLog(acao, json, url, statusCode, usuario);
        }

        public void InserirLog(int boletoID, string acao, string json, string url, UsuarioLogado usuario)
        {
            Entidade = _service.InserirLog(boletoID, acao, json, url, usuario);
        }

        public void InserirLog(int boletoID, string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario)
        {
            Entidade = _service.InserirLog(boletoID, acao, json, url, statusCode, usuario);
        }
    }
}