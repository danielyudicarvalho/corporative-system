namespace Application.ViewModel.Atendimento.Solicitacao
{
    using PF;
    using Cadastro.Pessoa.Fisica.Visualizar;
    using Cadastro.Pessoa.Juridica.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    [Serializable]
    public class SolicitacaoViewModel
    {
        public SolicitacaoViewModel()
        {
            Solicitacoes = new List<SelectListItem>();
            Anexos = new List<ConferenciaViewModel>();
        }

        public string DescricaoTela => Solicitacao != null ? Solicitacao.Servico.Descricao : "Solicitação";
        public int ServicoID { get; set; }

        [Display(Name = "Solicitação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int SolicitacaoID { get; set; }
        public IEnumerable<SelectListItem> Solicitacoes { get; set; }

        [Display(Name = "Nº Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public int? SituacaoID { get; set; }

        [Display(Name = "Tipo Anexo:")]
        public int? TipoAnexoID { get; set; }

        public Solicitacao Solicitacao { get; set; }
        public VisualizarCarteiraProfissionalSistemaViewModel CarteiraProfissional { get; set; }
        public IEnumerable<SolicitacaoItem> Itens { get; set; }
        public IEnumerable<SolicitacaoSituacao> Situacoes { get; set; }
        public IEnumerable<SolicitacaoItemRegistro> Registros { get; set; }
        public IEnumerable<SolicitacaoItemArt> Arts { get; set; }
        public VisualizarPessoaFisicaViewModel SolicitantePF { get; set; }
        public VisualizarPessoaJuridicaViewModel SolicitantePJ { get; set; }
        public List<ConferenciaViewModel> Anexos { get; set; }
        public IEnumerable<SelectListItem> SituacoesAnexo
        {
            get
            {
                var s = new List<SelectListItem>
                {
                    new SelectListItem {Text = "Todos", Value = 0.ToString(), Selected = true},
                    new SelectListItem
                    {
                        Text = "Reprovados", Value = Convert.ToString((int) ESituacao.DOCUMENTO_NÃO_CONFERE)
                    },
                    new SelectListItem
                    {
                        Text = "Aprovados", Value = Convert.ToString((int) ESituacao.DOCUMENTO_CONFIRMADO)
                    },
                    new SelectListItem {Text = "Não Conferido", Value = Convert.ToString((int) ESituacao.ATIVO)}
                };
                return s;
            }
            set
            {
                SituacoesAnexo = value;
            }
        }
    }
}