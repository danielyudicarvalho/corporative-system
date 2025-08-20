namespace Application.ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam
{
    using Autenticacao.Usuario;
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class EnviarDisponibilidadeOrcamDiariaViewModel : BaseViewModel
    {
        public int DiariaSolicitacaoID { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }

        [Display(Name = "Tipo do Beneficiário:")]
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }

        [Display(Name = "Tipo da Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }

        [Display(Name = "Assinador:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioDeveAssinarID { get; set; }
        public List<UsuarioViewModel> Usuarios { get; set; } = new List<UsuarioViewModel>();

        [Display(Name = "Possui Disponibilidade?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? PossuiDisponibilidade { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoRejeicaoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Observação:"), AllowHtml]
        public string Observacao { get; set; }

        [Display(Name = "Anexos:")]
        public List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();

        public string StyleDivMotivo => PossuiDisponibilidade == EBoleano.SIM ? string.Empty : "style=display:none";

        public void AdicionarAnexo(NovoAnexoViewModel anexo)
        {
            Anexos.Add(anexo);
            AdicionarMensagem($"Anexo {anexo.NomeArquivo} adicionado com sucesso!", ETipoMensagem.SUCESSO);
        }

        public void RemoverAnexo(Guid arquivoID)
        {
            var anexo = Anexos.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null)
            {
                AdicionarQuebraDeRegra("Não foi possível remover o anexo!");
                return;
            }

            Anexos.Remove(anexo);
            AdicionarMensagem($"Anexo {anexo.NomeArquivo} removido com sucesso!", ETipoMensagem.SUCESSO);
        }
    }
}