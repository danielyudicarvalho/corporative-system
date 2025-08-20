namespace Application.ViewModel.Art.ObraServico
{
    using Base;
    using Domain.Logic.ConstantTypes.Art;
    using Emissao.AtividadeTecnica;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class ArtObraServicoComplementarSubstituicaoViewModel : BaseViewModel
    {
        public int ArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public CabecalhoArtViewModel CabecalhoArt { get; set; }

        [Display(Name = "Número Art a ser Complementada:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroArtPai { get; set; }

        [Display(Name = "Celebrado em:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataCelebracaoContrato { get; set; }

        [Display(Name = "Número do Contrato:"), StringLength(15, ErrorMessage = "Máximo 15 caracteres!")]
        public string NumeroContrato { get; set; }

        [Display(Name = "Custo da Obra/Valor do Contrato:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CustoObraValorContrato { get; set; }

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Previsão de Término:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? PrevisaoTermino { get; set; }

        [Display(Name = "Observação Complementar:"), StringLength(110, ErrorMessage = "Máximo 110 caracteres!")]
        public string Observacao { get; set; }

        public NovaAtividadeTecnicaArtViewModel NovaAtividadeTecnicaArt { get; set; } = new NovaAtividadeTecnicaArtViewModel();
    }
}