namespace Domain.Logic.Entities.Cadastro
{
    public class OrgaoEmissor
    {
        public int OrgaoEmissorID { get; set; }
        public string Sigla { get; set; }
        public string Nome { get; set; }

        public string SiglaNome => $"{Sigla} - {Nome}";

    }
}
