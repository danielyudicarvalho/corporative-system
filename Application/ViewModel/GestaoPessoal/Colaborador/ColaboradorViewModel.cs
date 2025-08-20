namespace Application.ViewModel.GestaoPessoal.Colaborador
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.GestaoPessoal;
    using System;

    public class ColaboradorViewModel
    {
        public int ColaboradorID { get; set; }
        public int PessoaFisicaID { get; set; }
        public int Matricula { get; set; }
        public ETipoConselho? TipoConselhoValorID { get; set; }
        public string NumeroConselho { get; set; }
        public int? ColaboradorEnquadramentoFuncionalID { get; set; }
        public bool Efetivo { get; set; }
        public DateTime? DataValidade { get; set; }
        public ESituacaoColaborador SituacaoValorID { get; set; }
        public string NomePessoaFisica { get; set; }
        public string CpfPessoaFisica { get; set; }
        public string NomeCargoEnquadramentoFuncional { get; set; }

        public string CpfNomePessoaFisica => $"{CpfPessoaFisica.FormatarCPF()} - {NomePessoaFisica}";
    }
}