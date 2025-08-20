namespace Application.ViewModel.Processo.Administrativo.Manutencao.Documento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class MetadadoDocumentoPorMetadadoViewModel
    {
        public int MetadadoID { get; set; }
        public string Descricao { get; set; }
        public ETipoMetadado TipoMetaDadoValorID { get; set; }

        [StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres.")]
        public string Texto { get; set; }

        public DateTime? Data { get; set; }
        public EBoleano? Logico { get; set; }
        public int? Inteiro { get; set; }
        public decimal? Decimal { get; set; }
    }
}