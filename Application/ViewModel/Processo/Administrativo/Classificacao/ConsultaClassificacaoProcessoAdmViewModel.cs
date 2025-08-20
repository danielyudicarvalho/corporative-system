using System.Collections.Generic;

namespace Application.ViewModel.Processo.Administrativo.Classificacao
{
    public class ConsultaClassificacaoProcessoAdmViewModel
    {
        public ConsultaClassificacaoProcessoAdmViewModel()
        {
            Classificacoes = new List<ClassificacaoProcessoAdmViewModel>();
        }
        public int ProcessoAdministrativoID { get; set; }
        public int ServicoID { get; set; }
        public List<ClassificacaoProcessoAdmViewModel> Classificacoes { get; set; }
    }
}
