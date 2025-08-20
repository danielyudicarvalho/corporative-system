namespace Domain.Logic.Entities.Autenticacao
{
    using System.Linq;
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Autenticacao;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;
    public class Metodo : BaseEntity
    {
        public int MetodoID { get; set; }
        public int? MetodoPaiID { get; set; }
        public string NomeApresentacao { get; set; }
        public string Acao { get; set; }
        public string Controle { get; set; }
        public string UrlAcesso { get; set; }
        public EOperacao OperacaoID { get; set; }
        public ESituacao SituacaoID { get; set; }
        public int Ordem { get; set; }
        public bool Visivel { get; set; }
        public string Alias { get; set; }
        public int UsuarioID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int ModuloID { get; set; }

        public virtual Metodo MetodoPai { get; set; }
        public virtual Modulo Modulo { get; set; }

        public virtual ICollection<Metodo> MetodosFilhos { get; set; } = new List<Metodo>();
        public virtual ICollection<PerfilMetodo> Perfils { get; set; } = new List<PerfilMetodo>();

        public IEnumerable<Metodo> MetodosFilhosAtivos => MetodosFilhos.Where(m => m.SituacaoID == ESituacao.ATIVO);
        public IEnumerable<PerfilMetodo> PerfilsAtivos => Perfils.Where(m => m.Metodo.SituacaoID == ESituacao.ATIVO);

        public string ControleComNomeApresentacao()
        {
            return $"{Controle} - {NomeApresentacao}";
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        internal void AtribuirAlias(string alias, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(alias))
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Aliás!");
                return;
            }

            Alias = alias;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSeEstaComSituacao(ESituacao situacaoValorID)
        {
            if (SituacaoID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O método não está {situacaoValorID.Descricao()}!");
        }

        public override string ToString()
        {
            return ControleComNomeApresentacao();
        }
    }
}