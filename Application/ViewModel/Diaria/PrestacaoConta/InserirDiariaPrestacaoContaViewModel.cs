namespace Application.ViewModel.Diaria.PrestacaoConta
{
    using Base;
    using System;
    using System.Linq;
    using Commons.Util;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using System.Collections.Generic;
    public class InserirDiariaPrestacaoContaViewModel : BaseViewModel
    {
        public InserirDiariaPrestacaoContaViewModel() { }

        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string Beneficiario { get; set; }

        [Display(Name = "Relatório:"), AllowHtml]
        [Required(ErrorMessage = "Informe o relatório!")]
        public string RelatorioPrestacao { get; set; }

        [Display(Name = "Anexo (documentos relacionados a prestação de contas)")]

        public List<AnexoPrestacaoContaViewModel> AnexosPrestacao { get; set; } = new List<AnexoPrestacaoContaViewModel>();
        public List<DiariaPrestacaoContaItemViewModel> Itens { get; set; } = new List<DiariaPrestacaoContaItemViewModel>();


        public void InformarAnexoDaSessao(List<AnexoPrestacaoContaViewModel> anexos)
        {
            if (anexos == null || !anexos.Any()) return;

            AnexosPrestacao = anexos.Where(x => x.DiariaSolicitacaoRoteiroID == 0).ToList();
            Itens.ForEach(i => i.Anexos = anexos.Where(x => x.DiariaSolicitacaoRoteiroID == i.DiariaSolicitacaoRoteiroID).ToList());
        }

        public void AdicionarAnexo(AnexoPrestacaoContaViewModel anexo)
        {
            AnexosPrestacao.Add(anexo);
            AdicionarMensagem($"Anexo {anexo.NomeArquivo} adicionado com sucesso!", ETipoMensagem.SUCESSO);
        }

        public void RemoverAnexo(Guid arquivoID)
        {
            var anexo = AnexosPrestacao.FirstOrDefault(a => a.ArquivoID == arquivoID);
            if (anexo == null)
            {
                AdicionarQuebraDeRegra("Não foi possível remover o anexo!");
                return;
            }

            AnexosPrestacao.Remove(anexo);
            AdicionarMensagem($"Anexo {anexo.NomeArquivo} removido com sucesso!", ETipoMensagem.SUCESSO);
        }
    }
}
