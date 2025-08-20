using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.Cadastro.Fase

{
    public class FaseExecucaoFiscalizacaoViewModel
    {
        public int FaseExecucaoFiscalizacaoID { get; set; }

        [StringLength(500, ErrorMessage = "Máximo 200 caracteres!"), Required(ErrorMessage = "Informe a descrição!"), Display(Name = "Descrição:")]
        public string Descricao { get; set; }
    }
}
