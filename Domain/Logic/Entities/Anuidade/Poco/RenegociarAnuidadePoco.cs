namespace Domain.Logic.Entities.Anuidade.Poco
{
    using Architecture;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    public class RenegociarAnuidadePoco : BaseEntity
    {
        public RenegociarAnuidadePoco() { }

        public RenegociarAnuidadePoco(ProfissionalSistema profissionalSistema, int exercicio)
        {
            PessoaID = profissionalSistema?.PessoaID ?? 0;
            Exercicio = exercicio;
            ProfissionalSistema = profissionalSistema;
        }

        public RenegociarAnuidadePoco(EmpresaSistema empresaSistema, int exercicio)
        {
            PessoaID = empresaSistema?.PessoaID ?? 0;
            Exercicio = exercicio;
            EmpresaSistema = empresaSistema;
        }

        public int PessoaID { get; set; }
        public int Exercicio { get; set; }
        public int? QuantidadeDeParcelas { get; set; }
        public decimal ValorMinimoParcela { get; set; }
        public ProfissionalSistema ProfissionalSistema { get; set; }
        public EmpresaSistema EmpresaSistema { get; set; }
        public List<Divida> Dividas { get; set; } = new List<Divida>();
        public Dictionary<int, Dictionary<int, List<ParcelaAnuidadePoco>>> Parcelas { get; set; } = new Dictionary<int, Dictionary<int, List<ParcelaAnuidadePoco>>>();
        public override bool EstadoValido()
        {
            if (PessoaID == 0)
                AdicionarQuebraDeRegra("Informe o profissional ou empresa!");

            if (Exercicio <= 0)
                AdicionarQuebraDeRegra("Informe o exercício!");

            if (!QuantidadeDeParcelas.HasValue || QuantidadeDeParcelas.Value == 0)
                AdicionarQuebraDeRegra("Informe a quantidade de parcelas!");

            return EhValido;
        }
    }
}