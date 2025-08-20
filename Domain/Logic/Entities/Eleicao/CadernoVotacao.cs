namespace Domain.Logic.Entities.Eleicao
{
    using System;
    using Architecture;
    using Domain.Logic.ConstantTypes.Eleicao;
    using Cadastro.PF.Profissional;
    public class CadernoVotacao : BaseEntity
    {
        public int CadernoVotacaoID { get; set; }

        public string MunicipioEndereco { get; set; }
        public string MunicipioVotacao { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public string Cpf { get; set; }
        public string NumeroRegistro { get; set; }
        public string Rnp { get; set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Inspetoria { get; set; }
        public string Urna { get; set; }
        public int Ano { get; set; }
        public ETipodoProcessoEleitoral TipoVotacaoValorID { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
