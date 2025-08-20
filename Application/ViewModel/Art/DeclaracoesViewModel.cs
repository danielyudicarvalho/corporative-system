using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.Art
{
    [Serializable]
    public class DeclaracoesEntidadeClasseLeiViewModel : BaseArtViewModel
    {
        public DeclaracoesEntidadeClasseLeiViewModel()
        {
            EntidadesClasse = new List<SelectListItem>();
        }

        [Display(Name = "Observação Complementar:"), StringLength(110, ErrorMessage = "Máximo 110 caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "Entidade Classe*:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string EntidadeClasseID { get; set; }
        public IEnumerable<SelectListItem> EntidadesClasse { get; set; }

        [Display(Name = @"Qualquer conflito ou litígio originado do presente contrato, bem como sua interpretação ou execução, será resolvido por arbitragem, 
                          de acordo com a Lei nº 9.307, de 23 de setembro de 1996, por meio do Centro de Mediação e Arbitragem - CMA vinculado ao Crea-MS, 
                          nos termos do regulamento de arbitragem que, expressamente, as partes declaram concordar. O texto relativo à cláusula compromissória 
                          relativa à arbitragem será disponibilizado para opção do profissional somente no caso da impressão da ART individualizada por contrato. 
                          As assinaturas do profissional e do contratante são obrigatórias para caracterização da adesão à cláusula compromissória. Caso não opte 
                          pela declaração, o texto relativo à cláusula compromissória não será impresso na ART.")]
        public bool Lei9307 { get; set; }

        [Display(Name = @"Declaro atendimento às regras de acessibilidade previstas nas normas técnicas da ABNT, na legislação específica e no Decreto nº 5.296, de 2 de dezembro de 2004.")]
        public bool Decreto5296 { get; set; }
    }
}