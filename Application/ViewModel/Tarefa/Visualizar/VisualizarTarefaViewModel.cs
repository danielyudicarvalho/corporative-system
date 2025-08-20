namespace Application.ViewModel.Tarefa.Visualizar
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Cadastro.Arquivo.Anexo;
    public class VisualizarTarefaViewModel : BaseViewModel
    {
        public VisualizarTarefaViewModel()
        {
            PodeAlterarServico = false;
            PodeAtribuir = false;
            PodeInteragir = false;
            PodeAutorizar = false;
        }

        public int TarefaID { get; set; }
        public int AreaOrigemID { get; set; }
        public int AreaDestinoID { get; set; }
        public int ServicoID { get; set; }
        public string ControllerRetorno { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoTarefa SituacaoValorID { get; set; }
        public EPrioridade PrioridadeValorID { get; set; }
        public int? EmpresaProfissionalPessoaID { get; set; }

        [Display(Name = "Solicitação:")]
        public string Descricao { get; set; }

        [Display(Name = "Data de abertura:")]
        public DateTime DataAbertura { get; set; }
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Previsão de Atendimento:")]
        public DateTime DataPrevisaoAtendimento { get; set; }
        public string Contato { get; set; }
        public int UsuarioCadastroID { get; set; }
        public bool EhOrigemExterna { get; set; }
        public bool PossuiAnexo { get; set; }
        public bool EncerradaLida { get; set; }

        [Display(Name = "Origem:")]
        public string AreaOrigem { get; set; }

        [Display(Name = "Destino:")]
        public string AreaDestino { get; set; }
        [Display(Name = "Solicitante:")]
        public string Pessoa { get; set; }

        [Display(Name = "Serviço:")]
        public string Servico { get; set; }
        public int AreaUltimoApontamentoID { get; set; }
        public int? UltimoApontamentoID { get; set; }

        public bool PodeAlterarServico { get; set; }
        public bool PodeInteragir { get; set; }
        public bool PodeAtribuir { get; set; }
        public bool PodeAutorizar { get; set; }


        public VisualizarAnexoViewModel Anexo { get; set; } = new VisualizarAnexoViewModel();
        public List<VisualizarApontamentoViewModel> Apontamentos { get; set; } = new List<VisualizarApontamentoViewModel>();
        public List<VisualizarTarefaAnotacaoViewModel> Anotacoes { get; set; } = new List<VisualizarTarefaAnotacaoViewModel>();
        public List<VisualizarTarefaClassificacaoViewModel> Classificacoes { get; set; } = new List<VisualizarTarefaClassificacaoViewModel>();
    }
}
