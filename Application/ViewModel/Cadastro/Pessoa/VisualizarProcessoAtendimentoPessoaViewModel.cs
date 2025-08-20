namespace Application.ViewModel.Cadastro.Pessoa
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarProcessoAtendimentoPessoaViewModel
    {
        public int ProcessoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string DescricaoServico { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoProcessoAtendimento SituacaoValorID { get; set; }
    }
}