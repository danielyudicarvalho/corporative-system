using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Postagem;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using Application.ViewModel.Cadastro.Arquivo.Anexo;
using System.ComponentModel.DataAnnotations;
using System;

namespace Application.ViewModel.Postagem.DiarioOficial
{
    public class InserirPublicacaoDiarioOficialViewModel : BaseViewModel 
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o tipo da publicação!")]
        [Display(Name = "Tipo publicação:")]
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }

        [Display(Name = "Tipo de documento:")]
        [Required(ErrorMessage = "Informe o tipo de documento!")]
        public ETipoDocumentoDiarioOficial? TipoDocumentoValorID { get; set; }

        [Display(Name = "Data da publicação:")]
        [Required(ErrorMessage = "Informe a data da publicação!")]
        public DateTime? DataPublicacao { get; set; }

        [Display(Name = "Edição:")]
        [Required(ErrorMessage = "Informe a edição!")]
        public int? Edicao { get; set; }

        [Display(Name = "Seção:")]
        [Required(ErrorMessage = "Informe a seção!")]
        public int? Secao { get; set; }

        [Display(Name = "Página:")]
        [Required(ErrorMessage = "Informe a página!")]
        public int? Pagina { get; set; }

        [Display(Name = "Link:")]
        [Required(ErrorMessage = "Informe o link!")]
        public string Link { get; set; }
        
        public  NovoAnexoViewModel Anexo { get; set; }
    }
}
