namespace Core.Logic.Cadastro
{
    using ConstantTypes;
    using System;

    public class SumarioAnexo
    {
        public int SumarioAnexoID { get; set; }
        public int AnexoID { get; set; }
        public string NomeArquivo { get; set; }
        public string NomeBanco { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string NomeTabela { get; set; }
        public int ChavePrimariaTabela { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
