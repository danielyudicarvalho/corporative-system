namespace Application.ViewModel.Receituario.Externa
{
    using System.ComponentModel.DataAnnotations;

    public class TransmitirReceitaRecomendacaoFormularioViewModel
    {
        public int TransmitirReceitaRecomendacaoFormularioID { get; set; }

        [Display(Name = "Diagnóstico IAGRO:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string DiagnosticoIDIAGRO { get; set; }

        [Display(Name = "Nome Popular Diagnóstico:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(100, ErrorMessage = "Nome Popular Diagnóstico deve ter no máximo 100 caracteres!")]
        public string NomePopularDiagnostico { get; set; }

        [Display(Name = "Produto IAGRO:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ProdutoIDIAGRO { get; set; }

        [Display(Name = "Área Tratar:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string AreaTratar { get; set; }

        [Display(Name = "Dose:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Dose { get; set; }

        [Display(Name = "Unidade de Medida Dose:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string UnidadeMedidaDoseID { get; set; }

        [Display(Name = "Intervalo de Segurança:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string IntervaloSeguranca { get; set; }

        [Display(Name = "Quantidade Total:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string QuantidadeTotal { get; set; }

        [Display(Name = "Unidade Medida Total:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string UnidadeMedidaTotalID { get; set; }

        [Display(Name = "Volume Calda:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string VolumeCalda { get; set; }

        [Display(Name = "Unidade Medida Volume Calda:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string UnidadeMedidaVolumeCaldaID { get; set; }

        [Display(Name = "Modalidade IAGRO:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ModalidadeIDIAGRO { get; set; }

        [Display(Name = "Número da Aplicação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroAplicacao { get; set; }

        [Display(Name = "Época da Aplicação:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(100, ErrorMessage = "Época da Aplicação deve ter no máximo 100 caracteres!")]
        public string EpocaAplicacao { get; set; }

        [Display(Name = "Observação:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "Observação deve ter no máximo 200 caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "Classe Agronômica IAGRO:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ClasseAgronomicaIDIAGRO { get; set; }

        [Display(Name = "Instruções Aplicação Aérea:"), StringLength(256, ErrorMessage = "Instruções Aplicação Aérea deve ter no máximo 256 caracteres!")]
        public string InstrucoesAplicacaoAerea { get; set; }
    }
}