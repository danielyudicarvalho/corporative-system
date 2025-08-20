namespace Application.ViewModel.Diaria.Cotacao.Situacao
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class AlterarSituacaoCotacaoDiariaViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Protocolo:")]
        public string ProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EAlterarSituacaoCotacao? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }

        public IList<AlterarSituacaoCotacaoPassagemDiariaViewModel> PassagensAtivas { get; set; } = new List<AlterarSituacaoCotacaoPassagemDiariaViewModel>();

        public void AdicionarAnexos(List<NovoAnexoViewModel> anexos)
        {
            if (anexos == null) return;

            PassagensAtivas.Where(p => anexos.Any(a => p.DiariaCotacaoPassagemID == a.Identificador)).ToList().ForEach(p => p.AnexoPassagem = anexos.FirstOrDefault(a => a.Identificador == p.DiariaCotacaoPassagemID));
        }

        public bool ExibirMotivo()
        {
            return new[] { EAlterarSituacaoCotacao.AGUARDANDO_AUTORIZAÇÃO, EAlterarSituacaoCotacao.COTAÇÃO_ENCERRADA, EAlterarSituacaoCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA }.Contains(SituacaoValorID ?? 0);
        }

        public enum EAlterarSituacaoCotacao
        {
            RESERVAR_PASSAGEM = ESituacaoDiariaCotacao.RESERVAR_PASSAGEM,
            PASSAGEM_RESERVADA = ESituacaoDiariaCotacao.PASSAGEM_RESERVADA,
            PASSAGEM_EMITIDA = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA,
            AGUARDANDO_COTAÇÃO = ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO,
            AGUARDANDO_AUTORIZAÇÃO = ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO,
            COTAÇÃO_ENCERRADA = ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA,
            CORREÇÃO_DO_PEDIDO_DE_DIÁRIA = ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA
        }
    }
}