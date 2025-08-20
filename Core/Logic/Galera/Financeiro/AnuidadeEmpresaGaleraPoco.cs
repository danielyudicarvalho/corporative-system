using System;

namespace Core.Logic.Galera.Financeiro
{
    public class AnuidadeEmpresaGaleraPoco
    {
        public int Sequencial { get; set; }
        public int Codigo { get; set; }
        public int ExercicioAnuidade { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string NumeroRecibo { get; set; }
        public decimal? ValorPago { get; set; }
        public string TipoSituacao { get; set; }
        public string Observacao { get; set; }
        public string NumeroRegistroEmpresa { get; set; }

        public virtual EmpresaGaleraPoco Empresa { get; set; }
    }
}
