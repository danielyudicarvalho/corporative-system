namespace Domain.Logic.Entities.Cadastro.PJ
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class AtividadeEconomicaPessoaJuridica : BaseEntity
    {
        public AtividadeEconomicaPessoaJuridica() { }

        public AtividadeEconomicaPessoaJuridica(Cnae cnae, bool atividadePrimaria, int usuarioID)
        {
            Cnae = cnae;
            AtividadePrimaria = atividadePrimaria;
            CnaeID = cnae?.CnaeID ?? 0;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA;
        }

        public int AtividadeEconomicaPessoaJuridicaID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public int CnaeID { get; set; }
        public bool AtividadePrimaria { get; set; }
        public ESituacaoAtividadeEconomicaPessoaJuridica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual PessoaJuridica Pessoa { get; set; }
        public virtual Cnae Cnae { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        private string cnaeNome { get; set; }
        public string CnaeNome
        {
            get
            {
                if (Cnae != null)
                    cnaeNome = $"{Cnae.Classe} - {Cnae.Denominacao}";

                return cnaeNome;
            }
            set
            {
                cnaeNome = value;
            }
        }

        public void ConfigurarCamposParaInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if (CnaeID <= 0 || Cnae == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Cnae!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        internal void EstadoValido(IEnumerable<AtividadeEconomicaPessoaJuridica> atividadesEconomicasAtivas)
        {
            EstadoValido();
            if (!EhValido) return;

            if (atividadesEconomicasAtivas.All(ae => ae.CnaeID != CnaeID)) return;

            AdicionarQuebraDeRegra($"O cnae {cnaeNome} já foi adicionado!");
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoAtividadeEconomicaPessoaJuridica.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSeEstaComSituacao(ESituacaoAtividadeEconomicaPessoaJuridica situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A atividade econômica não está {situacaoValorID.Descricao()}!");
        }
    }
}