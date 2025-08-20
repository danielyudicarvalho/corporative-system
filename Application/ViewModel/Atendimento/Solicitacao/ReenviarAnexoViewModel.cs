using System.ComponentModel.DataAnnotations;
using System.Linq;
using Domain.Logic.ConstantTypes.Atendimento;
using Domain.Logic.Entities.Cadastro;

namespace Application.ViewModel.Atendimento.Solicitacao
{
    public class ReenviarAnexoViewModel
    {
        [Required(ErrorMessage = "Selecione uma forma."), Display(Name = "Qual a forma de validação da documentação exigida?")]
        public ETipoEntregaDocumento? TipoEntregaDocumentoValorID { get; set; }

        [Required(ErrorMessage = "Selecione a inspetoria para apresentar a documentação."), Display(Name = "Inspetoria:")]
        public int? MunicipioID { get; set; }
        public IQueryable<Municipio> Municipios { get; set; }

        public Domain.Logic.Entities.Atendimento.Solicitacao Solicitacao { get; set; }
    }
}