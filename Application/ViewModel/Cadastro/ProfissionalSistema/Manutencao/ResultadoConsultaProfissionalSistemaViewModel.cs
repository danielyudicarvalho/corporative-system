namespace Application.ViewModel.Cadastro.ProfissionalSistema.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaProfissionalSistemaViewModel
    {
        public int PessoaID { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public EUF UFRegistroID { get; set; }
        public string NumeroRegistro { get; set; }
        public DateTime? DataRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string Email { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public ETipoSexo? TipoSexoID { get; set; }
        public bool EhProvisorio { get; set; }
        public bool EhProvisorioValido { get; set; }
        public bool PodeGerarUsuario { get; internal set; }
        public bool PodeAtivarPelaManutencao { get; internal set; }

        public List<string> Municipios { get; set; } = new List<string>();
        public List<ResultadoConsultaTituloProfissionalSistemaViewModel> Titulos { get; set; } = new List<ResultadoConsultaTituloProfissionalSistemaViewModel>();

        public string CpfNome => $"{Cpf.FormatarCPF()} - {Nome}";
    }
}