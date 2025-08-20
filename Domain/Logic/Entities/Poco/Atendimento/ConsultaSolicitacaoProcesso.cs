using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Poco.Atendimento
{
    public class ConsultaSolicitacaoProcesso
    {
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string NumeroRegistro { get; set; }
        public int? ServicoID { get; set; }
        public int? UsuarioMontagemID { get; set; }
        public string NumeroProtocolo { get; set; }
        public EBoleano? EhSecai { get; set; }
    }
}