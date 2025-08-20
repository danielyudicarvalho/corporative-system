namespace Application.ViewModel.Ouvidoria.Manifesto.Manutencao
{
    using Administracao.Servico;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaManifestoViewModel : BaseViewModel
    {
        [Display(Name = "N° do Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Data Inicial:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Anônima?")]
        public EBoleano? Anonima { get; set; }

        [Display(Name = "Sigilosa?")]
        public EBoleano? Sigilosa { get; set; }

        [Display(Name = "Origem:")]
        public EOrigemManifesto? OrigemManifestoValorID { get; set; }

        [Display(Name = "Assunto:")]
        public int? AssuntoID { get; set; }
        public List<ServicoViewModel> Assuntos { get; set; } = new List<ServicoViewModel>();

        [Display(Name = "Situação:")]
        public ESituacaoManifesto? SituacaoValorID { get; set; }

        public List<ResultadoConsultaManifestoViewModel> Manifestos { get; set; } = new List<ResultadoConsultaManifestoViewModel>();
    }
}