namespace Application.ViewModel.Diaria.DeslocamentoTerrestre.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDiariaDeslocamentoTerrestreViewModel : BaseViewModel
    {
        public int DiariaDeslocamentoTerrestreID { get; set; }
        public bool PodeSerCancelado { get; protected set; }
        public bool PodeSerAtivado { get; protected set; }

        [Display(Name = "Município Origem:")]
        public string MunicipioOrigem { get; set; }

        [Display(Name = "Município Destino:")]
        public string MunicipioDestino { get; set; }

        [Display(Name = "Quilometragem:")]
        public int Quilometro { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaDeslocamentoTerrestre SituacaoValorID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }
    }
}