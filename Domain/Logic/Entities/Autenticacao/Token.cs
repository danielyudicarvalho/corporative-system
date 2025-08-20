namespace Domain.Logic.Entities.Autenticacao
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;
    public class Token : BaseEntity
    {
        public Token()   {  }

        public Token(string token, EOrigemTokenJWT origem, DateTime dataEmissao, DateTime dataExpirassao)
        {
            Valor = token;
            OrigemTokenValorID = origem;
            DataEmissao = dataEmissao;
            DataExpirassao = dataExpirassao;
            DataCadastro = DateTime.Now;            
        }

        public int TokenID { get; set; }
        public string Valor { get; set; }
        public EOrigemTokenJWT OrigemTokenValorID { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime DataExpirassao { get; set; }
        public DateTime DataCadastro { get; set; }

        public bool EstaValido => DataExpirassao > DateTime.Now;

        public override bool EstadoValido()
        {

            if (string.IsNullOrWhiteSpace(Valor))
                AdicionarQuebraDeRegra("Informe o token!");

            if (OrigemTokenValorID <= 0)
                AdicionarQuebraDeRegra("Informe a origem do token!");

            if (DataEmissao == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data da emissão!");

            if (DataExpirassao == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de expirassão!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");


            return EhValido;
        }
    }
}
