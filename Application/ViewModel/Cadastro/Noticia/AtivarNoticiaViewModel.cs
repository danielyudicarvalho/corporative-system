namespace Application.ViewModel.Cadastro.Noticia
{
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class AtivarNoticiaViewModel
    {
        public int NoticiaID { get; set; }
        public EGrupoAcesso GrupoAcesso { get; set; }

        [Display(Name = "Título:")]
        public string Titulo { get; set; }

        [Display(Name = "Público Alvo:"), Required(ErrorMessage = "Informe o {0}")]
        public List<int> Grupos { get; set; } = new List<int>();
    }
}