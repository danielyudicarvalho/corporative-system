namespace Application.ViewModel.Autenticacao.Perfil
{
    using Base;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;

    public class AssociarPerfilMetodoViewModel : BaseViewModel
    {
        public int PerfilID { get; set; }
        public string Nome { get; set; }
        public int Index { get; set; }

        public List<PerfilMetodoPermitidoViewModel> MetodosPermitidos { get; set; } = new List<PerfilMetodoPermitidoViewModel>();
        public List<int> ModulosAcessoRapidoPermitidos { get; set; } = new List<int>();

        public List<Metodo> MetodosAtivos { get; set; } = new List<Metodo>();
        public List<PerfilMetodo> MetodosAtivosJaAssociados { get; set; } = new List<PerfilMetodo>();
        public List<Modulo> ModulosAcessoRapidoJaAssociados { get; set; } = new List<Modulo>();
    }
}