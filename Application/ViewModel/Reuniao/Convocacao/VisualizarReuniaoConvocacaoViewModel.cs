namespace Application.ViewModel.Reuniao.Convocacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarReuniaoConvocacaoViewModel : BaseViewModel
    {
        public int ReuniaoConvocacaoID { get; set; }
        public string Texto { get; set; }
        public DateTime? DataEnvio { get; set; }
        public string UsuarioEnvio { get; set; }
        public ESituacaoReuniaoConvocacao SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PodeEnviar { get; protected set; }
        public bool PodeAlterar { get; protected set; }

        public List<VisualizarReuniaoConvocadoViewModel> Convocados { get; set; } = new List<VisualizarReuniaoConvocadoViewModel>();
    }
}