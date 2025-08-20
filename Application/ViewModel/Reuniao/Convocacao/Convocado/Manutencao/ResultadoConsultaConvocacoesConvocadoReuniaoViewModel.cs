namespace Application.ViewModel.Reuniao.Convocacao.Convocado.Manutencao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Agenda.Visualizar;
    public class ResultadoConsultaConvocacoesConvocadoReuniaoViewModel
    {
        public Guid Id { get; set; }
        public string Texto { get; set; }
        public DateTime? DataEnvioConvocacao { get; set; }
        public int ReuniaoConvocadoID { get; set; }
        public int ReuniaoConvocacaoID { get; set; }
        public int? ProfissionalSistemaConselheiroID { get; set; }
        public int? CargoID { get; set; }
        public int? PessoaID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Descricao { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime? DataLeitura { get; set; }
        public string Justificativa { get; set; }
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public int? UsuarioEnvioID { get; set; }
        public ESituacaoReuniaoConvocado SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }
        public string  Convocacao { get; set; }
        public string  Conselheiro { get; set; }
        public string  Cargo { get; set; }
        public string  Pessoa { get; set; }
        public string  UsuarioEnvio { get; set; }
        public string  UsuarioCadastro { get; set; }
        public string  UsuarioAtualizacao { get; set; }
    }
}
