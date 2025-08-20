namespace Application.ViewModel.Anuidade.Cobranca.EnviarDividaAtiva
{

    using Base;
    using System.Linq;
    using Commons.Util;
    using Cadastro.Componentes.Endereco;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Cadastro;

    public class EnviarDividaAtivaAnuidadeCobrancaViewModel : BaseViewModel
    {
        public int AnuidadeCobrancaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }
        public ETipoPessoa TipoPessoa => CpfCnpj.ValidarCPF() ? ETipoPessoa.FÍSICA : ETipoPessoa.JURÍDICA;

        public int ExercicioPrimeiraParcela => Exercicios.FirstOrDefault()?.Exercicio ?? 0;

        public EnderecoViewModel EnderecoViewModel { get; set; }

        public List<AnuidadeCobrancaExercicioViewModel> Exercicios { get; set; } = new List<AnuidadeCobrancaExercicioViewModel>();
    }
}