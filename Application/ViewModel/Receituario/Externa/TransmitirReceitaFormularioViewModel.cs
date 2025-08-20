namespace Application.ViewModel.Receituario.Externa
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class TransmitirReceitaFormularioViewModel
    {
        public TransmitirReceitaFormularioViewModel()
        {
            Recomendacoes = new List<TransmitirReceitaRecomendacaoFormularioViewModel>();
        }

        [Display(Name = "Chave de Acesso:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(36, ErrorMessage = "Chave de Acesso deve ter no máximo 36 caracteres!")]
        public string ChaveAcesso { get; set; }

        [Display(Name = "CPF Profissional:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(14, ErrorMessage = "CPF Profissional deve ter no máximo 14 caracteres!")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome do Profissional:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "Nome do Profissional deve ter no máximo 200 caracteres!")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Número da Receita:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(20, ErrorMessage = "Número da Receita deve ter no máximo 20 caracteres!")]
        public string NumeroReceita { get; set; }

        [Display(Name = "Data da Emissão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataEmissao { get; set; }

        [Display(Name = "Local de Descarte da Embalagem:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string LocalDescarteEmbalagemID { get; set; }

        [Display(Name = "Cultura IAGRO:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CulturaIDIAGRO { get; set; }

        [Display(Name = "Nome do Produtor:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(156, ErrorMessage = "Nome do Produtor deve ter no máximo 156 caracteres!")]
        public string NomeProdutor { get; set; }

        [Display(Name = "CPF/CNPJ do Produtor:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(18, ErrorMessage = "CPF/CNPJ do Produtor deve ter no máximo 18 caracteres!")]
        public string CpfCnpjProdutor { get; set; }

        [Display(Name = "Localização da Propriedade Rural:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(156, ErrorMessage = "Localização da Propriedade Rural deve ter no máximo 156 caracteres!")]
        public string LocalizacaoPropriedadeRural { get; set; }

        [Display(Name = "Código IBGE:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CodigoIBGE { get; set; }

        [Display(Name = "Inscrição Estadual:"), StringLength(9, ErrorMessage = "Inscrição Estadual deve ter no máximo 9 caracteres!")]
        public string InscricaoEstadual { get; set; }

        [Display(Name = "Nome da Propriedade:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(96, ErrorMessage = "Nome da Propriedade deve ter no máximo 96 caracteres!")]
        public string NomePropriedade { get; set; }

        public List<TransmitirReceitaRecomendacaoFormularioViewModel> Recomendacoes { get; set; }
    }
}