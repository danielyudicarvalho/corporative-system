namespace Application.ViewModel.Processo.Administrativo.NovoAlterar
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Commons.Util;
    using System.Collections.Generic;
    using System.Linq;

    public class NovoProcessoAdmInteressadoViewModel : BaseViewModel
    {
        public int ProcessoAdmInteressadoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Email { get; set; }
        public int? PessoaID { get; set; }

        public bool EstadoValido()
        {
            CpfCnpj = CpfCnpj.RemoveMascara();
            if (string.IsNullOrWhiteSpace(CpfCnpj))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>CPF/CNPJ</strong>!");
            else if (!CpfCnpj.ValidaCpfCnpj())
                AdicionarQuebraDeRegra($"O CPF/CNPJ <strong>{CpfCnpj.FormatarCPF()}</strong> está inválido!");

            if (string.IsNullOrWhiteSpace(Nome))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>Nome</strong>!");

            if (!string.IsNullOrWhiteSpace(Email) && !Email.ValidaEmail())
                AdicionarQuebraDeRegra("<strong>E-mail</strong> inválido!");

            return EhValido;
        }

        public void VerificaSeInteressadoJaFoiInformado(List<NovoProcessoAdmInteressadoViewModel> interessados)
        {
            if (interessados.All(i => i.CpfCnpj != CpfCnpj.RemoveMascara())) return;

            AdicionarQuebraDeRegra($"Já foi informado um interessado com CPF/CNPJ <strong>{CpfCnpj.FormatarIeCpfCnpj()}</strong>!");
        }
    }
}