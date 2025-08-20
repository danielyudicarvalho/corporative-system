namespace Application.ViewModel.Processo
{
    using Cadastro.Valor;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ProcessoMotivoViewModel
    {
        public int ProcessoMotivoID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public List<ValorViewModel> AcoesProcessoAdm { get; set; } = new List<ValorViewModel>();
        public List<ValorViewModel> SituacoesProcessoAI { get; set; } = new List<ValorViewModel>();
        public List<ValorViewModel> SituacoesPenalidadeJulgamento { get; set; } = new List<ValorViewModel>();
    }
}