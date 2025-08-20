namespace Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class ResultadoConsultaProfissionalSistemaAnalistaTecnicoViewModel
    {
        public int  PessoaID { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF UFRegistroID { get; set; }
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public string NumeroRegistroFormatado { get; set; }
        public string CpfNome { get; set; }

        public List<string> TitulosAtivos { get; set; }

        
    }
}
