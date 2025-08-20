using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Cadastro.PF;
using Domain.Logic.Entities.Fiscalizacao.Denuncia;

namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    public class DistribuirDenunciaFiscalizacaoViewModel
    {
        public DistribuirDenunciaFiscalizacaoViewModel()
        {
            Fiscais = new List<PessoaFisica>();
        }

        public int DenunciaFiscalizacaoID { get; set; }

        [Display(Name = "Fiscal:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? FiscalPessoaID { get; set; }
        public IEnumerable<PessoaFisica> Fiscais { get; set; }

        public DenunciaFiscalizacao Denuncia { get; set; }
    }
}