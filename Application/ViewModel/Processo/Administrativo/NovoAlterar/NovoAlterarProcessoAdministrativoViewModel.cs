namespace Application.ViewModel.Processo.Administrativo.NovoAlterar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Administracao.Servico;
    using Base;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Administracao;

    public class NovoAlterarProcessoAdministrativoViewModel : BaseViewModel
    {
        public NovoAlterarProcessoAdministrativoViewModel()
        {
            Interessados = new List<NovoProcessoAdmInteressadoViewModel>();
            AreasDeOrigem = new List<SelectListItem>();
            AreasInteressadas = new List<AreaViewModel>();
            Servicos = new List<ServicoViewModel>();
        }

        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Área de Origem:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? AreaOrigemID { get; set; }
        public List<SelectListItem> AreasDeOrigem { get; set; }

        [Display(Name = "Serviço:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? ServicoID { get; set; }
        public List<ServicoViewModel> Servicos { get; set; }

        [Display(Name = "Nível de Acesso:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ENivelAcessoProcessoAdministrativo? NivelAcessoValorID { get; set; }

        [Display(Name = "Natureza do Processo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ENaturezaProcessoAdministrativo? NaturezaProcessoAdministrativo { get; set; }

        [Display(Name = "Número do Protocolo:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Data da Geração do Protocolo:")]
        public DateTime? DataGeracaoProtocolo { get; set; }

        [Display(Name = "Área Interessada:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? AreaInteressadaID { get; set; }
        public List<AreaViewModel> AreasInteressadas { get; set; }

        [Display(Name = "Assunto:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Assunto { get; set; }

        public List<NovoProcessoAdmInteressadoViewModel> Interessados { get; set; }
    }
}