namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Architecture;
    using Art;
    using Autenticacao;
    using Receituario;
    using System;
    using static System.DateTime;

    public class ProfissionalSistemaMovimentoRA : BaseEntity
    {
        public ProfissionalSistemaMovimentoRA() { }

        public ProfissionalSistemaMovimentoRA(Art art, string descricao, int quantidade, bool expiracaoSaldoART, int usuarioID)
        {
            ConfigurarMovimentoPeloConstrutor(art, descricao, quantidade, expiracaoSaldoART, usuarioID);
        }

        public ProfissionalSistemaMovimentoRA(ReceitaAgronomica receitaAgronomica, Art art, string descricao, int quantidade, int usuarioID)
        {
            ConfigurarMovimentoPeloConstrutor(art, descricao, quantidade, false, usuarioID);
            ReceitaAgronomica = receitaAgronomica;
            ReceitaAgronomicaID = receitaAgronomica.ReceitaAgronomicaID;
        }

        public int ProfissionalSistemaMovimentoRAID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int ArtID { get; set; }
        public int? ReceitaAgronomicaID { get; set; }
        public int Quantidade { get; set; }
        public int QuantidadeAtual { get; set; }
        public string Descricao { get; set; }
        public bool ExpiracaoSaldoArt { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Art Art { get; set; }
        public virtual ReceitaAgronomica ReceitaAgronomica { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (ArtID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ART!");

            if (Quantidade == 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade!");

            if (QuantidadeAtual < 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade atual!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal void CalcularQuantidadeAtual(int quantidadeAtual)
        {
            if (ProfissionalSistemaMovimentoRAID > 0) return;

            QuantidadeAtual = quantidadeAtual + Quantidade;
        }

        private void ConfigurarMovimentoPeloConstrutor(Art art, string descricao, int quantidade, bool expiracaoSaldoART, int usuarioID)
        {
            Art = art;
            ArtID = art.ArtID;
            Quantidade = quantidade;
            Descricao = descricao;
            ExpiracaoSaldoArt = expiracaoSaldoART;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}