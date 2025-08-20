namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDiariaSolicitacaoRoteiroViewModel
    {
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int Numero { get; set; }
        public DateTime? DataPrevisaoVoo { get; set; }
        public DateTime DataHoraInicio { get; set; }
        public int MunicipioOrigemID { get; set; }
        public DateTime DataHoraFim { get; set; }
        public int MunicipioDestinoID { get; set; }
        public bool ComDeslocamentoTerrestre { get; set; }
        public int? DiariaDeslocamentoTerrestreID { get; set; }

        [Display(Name = "Meio de Transporte:")]
        public EMeioTransporte MeioTransporteValorID { get; set; }
        public string Justificativa { get; set; }

        [Display(Name = "Auxílio Traslado?")]
        public bool AuxilioTraslado { get; set; }

        [Display(Name = "Retorno?")]
        public bool Retorno { get; set; }
        public ESituacaoDiariaSolicitacaoRoteiro SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Origem:")]
        public string MunicipioOrigem { get; set; }

        [Display(Name = "Destino:")]
        public string MunicipioDestino { get; set; }

        [Display(Name = "Deslocamento:")]
        public string DeslocamentoTerrestre { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public IList<VisualizarDiariaSolicitacaoRoteiroCalculoViewModel> CalculosAtivos = new List<VisualizarDiariaSolicitacaoRoteiroCalculoViewModel>();

        public override string ToString()
        {
            return $"{Numero}º - {DataHoraInicio} - {MunicipioOrigem} / {DataHoraFim} - {MunicipioDestino} - <b>{MeioTransporteValorID.Descricao()}</b>{(Retorno ? " - <b>Retorno</b>" : string.Empty)}";
        }
    }
}