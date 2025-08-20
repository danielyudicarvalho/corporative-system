using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Test.Logic.Builders.Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea
{
    internal class SolicitacaoBaixaAnuidadeAnoBuilder
    {
        private int SolicitacaoBaixaAnuidadeAnoID { get; set; }
        private int SolicitacaoBaixaAnuidadeID { get; set; }
        private int Ano { get; set; }

        internal static SolicitacaoBaixaAnuidadeAnoBuilder CriarUmaNovaSolicitacaoBaixaAnuidadeAno()
        {
            return new SolicitacaoBaixaAnuidadeAnoBuilder();
        }

        internal SolicitacaoBaixaAnuidadeAnoBuilder ComSolicitacaoBaixaAnuidadeAnoID(int solicitacaoBaixaAnuidadeAnoID)
        {
            SolicitacaoBaixaAnuidadeAnoID = solicitacaoBaixaAnuidadeAnoID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeAnoBuilder ComSolicitacaoBaixaAnuidadeID(int solicitacaoBaixaAnuidadeID)
        {
            SolicitacaoBaixaAnuidadeID = solicitacaoBaixaAnuidadeID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeAnoBuilder ComAno(int ano)
        {
            Ano = ano;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeAno Criar()
        {
            return new SolicitacaoBaixaAnuidadeAno
            {
                SolicitacaoBaixaAnuidadeAnoID = SolicitacaoBaixaAnuidadeAnoID,
                Ano = Ano,
                SolicitacaoBaixaAnuidadeID = SolicitacaoBaixaAnuidadeID
            };
        }
    }
}