namespace Application.ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;

    public class Passo6DemonstrativoDespesaRoteiroViewModel
    {
        public int Numero { get; set; }
        public DateTime DataHoraInicio { get; set; }
        public DateTime DataHoraFim { get; set; }
        public string MunicipioOrigem { get; set; }
        public string MunicipioDestino { get; set; }
        public EMeioTransporte MeioTransporteValorID { get; set; }
        public bool Retorno { get; set; }
        public string Distancia { get; set; }

        public List<Passo6DemonstrativoDespesaRoteiroCalculoViewModel> Calculos { get; set; } = new List<Passo6DemonstrativoDespesaRoteiroCalculoViewModel>();

        public override string ToString()
        {
            return $"{Numero}º - {DataHoraInicio} - {MunicipioOrigem} / {DataHoraFim} - {MunicipioDestino} - <b>{MeioTransporteValorID.Descricao()}</b>{(!string.IsNullOrWhiteSpace(Distancia) ? $" - <b>{Distancia}</b>" : string.Empty)}{(Retorno ? " - <b>Retorno</b>" : string.Empty)}";
        }
    }
}