namespace Application.ViewModel.Processo.Administrativo
{
    using Base;
    using Cadastro.Pessoa;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;

    public class ProcessoAdmInteressadoViewModel : BaseViewModel
    {
        public int ProcessoAdmInteressadoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public int? PessoaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public string InteressadoFormatado => CpfCnpj.FormatarIeCpfCnpj() + " - " + Nome;
        public bool EhEmpresaSistema { get; set; }
        public bool EhProfissionalSistema { get; set; }

        public PessoaViewModel Pessoa { get; set; }
    }
}