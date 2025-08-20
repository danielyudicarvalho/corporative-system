using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Application.ViewModel.Administracao.Notificacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Linq;
    public class ConsultaNotificacaoViewModel : BaseViewModel
    {
        public int UsuarioID { get; set; }
        public int NotificacaoID { get; set; }

        [Display(Name = "Título:")] public string Titulo { get; set; }

        [Display(Name = "Mensagem:")] public string Mensagem { get; set; }
        public IEnumerable<VisualizarNotificacaoViewModel> ListaNotificacoes { get; set; } = new List<VisualizarNotificacaoViewModel>();
        public ETipoPublicacao TipoPublicacao { get; set; }

        public bool PossuiNotificacaoNaoLida => ListaNotificacoes.Any() &&
                                                !ListaNotificacoes.Any(x =>
                                                    x.NotificacoesLidas.Any(l => l.UsuarioID == UsuarioID));

    }
}