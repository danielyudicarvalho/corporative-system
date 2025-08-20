namespace Domain.Logic.Services.Financeiro.Boleto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System.Net;
    public class BoletoBancoBrasilLogApiService : BaseService<BoletoBancoBrasilLogApi>, IBoletoBancoBrasilLogApiService
    {
        public BoletoBancoBrasilLogApiService(IBoletoBancoBrasilLogApiRepository repository) : base(repository) { }

        public BoletoBancoBrasilLogApi InserirLog(string acao, string json, string url, UsuarioLogado usuario)
        {
            return InserirLog(new BoletoBancoBrasilLogApi(null, acao, json, url, usuario.UsuarioID));
        }

        public BoletoBancoBrasilLogApi InserirLog(string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario)
        {
            return InserirLog(new BoletoBancoBrasilLogApi(null, acao, json, url, statusCode, usuario.UsuarioID));
        }

        public BoletoBancoBrasilLogApi InserirLog(int boletoID, string acao, string json, string url, UsuarioLogado usuario)
        {
            return InserirLog(new BoletoBancoBrasilLogApi(boletoID,acao, json, url, usuario.UsuarioID));
        }

        public BoletoBancoBrasilLogApi InserirLog(int boletoID, string acao, string json, string url, HttpStatusCode statusCode, UsuarioLogado usuario)
        {
            return InserirLog(new BoletoBancoBrasilLogApi(boletoID,acao, json, url, statusCode, usuario.UsuarioID));
        }

        private BoletoBancoBrasilLogApi InserirLog(BoletoBancoBrasilLogApi log)
        {
            if (!log.EstadoValido()) return log;

            if (_repository.Inserir(log))
                log.AdicionarMensagemDeSucesso("Log inserido com sucesso!");
            else
                log.AdicionarQuebraDeRegra("Não foi possível inserir o log!");

            return log;
        }
    }
}