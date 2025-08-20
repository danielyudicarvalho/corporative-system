namespace Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile
{
    public class ProfissionalSistemaTituloSincronizacaoMobile
    {
        public ProfissionalSistemaTituloSincronizacaoMobile() { }

        public ProfissionalSistemaTituloSincronizacaoMobile(ProfissionalTitulo profissionalTitulo)
        {
            ProfissionalTituloID = profissionalTitulo.ProfissionalTituloID;
            PessoaID = profissionalTitulo.PessoaID;
            DescricaoTitulo = profissionalTitulo.DescricaoTitulo;
        }

        public int ProfissionalTituloID { get; set; }
        public int PessoaID { get; set; }
        public string DescricaoTitulo { get; set; }
    }
}