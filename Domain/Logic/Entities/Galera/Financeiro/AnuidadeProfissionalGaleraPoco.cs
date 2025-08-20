using System;

namespace Domain.Logic.Entities.Galera.Financeiro
{
    public class AnuidadeProfissionalGaleraPoco
    {

        public int Sequencial { get; set; }
        public int Codigo { get; set; }
        public int ExercicioAnuidade { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string NumeroRecibo { get; set; }
        public decimal? ValorPago { get; set; }
        public string TipoSituacao { get; set; }
        public string Observacao { get; set; }
        public string NumeroRegistroProfissional { get; set; }

        public virtual ProfissionalSistemaLegado Profissional { get; set; }
    }
}
