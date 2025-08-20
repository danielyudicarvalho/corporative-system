namespace Application.ViewModel.Cadastro.Avaliacao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    public class ResultadoConsultaAvaliacaoViewModel
    {
        public int AvaliacaoID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicial { get; set; }
        public DateTime DataFinal { get; set; }
        public ESituacaoAvaliacao SituacaoValorID { get; set; }
        public ETipoAvaliacao TipoAvaliacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public bool PodeAlterar  { get; set; }
        public bool Finalizada { get; set; }
        public bool PodeImprimir { get; set; }
        public bool PodeCancelar { get; set; }
        public List<AvaliacaoPessoaViewModel> ParesAvaliacao { get; set; } = new List<AvaliacaoPessoaViewModel>();
    }
}
