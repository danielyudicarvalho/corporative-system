using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Art;
using Domain.Logic.ConstantTypes.Fiscalizacao;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ArtDefesaComunicadoFiscalizacaoViewModel
    {
        public ArtDefesaComunicadoFiscalizacaoViewModel()
        {
            Arts = new List<Domain.Logic.Entities.Art.Art>();
        }

        public int ComunicadoFiscalizacaoID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public string NumeroArtProfissional { get; set; }
        public ETipoResponsavelDefesaFiscalizacao? TipoRegistroDefesaComunicadoFiscalizacaoValorID { get; set; }
        public bool EhAdicionarArt => !TipoRegistroDefesaComunicadoFiscalizacaoValorID.HasValue || TipoRegistroDefesaComunicadoFiscalizacaoValorID == ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA;
        public ETipoArt? TipoArtValorID { get; set; }
        public bool EhProfissionalDoSistema => !TipoRegistroDefesaComunicadoFiscalizacaoValorID.HasValue
            || TipoRegistroDefesaComunicadoFiscalizacaoValorID == ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA;

        [Display(Name = "Número:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Numero { get; set; }

        public string CpfProfissional { get; set; }

        public List<Domain.Logic.Entities.Art.Art> Arts { get; set; }
    }
}