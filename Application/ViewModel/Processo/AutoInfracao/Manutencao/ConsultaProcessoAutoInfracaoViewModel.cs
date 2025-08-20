namespace Application.ViewModel.Processo.AutoInfracao.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaProcessoAutoInfracaoViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Dt Inicial Recebimento:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Dt Final Recebimento:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Nível Instância:")]
        public ENivelInstanciaProcesso? NivelInstancia { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoInstanciaID { get; set; }

        [Display(Name = "CPF/CNPJ Autuado:")]
        public string CpfCnpjAutuado { get; set; }

        [Display(Name = "Nome Autuado:")]
        public string NomeAutuado { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAutoInfracao? SituacaoProcesso { get; set; }

        [Display(Name = "Situação Processo Adm:")]
        public ESituacaoProcessoAdministrativo? SituacaoProcessoAdm { get; set; }

        [Display(Name = "Motivo Processo Adm:")]
        public int? ProcessoMotivoID { get; set; }
        public IList<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();


        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem? SituacaoPostagem { get; set; }

        [Display(Name = "Infração/Penalidade:")]
        public int? IrregularidadeFiscalizadaID { get; set; }
        public List<SelectListItem> Irregularidades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Ação:")]
        public EFiltroAcaoProcessoAutoInfracao? AcaoValorID { get; set; }

        [Display(Name = "Relator:")]
        public int? RelatorPessoaID { get; set; }
        public List<SelectListItem> Relatores { get; set; } = new List<SelectListItem>();

        [Display(Name = "Aguardando Relato De:")]
        public int? DistribuidoParaPessoaID { get; set; }

        [Display(Name = "Bloquear Certidão?")]
        public EBoleano? BloquearEmissaoDeCertidao { get; set; }

        [Display(Name = "Tipo do Processo:")]
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }

        [Display(Name = "Usuário Deve Assinar Documento:")]
        public int? UsuarioDeveAssinarID { get; set; }
        public List<SelectListItem> UsuariosAssinadores { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo do Documento:")]
        public ETipoDocumentoProcessoAutoInfracao? TipoDocumentoProcessoAutoInfracao { get; set; }

        [Display(Name = "Assinador Do Documento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AssinadorDocumentoID { get; set; }

        [Display(Name = "Assinou Documento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? AssinouDocumento { get; set; }
        public List<ResultadoConsultaProcessoAutoInfracaoViewModel> ProcessosAutoInfracao { get; set; } = new List<ResultadoConsultaProcessoAutoInfracaoViewModel>();

        [Display(Name = "Possui Instrução Técnica Realizada?")]
        public EBoleano? PossuiInstrucaoTecnica { get; set; }

        [Display(Name = "Diligenciado Por:")]
        public int? AnalistaRelatorDiligenciaImpedimentoPessoaID { get; set; }

        [Display(Name = "Diligenciado Pela:")]
        public ETipoDiligenciaImpedimentoProcessoAutoInfracao? TipoDiligenciaImpedimentoValorID { get; set; }


        [Display(Name = "Possui vínculo de postagem?")]
        public EBoleano? PossuiVinculoDePostagem { get; set; }




    }

    public enum ETipoDocumentoProcessoAutoInfracao
    {
        Decisão = 1,
        Ofício = 2,
        Instrução_Técnica = 3
    }
}