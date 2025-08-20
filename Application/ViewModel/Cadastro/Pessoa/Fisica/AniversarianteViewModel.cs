namespace Application.ViewModel.Cadastro.Pessoa.Fisica
{
    using System;
    public class AniversarianteViewModel
    {
        public int PessoaID { get; set; }
        public string Nome { get; set; }
        public DateTime? DataNascimento { get; set; }
        public Guid? AvatarArquivoID { get; set; }
    }
}
