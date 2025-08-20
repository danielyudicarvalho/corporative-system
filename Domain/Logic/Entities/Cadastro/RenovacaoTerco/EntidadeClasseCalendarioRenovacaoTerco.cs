namespace Domain.Logic.Entities.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using PJ;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class EntidadeClasseCalendarioRenovacaoTerco : Auditor
    {
        public EntidadeClasseCalendarioRenovacaoTerco() { }

        public EntidadeClasseCalendarioRenovacaoTerco(PessoaJuridica entidade, UsuarioLogado usuarioLogado)
        {
            EntidadeClassePessoaID = entidade?.PessoaID ?? 0;
            SituacaoValorID = ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioLogado.UsuarioID;
            UsuarioLogado = usuarioLogado;
        }

        public int EntidadeClasseCalendarioRenovacaoTercoID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public int EntidadeClassePessoaID { get; set; }
        public ESituacaoEntidadeClasseCalendarioRenovacaoTerco SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual PessoaJuridica EntidadeClasse { get; set; }
        public virtual CalendarioRenovacaoTerco Calendario { get; set; }

        public virtual ICollection<OpcaoProfissionalRenovacaoTerco> Opcoes { get; set; } = new List<OpcaoProfissionalRenovacaoTerco>();

        public bool EstaAtiva => SituacaoValorID == ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA;
        public virtual IEnumerable<OpcaoProfissionalRenovacaoTerco> OpcoesAtivas => Opcoes.Where(o => o.SituacaoValorID == ESituacaoOpcaoRenovacaoTerco.ATIVO);

        internal void VerificaSeEstaComSituacao(ESituacaoEntidadeClasseCalendarioRenovacaoTerco situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A entidade de classe {ToString()} não está {situacao.Descricao()}!");
        }

        internal void Cancelar(UsuarioLogado usuarioLogado)
        {
            if (!EstaAtiva) return;

            if (OpcoesAtivas.Any())
            {
                AdicionarQuebraDeRegra($"A entidade de classe {EntidadeClasse?.ToString()} não pode ser removida porque a mesma possui opção de voto realizada!");
                return;
            }

            SituacaoValorID = ESituacaoEntidadeClasseCalendarioRenovacaoTerco.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            UsuarioLogado = usuarioLogado;
        }

        public override string ToString()
        {
            return $"{EntidadeClasse?.RazaoSocial}";
        }

        public new void EstadoValido()
        {
            if (EntidadeClassePessoaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a entidade de classe!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");
        }
    }
}