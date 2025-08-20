using System.Collections.Generic;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    public class DocumentosProcesso
    {
        public DocumentosProcesso()
        {
            AnexosProcesso = new List<Anexo>();
            AnexosSolicitacao = new List<Anexo>();
        }

        public List<Anexo> AnexosSolicitacao { get; set; }
        public List<Anexo> AnexosProcesso { get; set; }
    }
}