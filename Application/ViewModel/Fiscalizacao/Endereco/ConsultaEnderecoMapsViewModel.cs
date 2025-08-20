namespace Application.ViewModel.Fiscalizacao.Endereco
{
    using Base;
    using Domain.Logic.ConstantTypes.Administracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaEnderecoMapsViewModel : BaseViewModel
    {
        public ConsultaEnderecoMapsViewModel()
        {
            Municipios = new List<SelectListItem>();
            Locais = new List<SelectListItem>();
            Enderecos = new List<VisualizarEnderecoFiscalizacaoViewModel>();
        }

        [Display(Name = "Verificação de segurança:"), Required(ErrorMessage = "Informe o número da figura acima!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Início da Visita:"), Required(ErrorMessage = "Informe o Início da Visita!")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Término da Visita:"), Required(ErrorMessage = "Informe o Término da Visita!")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }
        public IEnumerable<SelectListItem> Municipios { get; set; }

        [Display(Name = "Tipo Local:")]
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }

        [Display(Name = "Câmara:")]
        public EAreaInstancia? AreaID { get; set; }

        public IEnumerable<SelectListItem> Locais { get; set; }
        public IEnumerable<VisualizarEnderecoFiscalizacaoViewModel> Enderecos { get; set; }
    }
}