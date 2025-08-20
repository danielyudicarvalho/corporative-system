namespace Application.ViewModel.Reuniao.Convocacao
{
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;

    public class VisualizarReuniaoConvocadoHistoricoViewModel
    {
        public DateTime? DataEnvio { get; set; }
        public DateTime? DataLeitura { get; set; }
        public string Justificativa { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public string Email { get; set; }
        public string Usuario { get; set; }
        public string Texto { get; set; }
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public EAcaoReuniaoConvocado AcaoValorID { get; set; }
        public string UsuarioEnvio { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}