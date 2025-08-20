namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Cadastro.PF;
    using System;
    using static System.DateTime;
    public class ProfissionalSistemaMovimento : BaseEntity
    {
        public ProfissionalSistemaMovimento() { }

        public ProfissionalSistemaMovimento(EAcaoProfissionalSistema acao, int usuarioID)
        {
            AcaoValorID = acao;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ProfissionalSistemaMovimentoID { get; set; }
        public int PessoaID { get; set; }
        public EAcaoProfissionalSistema? AcaoValorID { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public int? Pontuacao { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF? UFRegistroID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }
        public ESituacaoProfissionalSistema? SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime? DataSolicitacaoRegistro { get; set; }
        public bool? TeveDescontoPrimeiroRegistro { get; set; }
        public string Observacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        internal void CriarHistorico(ProfissionalSistema profissional)
        {
            switch (AcaoValorID)
            {
                case EAcaoProfissionalSistema.Novo:
                    CriarHistoricoNovo(profissional);
                    break;
                case EAcaoProfissionalSistema.Atualiza_Situação:
                    CriarHistoricoAtualizaSituacao(profissional);
                    break;
                case EAcaoProfissionalSistema.RNP:
                    RegistroNacionalProfissional = profissional.RegistroNacionalProfissional;
                    break;
                case EAcaoProfissionalSistema.Tipo_de_Desconto:
                    CriarHistoricoDesconto(profissional);
                    break;
                case EAcaoProfissionalSistema.Alteração_de_Dados:
                    break;
                case EAcaoProfissionalSistema.Pontuação:
                    Pontuacao = profissional.Pontuacao;
                    break;
                case null:
                    AdicionarQuebraDeRegra("Ação não foi informada!");
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private void CriarHistoricoNovo(ProfissionalSistema profissional)
        {
            NumeroRegistro = profissional.NumeroRegistro;
            NumeroVisto = profissional.NumeroVisto;
            Pontuacao = profissional.Pontuacao;
            RegistroNacionalProfissional = profissional.RegistroNacionalProfissional;
            UFRegistroID = profissional.UFRegistroID;
            DataInicioDesconto = profissional.DataInicioDesconto;
            TipoDataDeDescontoValorID = profissional.TipoDataDeDescontoValorID;
            MotivoSituacaoValorID = profissional.MotivoSituacaoValorID;
            SituacaoProfissionalValorID = profissional.SituacaoProfissionalValorID;
            DataRegistro = profissional.DataRegistro;
            DataSolicitacaoRegistro = profissional.DataSolicitacaoRegistro;
            TeveDescontoPrimeiroRegistro = profissional.TeveDescontoPrimeiroRegistro;
        }

        private void CriarHistoricoAtualizaSituacao(ProfissionalSistema profissional)
        {
            SituacaoProfissionalValorID = profissional.SituacaoProfissionalValorID;
            MotivoSituacaoValorID = profissional.MotivoSituacaoValorID;
        }

        private void CriarHistoricoDesconto(ProfissionalSistema profissional)
        {
            TipoDataDeDescontoValorID = profissional.TipoDataDeDescontoValorID;
            DataInicioDesconto = profissional.DataInicioDesconto;
        }

        public override bool EstadoValido()
        {
            //if (PessoaID <= 0)
            //    AdicionarQuebraDeRegra("Informe o Profissional!");

            if (AcaoValorID == null || AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Ação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            return EhValido;
        }

        public bool Equals(ProfissionalSistemaMovimento movimento)
        {
            return NumeroRegistro == movimento.NumeroRegistro
                && NumeroVisto == movimento.NumeroVisto
                && Pontuacao == movimento.Pontuacao
                && RegistroNacionalProfissional == movimento.RegistroNacionalProfissional
                && UFRegistroID == movimento.UFRegistroID
                && Nullable.Equals(DataInicioDesconto, movimento.DataInicioDesconto)
                && TipoDataDeDescontoValorID == movimento.TipoDataDeDescontoValorID
                && SituacaoProfissionalValorID == movimento.SituacaoProfissionalValorID
                && MotivoSituacaoValorID == movimento.MotivoSituacaoValorID
                && Nullable.Equals(DataRegistro, movimento.DataRegistro)
                && Nullable.Equals(DataSolicitacaoRegistro, movimento.DataSolicitacaoRegistro)
                && Nullable.Equals(TeveDescontoPrimeiroRegistro, movimento.TeveDescontoPrimeiroRegistro);
        }
    }
}