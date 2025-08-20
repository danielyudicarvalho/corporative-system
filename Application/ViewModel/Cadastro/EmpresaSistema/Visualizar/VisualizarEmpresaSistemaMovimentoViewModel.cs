namespace Application.ViewModel.Cadastro.EmpresaSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarEmpresaSistemaMovimentoViewModel
    {
        public int EmpresaSistemaMovimentoID { get; set; }
        public ETipoEmpresaSistema TipoEmpresaSistemaValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidadeVisto { get; set; }
        public int Pontuacao { get; set; }
        public string Restricao { get; set; }
        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }
        public EMotivoSituacaoEmpresaSistema MotivoSituacaoValorID { get; set; }

        public List<VisualizarFaixaPontuacaoEmpresaEspecialViewModel> FaixasPontuacao { get; set; } = new List<VisualizarFaixaPontuacaoEmpresaEspecialViewModel>();
    }
}