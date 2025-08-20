namespace Application.ViewModel.Autenticacao.Jwt
{
    using Application.ViewModel.Base;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using System;
    public class TokenViewModel : BaseViewModel
    {        
        TokenViewModel() { }

        public TokenViewModel(string jwt, EOrigemTokenJWT origem, DateTime dataEmissao, DateTime dataExpirassao)
        {
            Valor = jwt;
            OrigemTokenValorID = origem;
            DataEmissao = dataEmissao;
            DataExpirassao = dataExpirassao;            
        }

        public string Valor { get; set; }
        public EOrigemTokenJWT OrigemTokenValorID { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime DataExpirassao { get; set; }
        public bool EstaValido { get; set; }
    }
}
