using System;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Cadastro.Arquivo.Documento;
using Commons.Util;
using Domain.Logic.ConstantTypes.Cadastro.Arquivo;

namespace Application.ViewModel.Processo.Administrativo.Documento
{
    public class ProcessoAdmDocumentoMetadadoViewModel
    {
        public ProcessoAdmDocumentoMetadadoViewModel() { }

        public ProcessoAdmDocumentoMetadadoViewModel(MetadadoViewModel metadado)
        {
            MetadadoID = metadado.MetadadoID;
            TipoMetaDadoValorID = metadado.TipoMetaDadoValorID ?? 0;
            Metadado = metadado;
        }
        public int ProcessoAdmDocumentoMetadadoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int MetadadoID { get; set; }
        public ETipoMetadado TipoMetaDadoValorID { get; set; }

        [Required(ErrorMessage = "Informe o texto!")]
        [StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres.")]
        public string Texto { get; set; }

        [Required(ErrorMessage = "Informe a data!")]
        public DateTime? Data { get; set; }
        public bool Logico { get; set; }

        [Required(ErrorMessage = "Informe o valor!")]
        public int? Inteiro { get; set; }

        [Required(ErrorMessage = "Informe o valor!")]
        public decimal? Decimal { get; set; }

        public MetadadoViewModel Metadado { get; set; }

        public string ObterValorPorTipoMetado()
        {
            switch (TipoMetaDadoValorID)
            {
                case ETipoMetadado.Texto:
                    return Texto;
                case ETipoMetadado.CPF:
                case ETipoMetadado.CNPJ:
                    return Texto.FormatarIeCpfCnpj();
                case ETipoMetadado.Data:
                    return Data?.ToShortDateString() ?? string.Empty;
                case ETipoMetadado.Logico:
                    return Logico ? "Sim" : "Não";
                case ETipoMetadado.Inteiro:
                    return Inteiro?.ToString() ?? string.Empty;
                case ETipoMetadado.Decimal:
                    return Decimal?.ToString() ?? string.Empty;
                default:
                    return string.Empty;
            }
        }
    }
}
