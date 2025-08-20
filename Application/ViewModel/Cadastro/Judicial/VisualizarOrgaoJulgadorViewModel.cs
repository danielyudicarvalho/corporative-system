namespace Application.ViewModel.Cadastro.Judicial
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    public class VisualizarOrgaoJulgadorViewModel 
    {
        public int OrgaoJulgadorID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
        public ESituacaoOrgaoJulgador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string NomeUsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
