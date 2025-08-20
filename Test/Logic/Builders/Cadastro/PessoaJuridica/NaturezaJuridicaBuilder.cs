using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Test.Logic.Builders.Cadastro.PessoaJuridica
{
    internal class NaturezaJuridicaBuilder
    {
        private int naturezaJuridicaID ;
        private string codigo ;
        private string nome ;
        private int grupoNaturezaValorID ;
        private readonly List<QualificacaoPJ> qualificacoes = new List<QualificacaoPJ>();

        internal static NaturezaJuridicaBuilder CriarUmaNovaNaturezaJuridicaBuilder()
        {
            return new NaturezaJuridicaBuilder();
        }

        internal NaturezaJuridicaBuilder ComNaturezaJuridicaID(int naturezaJuridicaID)
        {
            this.naturezaJuridicaID = naturezaJuridicaID;
            return this;
        }

        internal NaturezaJuridicaBuilder ComCodigo(string codigo)
        {
            this.codigo = codigo;
            return this;
        }
        internal NaturezaJuridicaBuilder ComNome(string nome)
        {
            this.nome = nome;
            return this;
        }
        internal NaturezaJuridicaBuilder ComGrupoNatureza(EGrupoNaturezaJuridica grupoNatureza)
        {
            grupoNaturezaValorID = (int)grupoNatureza;
            return this;
        }
        internal NaturezaJuridicaBuilder AdicionarQualificacaoPJ(QualificacaoPJ qualificacao)
        {
            qualificacoes.Add(qualificacao);
            return this;
        }
        internal NaturezaJuridica Criar()
        {
            return new NaturezaJuridica
            {
                NaturezaJuridicaID =  naturezaJuridicaID,
                Codigo = codigo,
                Nome = nome,
                GrupoNaturezaValorID = grupoNaturezaValorID,
                Qualificacoes = qualificacoes
            };
        }
    }
}
