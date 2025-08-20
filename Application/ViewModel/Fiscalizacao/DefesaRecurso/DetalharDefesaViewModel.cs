using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.DefesaRecurso
{
    public class DetalharDefesaViewModel
    {
        public DefesaComunicadoFiscalizacao DefesaComunicadoFiscalizacao { get; set; }
        public DefesaAutoInfracao DefesaAutoInfracao { get; set; }

        public bool DefesaAnalise { get; set; }
        public UsuarioLogado UsuarioLogado { get; set; }
    }
}