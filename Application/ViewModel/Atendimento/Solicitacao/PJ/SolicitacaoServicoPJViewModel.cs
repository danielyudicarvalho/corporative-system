using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes.Atendimento;
using Domain.Logic.Entities.Atendimento;
using Domain.Logic.Entities.Cadastro;

namespace Application.ViewModel.Atendimento.Solicitacao.PJ
{
    [Serializable]
    public class SolicitacaoServicoPJViewModel
    {
        public SolicitacaoServicoPJViewModel()
        {
            ServicosPJ = new List<SelectListItem>();
        }

        public int SolicitacaoID { get; set; }
        public bool EhFuncionarioCrea { get; set; }

        [Display(Name = "CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Cnpj { get; set; }
        public int PessoaID { get; set; }

        [Display(Name = "Serviço:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? ServicoID { get; set; }
        public IEnumerable<SelectListItem> ServicosPJ { get; set; }

        [Display(Name = "Número de Empregados:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? NumeroEmpregados { get; set; }

        [Display(Name = "Qual a forma de validação da documentação exigida ?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoEntregaDocumento? TipoEntregaDocumentoValorID { get; set; }

        [Display(Name = "Unidade:"), Required(ErrorMessage = "Selecione a unidade para apresentar a documentação.")]
        public int? MunicipioID { get; set; }
        public IQueryable<Municipio> Municipios { get; set; }

        [Display(Name = "Motivo:"), StringLength(256, ErrorMessage = "O motivo deve conter no máximo 256 caracteres."), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Motivo { get; set; }

        [Display(Name = "Deseja vincular os Responsáveis Técnicos para está solicitação?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool VincularResponsaveisSolicitacao { get; set; }

        public bool ConversaoVistoParaRegistro { get; set; }
        public SolicitantePJViewModel Solicitante { get; set; }
        public Domain.Logic.Entities.Atendimento.Solicitacao Solicitacao { get; set; }

        public List<SolicitacaoItemArt> Arts { get; set; } = new List<SolicitacaoItemArt>();

        [Required(ErrorMessage = "Fazer a Declaração de Autenticidade de Documentos Anexos."), Display(Name = "Declaro e Confirmo:")]
        public bool DeclaracaoObrigatoria { get; set; }

        [Required(ErrorMessage = "Confirmar a Declaração com Senha."), Display(Name = "Confirmar a Declaração com Senha:")]
        public string Senha { get; set; }

        public int? MensagemPadraoID { get; set; }

        public string MensagemPadrao { get; set; }

        public int? UsuarioDeclaracaoID { get; set; }
    }
}