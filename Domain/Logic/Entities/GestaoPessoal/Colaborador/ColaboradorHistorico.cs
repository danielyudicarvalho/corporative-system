namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF;
    using ConstantTypes;
    using ConstantTypes.GestaoPessoal;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ColaboradorHistorico : BaseEntity
    {
        public ColaboradorHistorico() { }

        internal ColaboradorHistorico(EAcaoColaborador acaoValorID, int usuarioID)
        {
            AcaoValorID = acaoValorID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ColaboradorHistoricoID { get; set; }
        public EAcaoColaborador AcaoValorID { get; set; }
        public int ColaboradorID { get; set; }
        public int? PessoaFisicaID { get; set; }
        public int? Matricula { get; set; }
        public ETipoConselho? TipoConselhoValorID { get; set; }
        public string NumeroConselho { get; set; }
        public bool? Efetivo { get; set; }
        public DateTime? DataValidade { get; set; }
        public ESituacaoColaborador? SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Colaborador Colaborador { get; set; }
        public virtual PessoaFisica PessoaFisica { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Ação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            switch (AcaoValorID)
            {
                case EAcaoColaborador.Ativado:
                case EAcaoColaborador.Inativado:
                    if (!SituacaoValorID.HasValue)
                        AdicionarQuebraDeRegra("Obrigatório informar a Situação!");
                    break;
                case EAcaoColaborador.Alterado:
                    break;
                case EAcaoColaborador.Novo:
                    if (PessoaFisicaID <= 0 || PessoaFisica == null)
                        AdicionarQuebraDeRegra("Obrigatório informar o Colaborador!");

                    else if (Colaborador.EnquadramentosAtivos.Last().Cargo.EnquadramentoFuncionalExigeInfoConselho())
                    {
                        if (!TipoConselhoValorID.HasValue)
                            AdicionarQuebraDeRegra("Obrigatório informar o Tipo do Conselho!");

                        if (string.IsNullOrWhiteSpace(NumeroConselho))
                            AdicionarQuebraDeRegra("Obrigatório informar o Número do Conselho!");
                    }

                    if (!(Efetivo ?? false))
                    {
                        if ((!DataValidade.HasValue || DataValidade == MinValue))
                            AdicionarQuebraDeRegra("Obrigatório informar a Data de Validade quando o colaborador não for efetivo!");
                        else if (DataValidade < Today)
                            AdicionarQuebraDeRegra($"A Data de Validade não pode ser menor que {Today.ToShortDateString()}!");
                    }
                    else
                    {
                        if (!Matricula.HasValue || Matricula <= 0)
                            AdicionarQuebraDeRegra("Obrigatório informar a Matrícula quando o colaborador for efetivo!");
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }

            return EhValido;
        }

        internal void CriarHistorico(Colaborador colaborador, Colaborador colaboradorEditado)
        {
            Colaborador = colaborador;
            ColaboradorID = colaborador.ColaboradorID;

            switch (AcaoValorID)
            {
                case EAcaoColaborador.Ativado:
                case EAcaoColaborador.Inativado:
                    CriarHistoricoColaboradorAtivadoOuInativado();
                    break;
                case EAcaoColaborador.Alterado:
                    CriarHistoricoColaboradorAlterado(colaboradorEditado);
                    break;
                case EAcaoColaborador.Novo:
                    CriarHistoricoNovoColaborador();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }

        private void CriarHistoricoColaboradorAtivadoOuInativado()
        {
            SituacaoValorID = Colaborador.SituacaoValorID;
        }
        private void CriarHistoricoNovoColaborador()
        {
            PessoaFisica = Colaborador.PessoaFisica;
            PessoaFisicaID = Colaborador.PessoaFisicaID;
            Matricula = Colaborador.Matricula;
            TipoConselhoValorID = Colaborador.TipoConselhoValorID;
            NumeroConselho = Colaborador.NumeroConselho;
            Efetivo = Colaborador.Efetivo;
            DataValidade = Colaborador.DataValidade;
            SituacaoValorID = Colaborador.SituacaoValorID;
        }
        private void CriarHistoricoColaboradorAlterado(Colaborador colaboradorEditado)
        {
            if (colaboradorEditado.Matricula != Colaborador.Matricula)
                Matricula = colaboradorEditado.Matricula;

            if (colaboradorEditado.TipoConselhoValorID != Colaborador.TipoConselhoValorID)
                TipoConselhoValorID = colaboradorEditado.TipoConselhoValorID;

            if (colaboradorEditado.NumeroConselho != Colaborador.NumeroConselho)
                NumeroConselho = colaboradorEditado.NumeroConselho;

            if (colaboradorEditado.Efetivo != Colaborador.Efetivo)
                Efetivo = colaboradorEditado.Efetivo;

            if (colaboradorEditado.DataValidade != Colaborador.DataValidade)
                DataValidade = colaboradorEditado.DataValidade;
        }
    }
}