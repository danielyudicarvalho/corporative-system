namespace Domain.Logic.Entities.Fiscalizacao.DefesaRecurso
{
    using Architecture;
    using Autenticacao;
    using Auto;
    using Commons.Util;
    using Comunicado;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Fiscalizacao;
    using Entities.Cadastro;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;

    public class DefesaRecurso : BaseEntity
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

        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual EmpresaSistema Empresa { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<ArtRrtDefesaRecurso> ArtsRrts { get; set; } = new List<ArtRrtDefesaRecurso>();
        public virtual ICollection<DefesaComunicadoFiscalizacao> DefesasComunicados { get; set; } = new List<DefesaComunicadoFiscalizacao>();
        public virtual ICollection<DefesaAutoInfracao> DefesasAutosInfracao { get; set; } = new List<DefesaAutoInfracao>();
        public virtual ICollection<ProcessoAIRecurso> RecursosProcessoAutoInfracao { get; set; } = new List<ProcessoAIRecurso>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        public void EstadoValidoApresentarDefesaRecurso(ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado == null || usuarioLogado.UsuarioID == 0)
            {
                ValidarCaptcha();
                if (!EhValido) return;
            }

            EstadoValido();
            if (!EhValido) return;

            if (TipoRegistroValorID.HasValue)
            {
                if (ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA == TipoRegistroValorID.Value && !EmpresaPessoaID.HasValue)
                {
                    AdicionarQuebraDeRegra("Informe a Empresa do Sistema!");
                    return;
                }

                if (ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID.Value && !ProfissionalPessoaID.HasValue)
                {
                    AdicionarQuebraDeRegra("Informe o Profissional do Sistema!");
                    return;
                }

                if (TipoRegistroValorID == ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA && profissionalSistema != null)
                {
                    profissionalSistema.ProfissionalValidoParaApresentarDefesa();
                    if (profissionalSistema.EhValido) return;

                    AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                }
            }
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Justificativa))
            {
                AdicionarQuebraDeRegra("Informe a Justificativa!");
                return false;
            }

            CpfCnpjAutuadoNotificado = CpfCnpjAutuadoNotificado.RemoveMascara();
            if (string.IsNullOrWhiteSpace(CpfCnpjAutuadoNotificado))
            {
                AdicionarQuebraDeRegra("Informe o CPF/CNPJ do autuado/notificado!");
                return false;
            }

            if (!CpfCnpjAutuadoNotificado.ValidaCpfCnpj())
            {
                AdicionarQuebraDeRegra($"O CPF/CNPJ {CpfCnpjAutuadoNotificado.FormatarCPF()} do autuado/notificado está inválido!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NomeAutuadoNotificado))
            {
                AdicionarQuebraDeRegra("Informe o nome do autuado/notificado!");
                return false;
            }

            CpfCnpj = CpfCnpj.RemoveMascara();
            if (string.IsNullOrWhiteSpace(CpfCnpj))
            {
                AdicionarQuebraDeRegra("Informe o Cpf do responsável por apresentar a defesa!");
                return false;
            }

            if (!CpfCnpj.ValidarCPF())
            {
                AdicionarQuebraDeRegra($"O Cpf {CpfCnpj.FormatarCPF()} do responsável por apresentar a defesa está inválido!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Nome))
            {
                AdicionarQuebraDeRegra("Informe o Nome do responsável por apresentar a defesa!");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(Email) && !Email.ValidaEmail())
            {
                AdicionarQuebraDeRegra($"O E-mail {Email} está inválido!");
                return false;
            }

            return true;
        }
    }
}