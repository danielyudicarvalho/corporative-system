namespace Core.Logic.Cadastro
{
    public class AtividadeEconomicaPessoaJuridica
    {
        public AtividadeEconomicaPessoaJuridica()
        {
        }

        public int AtividadeEconomicaPessoaJuridicaID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public int CnaeID { get; set; }

        private string cnaeNome { get; set; }
        public string CnaeNome
        {
            get
            {
                if (Cnae != null)                                    
                    cnaeNome = string.Format("{0} - {1}", Cnae.Classe, Cnae.Denominacao);
                
                return cnaeNome;
            }
            set
            {
                cnaeNome = value;
            }
        }

        public bool AtividadePrimaria { get; set; }

        public virtual PessoaJuridica Pessoa { get; set; }
        public virtual Cnae Cnae { get; set; }
    }
}