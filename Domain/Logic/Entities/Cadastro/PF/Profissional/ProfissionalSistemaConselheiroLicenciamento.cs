namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using static System.DateTime;

    public class ProfissionalSistemaConselheiroLicenciamento : BaseEntity
    {
        public ProfissionalSistemaConselheiroLicenciamento() { }

        public ProfissionalSistemaConselheiroLicenciamento(ProfissionalSistemaConselheiro conselheiro, DateTime dataInicio, DateTime dataFinal, Motivo motivo, string justificativa, int usuarioID)
        {
            Conselheiro = conselheiro;
            DataInicio = dataInicio;
            DataFinal = dataFinal;
            Motivo = motivo;
            MotivoID = motivo?.MotivoID;
            Justificativa = justificativa;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public ProfissionalSistemaConselheiroLicenciamento(ProfissionalSistemaConselheiroLicenciamento licenciamentoPai, DateTime dataFinal, Motivo motivo, string justificativa, int usuarioID)
        {
            Conselheiro = licenciamentoPai.Conselheiro;
            LicenciamentoPai = licenciamentoPai;
            ProfissionalSistemaConselheiroLicenciamentoPaiID = licenciamentoPai.ProfissionalSistemaConselheiroLicenciamentoID;
            DataInicio = licenciamentoPai.DataInicio;
            DataFinal = dataFinal;
            Motivo = motivo;
            MotivoID = motivo?.MotivoID;
            Justificativa = justificativa;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ProfissionalSistemaConselheiroLicenciamentoID { get; set; }
        public int ProfissionalSistemaConselheiroID { get; set; }
        public int? ProfissionalSistemaConselheiroLicenciamentoPaiID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFinal { get; set; }
        public DateTime? DataRetorno { get; set; }
        public int? MotivoID { get; set; }
        public string Justificativa { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProfissionalSistemaConselheiro Conselheiro { get; set; }
        public virtual ProfissionalSistemaConselheiroLicenciamento LicenciamentoPai { get; set; }
        public virtual Motivo Motivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de início!");

            if (DataFinal == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de término!");
            if (DataFinal < DataInicio)
                AdicionarQuebraDeRegra("A data de término não pode ser menor que a data de início!");

            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (Motivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else
            {
                Motivo.VerificaSePodeSerUtilizado(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)ESituacaoProfissionalSistemaConselheiro.LICENCIADO);
                if (!Motivo.EhValido) AdicionarQuebrasDeRegra(Motivo.ObterMensagens());
            }

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void EstadoValidoLicenciar()
        {
            if (Conselheiro == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o conselheiro!");
                return;
            }

            EstadoValido();
            if (!EhValido) return;

            if (DataInicio < Conselheiro.DataInicioMandato)
                AdicionarQuebraDeRegra("A data de início não pode ser menor que a data de início do mandato!");

            if (DataFinal > Conselheiro.CalendarioRenovacaoTerco.DataFimMandato)
                AdicionarQuebraDeRegra("A data de término não pode ser maior que a data final do mandato!");
        }

        internal void EstadoValidoProrrogar()
        {
            EstadoValido();
            if (!EhValido) return;

            if (LicenciamentoPai == null)
                AdicionarQuebraDeRegra("Obrigatório informar o licenciamento atual!");
            else
            {
                if (DataFinal < LicenciamentoPai.DataFinal)
                    AdicionarQuebraDeRegra("A data final não pode ser menor que a data final do licenciamento atual!");

                if (DataInicio != LicenciamentoPai.DataInicio)
                    AdicionarQuebraDeRegra("A data inicial deve ser a mesma data inicial do licenciamento atual!");
            }
        }

        internal void RetornarLicenciamento(DateTime dataRetorno, int usuarioID)
        {
            if (dataRetorno == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de retorno!");
            else if (dataRetorno > Today)
                AdicionarQuebraDeRegra("A data de retorno não pode ser futura!");
            else if (dataRetorno < DataInicio)
                AdicionarQuebraDeRegra("A data de retorno não pode ser menor que a data de início do licenciamento!");
            else
            {
                DataRetorno = dataRetorno;
                DataAtualizacao = Now;
                UsuarioAtualizacaoID = usuarioID;
            }
        }
    }
}