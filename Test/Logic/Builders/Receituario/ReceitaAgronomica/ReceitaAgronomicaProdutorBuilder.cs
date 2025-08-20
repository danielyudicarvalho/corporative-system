using Domain.Logic.Entities.Receituario;

namespace Test.Logic.Builders.Receituario.ReceitaAgronomica
{
    internal class ReceitaAgronomicaProdutorBuilder
    {
        private string nome;
        private string propriedade;
        private string cpfCnpj;
        private string localizacao;
        private int municipioID;
        private string inscricaoEstadual;

        internal static ReceitaAgronomicaProdutorBuilder CriarUmaNovaReceitaAgronomicaProdutorBuilder()
        {
            return new ReceitaAgronomicaProdutorBuilder();
        }

        internal ReceitaAgronomicaProdutorBuilder ComNome(string nome)
        {
            this.nome = nome;
            return this;
        }

        internal ReceitaAgronomicaProdutorBuilder ComPropriedade(string propriedade)
        {
            this.propriedade = propriedade;
            return this;
        }

        internal ReceitaAgronomicaProdutorBuilder ComCpfCnpj(string cpfCnpj)
        {
            this.cpfCnpj = cpfCnpj;
            return this;
        }

        internal ReceitaAgronomicaProdutorBuilder ComLocalizacao(string localizacao)
        {
            this.localizacao = localizacao;
            return this;
        }


        internal ReceitaAgronomicaProdutorBuilder ComMunicipioID(int municipioID)
        {
            this.municipioID = municipioID;
            return this;
        }

        internal ReceitaAgronomicaProdutorBuilder ComInscricaoEstadual(string inscricaoEstadual)
        {
            this.inscricaoEstadual = inscricaoEstadual;
            return this;
        }


        internal ReceitaAgronomicaProdutor Criar()
        {
            return new ReceitaAgronomicaProdutor
            {
                Nome = nome,
                Propriedade = propriedade,
                CpfCnpj = cpfCnpj,
                Localizacao = localizacao,
                MunicipioID = municipioID,
                InscricaoEstadual = inscricaoEstadual
            };
        }
    }
}
