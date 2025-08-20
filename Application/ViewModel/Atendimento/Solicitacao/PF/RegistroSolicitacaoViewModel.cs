namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class RegistroSolicitacaoViewModel : SolicitanteViewModel
    {
        [Display(Name = "Título:"), Required(ErrorMessage = "Informe o Título.")]
        public int? TituloProfissionalID { get; set; }
        public IQueryable<TituloProfissional> Titulos { get; set; }

        [Display(Name = "Instituição de Ensino:"), Required(ErrorMessage = "Informe a Instituição Ensino.")]
        public string DescricaoInstituicao { get; set; }

        [Display(Name = "Instituição de Ensino:"), Required(ErrorMessage = "Informe a Instituição Ensino.")]
        public int? InstituicaoCampusID { get; set; }

        [Display(Name = "Curso:"), Required(ErrorMessage = "Informe o Curso.")]
        public string DescricaoCurso { get; set; }

        [Display(Name = "Curso:"), Required(ErrorMessage = "Informe o Curso.")]
        public int? CursoID { get; set; }

        [Display(Name = "Data Colação/Conclusão:"), Required(ErrorMessage = "Informe a Data da Colação/Conclusão.")]
        public DateTime? DataColacaoConclusao { get; set; }

        public bool EhTextBox { get; set; }
        public Solicitacao Solicitacao { get; set; }
    }
}