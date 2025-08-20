namespace Application.ViewModel.Art.Multipla
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class ContratanteArtMultiplaViewModel : BaseArtViewModel
    {
        public ContratanteArtMultiplaViewModel()
        {
            PaisID = EPais.Brasil;
        }

        public int? EmpresaContratadaID { get; set; }
        public int ContratanteArtID { get; set; }
        public EnderecoArtMultiplaViewModel Endereco { get; set; }
        public List<VisualizarContratanteArtViewModel> Contratantes { get; set; } = new List<VisualizarContratanteArtViewModel>();

        [Display(Name = "Tipo do Contratante:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoContratante? TipoContratanteValorID { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Nome:"), StringLength(170, ErrorMessage = "Máximo 170 caracteres!")]
        public string NomeContratante { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "País:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EPais? PaisID { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), StringLength(10, ErrorMessage = "Máximo 9 caracteres!"), Display(Name = "CEP:")]
        public string Cep { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Tipo do Documento:")]
        public ETipoDocumento? TipoDocumentoValorID { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Número do Documento:"), StringLength(50, ErrorMessage = "Máximo 50 caracteres!")]
        public string NumeroDocumento { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data de Início:")]
        public DateTime? DataInicio { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Data de Previsão de Término:")]
        public DateTime? PrevisaoTermino { get; set; }

        [Display(Name = "Valor do Contrato:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ValorContrato { get; set; }

        [Display(Name = "Tipo de Ação Institucional:")]
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }

        [Display(Name = "Número do Convênio:"), StringLength(15, ErrorMessage = "Máximo 15 caracteres!")]
        public string NumeroConvenio { get; set; }
    }
}