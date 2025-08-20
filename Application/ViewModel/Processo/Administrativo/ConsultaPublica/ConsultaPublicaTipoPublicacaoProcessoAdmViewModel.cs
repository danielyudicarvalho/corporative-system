using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Application.ViewModel.Processo.Administrativo.Manutencao;

namespace Application.ViewModel.Processo.Administrativo.ConsultaPublica
{
    public class ConsultaPublicaTipoPublicacaoProcessoAdmViewModel : BaseViewModel
    {
        [Display(Name = "Tipo publicação:")]
        [Required(ErrorMessage = "Informe o tipo de publicação!")]
        public int? TipoPublicacaoProcessoAdmID { get; set; }

        [Display(Name = "Assunto:")]
        [StringLength(200,ErrorMessage = "Máximo 200 caracteres!")]
        public string Assunto { get; set; }

        [Display(Name = "Data Inicial:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }
        public List<TipoPublicacaoProcessoAdmViewModel> TiposPubclicacao { get; set; }

        public IEnumerable<ResultadoConsultaProcessoAdministrativoViewModel> ProcessosAdministrativos { get; set; }

        public void EstadoValidoPesquisar()
        {
            if (TipoPublicacaoProcessoAdmID == null || TipoPublicacaoProcessoAdmID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo de publicação!");
        }
    }
}
