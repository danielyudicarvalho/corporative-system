namespace Application.ViewModel.Cadastro.Arquivo.Documento
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class MetadadoViewModel : BaseViewModel
    {
        public int MetadadoID { get; set; }
        public int DocumentoID { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Informe a descrição!"), StringLength(250, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres.")]
        public string Descricao { get; set; }

        [Display(Name = "Tipo Metadado:"), Required(ErrorMessage = "Informe o tipo do metadado!")]
        public ETipoMetadado? TipoMetaDadoValorID { get; set; }

        [Display(Name = "É Obrigatório?")]
        public bool EhObrigatorio { get; set; }

        public List<MetadadoViewModel> Adicionar(List<MetadadoViewModel> metadados)
        {
            if (metadados.Any(x => x.Descricao == Descricao && x.TipoMetaDadoValorID == TipoMetaDadoValorID))
                AdicionarQuebraDeRegra($"Metadados {Descricao} já foi adicionado no documento!");
            else
            {
                metadados.Add(this);
                AdicionarMensagemDeSucesso("Metadado adicionado com sucesso!");
            }

            return metadados;
        }

        public List<MetadadoViewModel> Remover(List<MetadadoViewModel> metadados, string descricao, ETipoMetadado tipo)
        {
            metadados.Remove(metadados.FirstOrDefault(x => x.Descricao == descricao && x.TipoMetaDadoValorID == tipo));

            AdicionarMensagemDeSucesso("Metadado removido com sucesso!");
            return metadados;
        }
    }
}
