namespace Domain.Logic.Entities.Receituario
{
    using System;
    using Commons.Util;
    using Architecture;
    using Cadastro;
    using Externa;

    [Serializable]
    public class ReceitaAgronomicaProdutor : BaseEntity
    {
        public ReceitaAgronomicaProdutor() { }

        public ReceitaAgronomicaProdutor(ReceitaAgroExterna receitaAgroExterna)
        {
            Nome = receitaAgroExterna.NomeProdutor;
            Propriedade = receitaAgroExterna.NomePropriedade;
            CpfCnpj = receitaAgroExterna.CpfCnpjProdutor;
            Localizacao = receitaAgroExterna.LocalizacaoPropriedadeRural;
            InscricaoEstadual = receitaAgroExterna.InscricaoEstadual;
        }

        public int ReceitaAgronomicaID { get; set; }
        public string Nome { get; set; }
        public string Propriedade { get; set; }
        public string CpfCnpj { get; set; }
        public string Localizacao { get; set; }
        public int MunicipioID { get; set; }
        public string InscricaoEstadual { get; set; }

        public virtual ReceitaAgronomica ReceitaAgronomica { get; set; }
        public virtual Municipio Municipio { get; set; }


        internal void Editar(ReceitaAgronomicaProdutor produtor)
        {
            Nome = produtor.Nome;
            Propriedade = produtor.Propriedade;
            CpfCnpj = produtor.CpfCnpj;
            Localizacao = produtor.Localizacao;
            MunicipioID = produtor.MunicipioID;
            InscricaoEstadual = produtor.InscricaoEstadual;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("Informe o CPF/CNPJ.");
            else if (!CpfCnpj.ValidarCpfCnpj())
                AdicionarQuebraDeRegra("CPF/CNPJ inválido.");

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o nome do Produtor.");

            if (string.IsNullOrEmpty(Propriedade))
                AdicionarQuebraDeRegra("Informe o nome da propriedade.");

            if (string.IsNullOrEmpty(Localizacao))
                AdicionarQuebraDeRegra("Informe a localização.");

            if (MunicipioID == 0)
                AdicionarQuebraDeRegra("Informe o município.");

            if (!string.IsNullOrEmpty(InscricaoEstadual) && !InscricaoEstadual.ValidarIE("MS"))
                AdicionarQuebraDeRegra("Inscrição Estadual inválida.");

            return EhValido;
        }

        public override string ToString()
        {
            return $"{CpfCnpj.FormatarIeCpfCnpj()} - {Nome}";
        }
    }
}