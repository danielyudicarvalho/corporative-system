namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public partial class FeriadoAno : BaseEntity
    {
        public FeriadoAno() { }

        public FeriadoAno(DateTime data, string justificativa, int usuarioID)
        {
            Ano = data.Year;
            Mes = (EMes)data.Month;
            Dia = data.Day;
            Justificativa = justificativa;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoFeriadoAno.ATIVO;
        }

        public int FeriadoAnoID { get; set; }
        public int FeriadoID { get; set; }
        public int Ano { get; set; }
        public int Dia { get; set; }
        public EMes Mes { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoFeriadoAno SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Feriado Feriado { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public DateTime ObterData()
        {
            return new DateTime(Ano, (int)Mes, Dia);
        }

        public override bool EstadoValido()
        {
            if (ObterData() == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro situação!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoFeriadoAno situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O feriado/ponto facultativo não está {situacao.Descricao()}!");
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoFeriadoAno.ATIVO);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoFeriadoAno.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}