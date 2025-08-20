namespace Application.ViewModel.Reuniao.Convocacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;

    public class VisualizarReuniaoConvocadoViewModel
    {
        public Guid Id { get; set; }
        public int? ProfissionalSistemaConselheiroID { get; set; }
        public int? ReuniaoConvocadoEfetivoID { get; set; }
        public string NomeConvocadoEfetivo { get; set; }
        public string Cargo { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Descricao { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime? DataLeitura { get; set; }
        public string Justificativa { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public string UsuarioEnvio { get; set; }
        public ESituacaoReuniaoConvocado SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PodeSerCancelado { get; protected set; }
        public bool PodeReenviarConvocacao { get; protected set; }
        public bool PodeSolicitarConvocacaoDoSuplente { get; set; }

        public List<VisualizarReuniaoConvocadoHistoricoViewModel> Historicos { get; set; } = new List<VisualizarReuniaoConvocadoHistoricoViewModel>();
    }
}