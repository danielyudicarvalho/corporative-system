namespace Application.ViewModel.Processo.Administrativo.Manutencao
{
    using System;
    using Administracao;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaProcessoAdministrativoViewModel : BaseViewModel
    {
        public ConsultaProcessoAdministrativoViewModel()
        {
            Processos = new List<ResultadoConsultaProcessoAdministrativoViewModel>();
            UsuariosAtribuicao = new List<SelectListItem>();
            AreasOrigem = new List<SelectListItem>();
            AreasAtuais = new List<SelectListItem>();
            AreasInteressadas = new List<SelectListItem>();
        }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Natureza:")]
        public ENaturezaProcessoAdministrativo? NaturezaProcesso { get; set; }

        [Display(Name = "Nível Acesso:")]
        public ENivelAcessoProcessoAdministrativo? NivelAcessoValorID { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }

        [Display(Name = "Área Origem:")]
        public int? AreaOrigemID { get; set; }
        public List<SelectListItem> AreasOrigem { get; set; }

        [Display(Name = "Área Interessada:")]
        public int? AreaInteressadaID { get; set; }
        public List<SelectListItem> AreasInteressadas { get; set; }

        [Display(Name = "Área Atual:")]
        public int? AreaAtualID { get; set; }
        public List<SelectListItem> AreasAtuais { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAdministrativo? SituacaoProcesso { get; set; }

        [Display(Name = "Atribuído ao Usuário:")]
        public int? UsuarioAtribuicaoID { get; set; }
        public List<SelectListItem> UsuariosAtribuicao { get; set; }

        [Display(Name = "Assunto:")]
        public string Assunto { get; set; }

        [Display(Name = "Classificação:")]
        public int? ClassificacaoProcessoAdmID { get; set; }

        [Display(Name = "Aguardando recebimento?")]
        public EBoleano? AguardandoRecebimento { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFim { get; set; }

        public IEnumerable<ResultadoConsultaProcessoAdministrativoViewModel> Processos { get; set; }

        public void ConfirgurarIndexInteressado(UsuarioLogado usuarioLogado)
        {
            CpfCnpjInteressado = usuarioLogado.EhEmpresaSistema ? usuarioLogado.CNPJ : usuarioLogado.CPF;
        }
    }
}