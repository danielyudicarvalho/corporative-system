namespace Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil
{
    using Architecture;
    using Autenticacao;
    using System;
    using System.Linq;
    using System.Net;
    using static System.DateTime;

    public class BoletoBancoBrasilLogApi : BaseEntity
    {
        public const string AcaoListar = "Listar";
        public const string AcaoRegistrar = "Registrar";
        public const string AcaoDetalhar = "Detalhar";
        public const string AcaoAlterar = "Alterar";
        public const string AcaoBaixar = "Baixar";

        public BoletoBancoBrasilLogApi() { }

        public BoletoBancoBrasilLogApi(int? boletoID, string acao, string json, string url, int usuarioID)
        {
            BoletoID = boletoID;
            Acao = acao;
            Json = json;
            Url = url;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public BoletoBancoBrasilLogApi(int? boletoID, string acao, string json, string url, HttpStatusCode statusCode, int usuarioID)
        {
            BoletoID = boletoID;
            Acao = acao;
            Json = json;
            Url = url;
            StatusCode = statusCode;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int BoletoBancoBrasilLogApiID { get; set; }
        public int? BoletoID { get; set; }
        public string Acao { get; set; }
        public string Json { get; set; }
        public string Url { get; set; }
        public HttpStatusCode? StatusCode { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Acao))
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");
            else if (!new[] { AcaoListar, AcaoAlterar, AcaoBaixar, AcaoDetalhar, AcaoRegistrar }.Contains(Acao))
                AdicionarQuebraDeRegra("Ação inválida!");

            if (string.IsNullOrWhiteSpace(Json))
                AdicionarQuebraDeRegra("Obrigatório informar o json!");

            if (string.IsNullOrWhiteSpace(Url))
                AdicionarQuebraDeRegra("Obrigatório informar a url!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }
    }
}