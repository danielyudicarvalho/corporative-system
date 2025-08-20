namespace Application.ViewModel.Fiscalizacao.DefesaRecurso
{
    using Base;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Art;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ArtRrtDefesaRecursoViewModel : BaseViewModel
    {
        public int? ArtID { get; set; }
        public string CpfCnpj { get; set; }
        public string NumeroProtocolo { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public string NumeroArtProfissional { get; set; }
        public ETipoResponsavelDefesaFiscalizacao? TipoRegistroDefesaComunicadoFiscalizacaoValorID { get; set; }
        public bool EhAdicionarArt => !TipoRegistroDefesaComunicadoFiscalizacaoValorID.HasValue || TipoRegistroDefesaComunicadoFiscalizacaoValorID == ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA;
        public ETipoArt? TipoArtValorID { get; set; }
        public bool EhProfissionalDoSistema => !TipoRegistroDefesaComunicadoFiscalizacaoValorID.HasValue || TipoRegistroDefesaComunicadoFiscalizacaoValorID == ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA;
        public string CpfProfissional { get; set; }
        public string ModalLarga => EhProfissionalDoSistema ? "modal-lg" : string.Empty;

        [Display(Name = "Número:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Numero { get; set; }

        public Art Art { get; set; }

        public List<Art> Arts { get; set; } = new List<Art>();
    }
}