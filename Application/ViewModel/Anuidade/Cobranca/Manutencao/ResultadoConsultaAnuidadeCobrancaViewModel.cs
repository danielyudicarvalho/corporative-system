namespace Application.ViewModel.Anuidade.Cobranca.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using System.Collections.Generic;

    public class ResultadoConsultaAnuidadeCobrancaViewModel
    {
        public int AnuidadeCobrancaID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string RazaoSocial { get; set; }
        public ESituacaoAnuidadeCobranca SituacaoValorID { get; set; }
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        public ENovaAcaoAnuidadeCobranca? NovaAcaoValorID { get; set; }

        public List<int> Exercicios { get; set; } = new List<int>();
    }
}