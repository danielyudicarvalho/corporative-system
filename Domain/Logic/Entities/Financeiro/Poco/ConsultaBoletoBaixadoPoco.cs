namespace Domain.Logic.Entities.Financeiro.Poco
{
    using System;
    using System.Collections.Generic;
    using Architecture;
    using System.Linq;
    using Commons.Util;
    using static System.DateTime;

    public class ConsultaBoletoBaixadoPoco : BaseEntity
    {
        public ConsultaBoletoBaixadoPoco()
        {
            TiposDeCriterioCobranca = new List<int>();
        }

        public List<int> TiposDeCriterioCobranca { get; set; }
        public DateTime PeriodoBaixaInicial { get; set; }
        public DateTime PeriodoBaixaFinal { get; set; }
        public override bool EstadoValido()
        {
            if (!TiposDeCriterioCobranca.Any())
            {
                EhValido = false;
                AdicionarMensagem("Obrigatório informar ao menos um tipo de critério de cobrança!", ETipoMensagem.INFORMATIVO);
            }

            if (PeriodoBaixaInicial == MinValue || PeriodoBaixaFinal == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Obrigatório informar o período!", ETipoMensagem.INFORMATIVO);
            }

            return EhValido;
        }
    }
}