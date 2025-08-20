namespace Application.ViewModel.Processo.Administrativo.Postagem
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class InformarPublicacaoDiarioOficialViewModel : BaseViewModel
    {
        public int ProcessoAdmPostagemID { get; set; }

        [Display(Name = "Data Limite:")]
        public DateTime DataLimite { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Edição:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Edicao { get; set; }

        [Display(Name = "Seção:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Secao { get; set; }

        [Display(Name = "Página:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Pagina { get; set; }

        [Display(Name = "Publicação em qual Diário Oficial:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }

        [Display(Name = "Data da Publicação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataPublicacao { get; set; }

        [Display(Name = "Link:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(156, ErrorMessage = "O Link deve ter no máximo 156 caracteres.")]
        public string Link { get; set; }

        [Display(Name = "Anexo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public NovoAnexoViewModel Anexo { get; set; }
    }
}