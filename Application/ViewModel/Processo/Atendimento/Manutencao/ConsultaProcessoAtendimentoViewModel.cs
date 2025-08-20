namespace Application.ViewModel.Processo.Atendimento.Manutencao
{
    using Administracao.Servico;
    using Application.ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaProcessoAtendimentoViewModel : BaseViewModel
    {
        public string MetodoConsulta { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome do Solicitante:")]
        public string NomeSolicitante { get; set; }

        [Display(Name = "Número do Protocolo/Processo:")]
        public string NumeroProtocoloProcesso { get; set; }

        [Display(Name = "Serviço Solicitado:")]
        public int? ServicoID { get; set; }
        public IEnumerable<ServicoViewModel> Servicos { get; set; } = new List<ServicoViewModel>();

        [Display(Name = "Com Registro de Atestado?")]
        public EBoleano? ComRegistroAtestado { get; set; }

        [Display(Name = "A solicitação pertence ao SECAI?")]
        public EBoleano? EhSecai { get; set; }

        [Display(Name = "Câmara Atual:")]
        public EAreaInstancia? CamaraIDAtual { get; set; }

        [Display(Name = "Participante Atual:")]
        public int? PessoaIDUltimoRelato { get; set; }

        [Display(Name = "Situação Relato Atual:")]
        public ESituacaoHistoricoRelatoConsulta? SituacaoHistoricoRelatoValorIDUltimoRelato { get; set; }

        [Display(Name = "Área Diligência:")]
        public int? AreaDiligenciaID { get; set; }
        public IEnumerable<AreaDiligenciaViewModel> AreasDiligencia { get; set; } = new List<AreaDiligenciaViewModel>();

        [Display(Name = "Situação Processo:")]
        public ESituacaoProcessoConsulta? SituacaoValorID { get; set; }


        [Display(Name = "Conselheiro Validador:")]
        public int? ProfissionalSistemaConselheiroValidadorID { get; set; }
        public List<SelectListItem> ConselheirosValidadores { get; set; } = new List<SelectListItem>();


        public List<ResultadoConsultaProcessoAtendimentoViewModel> Processos { get; set; } = new List<ResultadoConsultaProcessoAtendimentoViewModel>();
    }
}