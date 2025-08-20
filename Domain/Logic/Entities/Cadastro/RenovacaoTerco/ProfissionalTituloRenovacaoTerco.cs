namespace Domain.Logic.Entities.Cadastro.RenovacaoTerco
{
    using Architecture;
    using PF.Profissional;
    using System;
    using System.Collections.Generic;

    public class ProfissionalTituloRenovacaoTerco : BaseEntity
    {
        public ProfissionalTituloRenovacaoTerco() { }

        public ProfissionalTituloRenovacaoTerco(int profissionalSistemaID, int tituloProfissionalID, int exercicio, DateTime dataPagamentoAnuidade)
        {
            ProfissionalSistemaID = profissionalSistemaID;
            TituloProfissionalID = tituloProfissionalID;
            Exercicio = exercicio;
            DataPagamentoAnuidade = dataPagamentoAnuidade;
        }

        public int ProfissionalTituloRenovacaoTercoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int TituloProfissionalID { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataPagamentoAnuidade { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }

        public virtual ICollection<CalendarioRenovacaoTerco> Calendarios { get; set; } = new List<CalendarioRenovacaoTerco>();
        public virtual ICollection<OpcaoProfissionalRenovacaoTerco> Opcoes { get; set; } = new List<OpcaoProfissionalRenovacaoTerco>();

        public override bool EstadoValido()
        {
            if (ProfissionalSistemaID == 0)
                AdicionarQuebraDeRegra("Informe o Profissional!");

            if (TituloProfissionalID == 0)
                AdicionarQuebraDeRegra("Informe o Título Profissional");

            if (Exercicio == 0)
                AdicionarQuebraDeRegra("Informe o Exercício");

            if (DataPagamentoAnuidade == new DateTime())
                AdicionarQuebraDeRegra("Informe a Data de Pagamento");

            return EhValido;
        }

        public override string ToString()
        {
            return $"{TituloProfissional?.ObterDescricaoTitulo(ProfissionalSistema?.TipoSexoID)}";
        }
    }
}