using Domain.Architecture;

namespace Domain.Logic.Entities.Poco.GestaoPessoal
{
    public class Holerite : BaseEntity
    {
        public string Cpf { get; set; }
        public string Senha { get; set; }
        public int Codigo { get; set; }
        public int Ano { get; set; }
        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }
    }
}
