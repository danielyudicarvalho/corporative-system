namespace Application.ViewModel.Fiscalizacao.DefesaRecurso
{
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using ViewModel.Cadastro;
    using ViewModel.Cadastro.EmpresaSistema;
    using ViewModel.Cadastro.ProfissionalSistema;
    public class DefesaRecursoViewModel
    {
        public int DefesaRecursoID { get; set; }
        public string NomeAutuadoNotificado { get; set; }
        public string CpfCnpjAutuadoNotificado { get; set; }
        public string Justificativa { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string NumeroRegistro { get; set; }
        public ETipoResponsavelDefesaFiscalizacao? TipoRegistroValorID { get; set; }
        public EUF? UFRegistroID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public int? EmpresaPessoaID { get; set; }
        public DateTime DataDefesa { get; set; }
        public int? UsuarioCadastroID { get; set; }
        public long ProtocoloID { get; set; }

        public virtual ProfissionalSistemaViewModel Profissional { get; set; }
        public virtual EmpresaSistemaViewModel Empresa { get; set; }
        public virtual ProtocoloViewModel Protocolo { get; set; }
        public virtual UsuarioViewModel UsuarioCadastro { get; set; }

        public List<ArtRrtDefesaRecursoViewModel> ArtsRrts { get; set; } = new List<ArtRrtDefesaRecursoViewModel>();
        public List<ProcessoAIRecursoViewModel> RecursosJulgamentoProcessoAutoInfracao { get; set; } = new List<ProcessoAIRecursoViewModel>();
        public List<Anexo> Anexos { get; set; } = new List<Anexo>();
    }
}