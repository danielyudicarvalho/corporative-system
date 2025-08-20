namespace Application.ViewModel.Receituario.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoPesquisaReceitaViewModel
    {
        public int ReceitaAgronomicaID { get; set; }
        public string NumeroReceita { get; set; }
        public string NumeroReceitaExterno { get; set; }
        public string ProfissionalSistema { get; set; }
        public string CulturaDescricao { get; set; }
        public string Produtor { get; set; }
        public DateTime DataEmissao { get; set; }
        public string DataEmissaoFormatada => DataEmissao == DateTime.MinValue ? null : DataEmissao.ToShortDateString();
        public DateTime DataCadastro { get; set; }
        public ESituacaoReceituario SituacaoValorID { get; set; }
        public string NumeroArt { get; set; }
        public bool PermiteEdicao { get; protected set; }
        public bool PermiteExclusao { get; protected set; }
        public bool PermiteCancelamento { get; protected set; }
    }
}