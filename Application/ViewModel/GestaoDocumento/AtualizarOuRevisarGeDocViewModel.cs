namespace Application.ViewModel.GestaoDocumento
{
    using Passo;
    using Passo.PalavraChave;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class AtualizarOuRevisarGeDocViewModel : Passo1DadosGeDocViewModel
    {
        public Guid SumarioAnexoOriginalArquivoID { get; set; }
        public Guid SumarioAnexoVisualizacaoArquivoID { get; set; }
        public bool SumarioAnexoVisualizacaoEhPdf { get; set; }

        [Display(Name = "Data da Próxima Revisão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataProximaRevisao { get; set; }

        [Display(Name = "Palavra Chave:")]
        public int? GeDocPalavraChaveID { get; set; }
        public List<SelectListItem> PalavrasChaves { get; set; } = new List<SelectListItem>();

        public List<AdicionarPalavraChaveGeDocViewModel> Palavras { get; set; } = new List<AdicionarPalavraChaveGeDocViewModel>();

        public void AdicionarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel)
        {
            if (Palavras.Any(palavra => palavra.GeDocPalavraChaveID == viewModel.GeDocPalavraChaveID))
            {
                AdicionarQuebraDeRegra($"A palavra chave {viewModel.Descricao} já foi adicionada!");
                return;
            }

            Palavras.Add(viewModel);
            AdicionarMensagemDeSucesso($"A palavra {viewModel.Descricao} foi adicionada com sucesso!");
        }

        public void RemoverPalavraChave(int geDocPalavraChaveID)
        {
            var palavra = Palavras.FirstOrDefault(p => p.GeDocPalavraChaveID == geDocPalavraChaveID);
            if (palavra == null)
            {
                AdicionarQuebraDeRegra("Não foi possível remover a palavra chave!");
                return;
            }

            Palavras.Remove(palavra);
            AdicionarMensagemDeSucesso($"A palavra {palavra.Descricao} foi removida com sucesso!");
        }
    }
}