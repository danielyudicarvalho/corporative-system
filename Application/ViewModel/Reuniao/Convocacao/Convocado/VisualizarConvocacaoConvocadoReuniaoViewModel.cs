namespace Application.ViewModel.Reuniao.Convocacao.Convocado
{
    using Cadastro.Arquivo.Anexo.Sumario;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using System;
    using Agenda.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    public class VisualizarConvocacaoConvocadoReuniaoViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Mensagem:")]
        public string Texto { get; set; }
        public DateTime? DataEnvioConvocacao { get; set; }
        public int ReuniaoConvocadoID { get; set; }
        public int ReuniaoConvocacaoID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public int? CargoID { get; set; }
        public int? PessoaID { get; set; }
        public int? UsuarioID { get; set; }

        [Display(Name = "Convocado:")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Data do Envio:")]
        public DateTime? DataEnvio { get; set; }

        [Display(Name = "Data da Leitura:")]
        public DateTime? DataLeitura { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Data confirmação:")]
        public DateTime? DataConfirmacao { get; set; }

        [Display(Name = "Confirmação:")]
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public int? UsuarioEnvioID { get; set; }

        [Display(Name = "Situação da Convocação:")]
        public ESituacaoReuniaoConvocado SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }
        public string Cargo { get; set; }
        public string Pessoa { get; set; }
        public string UsuarioEnvio { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool PossuiUsuario => UsuarioID.HasValue;
        public SumarioAnexoViewModel SumarioAnexo { get; set; }
    }
}
