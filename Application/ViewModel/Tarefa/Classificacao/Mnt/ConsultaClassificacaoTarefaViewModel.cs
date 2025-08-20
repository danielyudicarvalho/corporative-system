using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Classificacao.Mnt
{
    public class ConsultaClassificacaoTarefaViewModel : BaseViewModel
    {
        [Display(Name = "Tarefas sem classificação?")]
        public EBoleano? SemClassificacao { get; set; }

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área Filha:")]
        public int? AreaFilhaID { get; set; }
        public List<SelectListItem> AreasFilhas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Número da Tarefa:")]
        public int? TarefaID { get; set; }

        [Display(Name = "Usuário classificação:")]
        public int? UsuarioClassificacaoID { get; set; }
        public List<SelectListItem> Usuarios { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoClassificacaoTarefa? SituacaoValorID { get; set; }

        [Display(Name = "Classificação:")]
        public ETipoClassificacaoTarefa? TarefaTipoValorID { get; set; }

        [Display(Name = "Sprint:")]
        public int? Sprint { get; set; }
        public List<ResultadoConsultaClassificacaoTarefaViewModel> Tarefas { get; set; }

        public bool EstadoValido()
        {
            if(!AreaID.HasValue && !TarefaID.HasValue)
                AdicionarQuebraDeRegra("Informe a Área ou o Nº da Tarefa!");

            return EhValido;
        }

    }
}
