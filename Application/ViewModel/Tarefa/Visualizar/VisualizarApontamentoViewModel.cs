using System;
using System.Collections.Generic;
using Application.ViewModel.Cadastro.Arquivo.Anexo;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Tarefa.Visualizar
{
    public class VisualizarApontamentoViewModel
    {
        public int ApontamentoID { get; set; }
        public int TarefaID { get; set; }
        public ESituacao SituacaoValorApontamentoID { get; set; }
        public ESituacaoAcaoApontamento SituacaoValorAcaoID { get; set; }
        public EPrioridade? PrioridadeValorID { get; set; }
        public int? PrevisaoDeAtendimento { get; set; }
        public int? ApontamentoPaiID { get; set; }
        public int? UsuarioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int AreaID { get; set; }
        public int? ServicoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataApontamento { get; set; }
        public TimeSpan? HoraGastaApontamento { get; set; }
        public string Descricao { get; set; }

        //public virtual Tarefa Tarefa { get; set; }
        public string Servico { get; set; }
        public string ServicoAnterior { get; set; }
        public string Area { get; set; }
        public string Usuario { get; set; }
        public string UsuarioCadastro { get; set; }

        public VisualizarAnexoViewModel Anexo { get; set; } = new VisualizarAnexoViewModel();
        public List<VisualizarApontamentoViewModel> ApontamentosFilhos { get; set; } = new List<VisualizarApontamentoViewModel>();
        
    }
}
