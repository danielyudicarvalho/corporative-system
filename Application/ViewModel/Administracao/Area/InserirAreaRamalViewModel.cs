namespace Application.ViewModel.Administracao.Area
{
    using Base;
    using Commons.Util;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class InserirAreaRamalViewModel : BaseViewModel
    {
        public bool EhEdicaoArea { get; set; }

        [Display(Name = "Ramal:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Ramal { get; set; }

        public List<InserirAreaRamalViewModel> AdicionarRamal(List<InserirAreaRamalViewModel> ramais)
        {
            ramais.Add(this);
            AdicionarMensagem($"Ramal <strong>{Ramal}</strong> adicionado com sucesso!", ETipoMensagem.SUCESSO);
            return ramais;
        }

        public List<InserirAreaRamalViewModel> RemoverRamal(List<InserirAreaRamalViewModel> ramais)
        {
            if (ramais.All(r => r.Ramal != Ramal))
            {
                AdicionarQuebraDeRegra($"Não foi possível encontrar o ramal <strong>{Ramal}</strong>!");
                return ramais;
            }

            ramais.Remove(ramais.First(r => r.Ramal == Ramal));
            AdicionarMensagem($"Ramal <strong>{Ramal}</strong> removido com sucesso!", ETipoMensagem.SUCESSO);
            return ramais;
        }
    }
}