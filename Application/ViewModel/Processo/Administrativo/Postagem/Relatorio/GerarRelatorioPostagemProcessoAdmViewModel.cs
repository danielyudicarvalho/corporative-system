using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Base;

namespace Application.ViewModel.Processo.Administrativo.Postagem.Relatorio
{
    public class GerarRelatorioPostagemProcessoAdmViewModel : BaseViewModel
    {
        [Display(Name = "Data da postagem:")]
        [Required(ErrorMessage = "Informe a data Data da postagem!")]
        public DateTime? DataPostagem { get; set; }

        [Display(Name = "Área:")]
        [Required(ErrorMessage = "Informe a área!")]
        public int? AreaID { get; set; }

        [Display(Name = "Usuário Cadastro Documento:")]
        public int? UsuarioCadastroDocumentoID { get; set; }
        public IList<SelectListItem> Usuarios { get; set; }


        public List<ResulatadoConsultaGerarRelatorioPostagemProcessoAdmViewModel> Vinculos { get; set; }

        private List<SelectListItem> areas;
        public List<SelectListItem> Areas
        {
            get { return areas; }
            set
            {
                areas = value;
                if (areas != null && areas.Count == 1)
                    AreaID = int.Parse(areas.First().Value);
            }
        }

        public List<int> ObterProcessoAdmPostagemIDs()
        {
            return Vinculos?.Where(x=>x.Selecionado).Select(x => x.ProcessoAdmPostagemID).ToList();
        }
    }
}
