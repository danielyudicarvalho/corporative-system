namespace Application.ViewModel.Processo.AutoInfracao
{
    using System.Collections.Generic;

    public class AtualizarProcessoAIViewModel
    {
        public AtualizarProcessoAIViewModel()
        {
            Mensagens = new List<string>();
        }

        public List<string> Mensagens { get; set; }
    }
}