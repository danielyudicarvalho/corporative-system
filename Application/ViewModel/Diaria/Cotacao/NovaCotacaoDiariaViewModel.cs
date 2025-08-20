namespace Application.ViewModel.Diaria.Cotacao
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Solicitacao.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class NovaCotacaoDiariaViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Protocolo:")]
        public string ProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }

        [Display(Name = "Descrição:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public string Descricao { get; set; }

        [Display(Name = "Anexos:"), Required(ErrorMessage = "Campo obrigatório!")]
        public IList<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();

        public IList<VisualizarDiariaSolicitacaoRoteiroViewModel> RoteirosAtivos { get; set; } = new List<VisualizarDiariaSolicitacaoRoteiroViewModel>();
    }
}