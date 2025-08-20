namespace Domain.Logic.Entities.DividaAtiva
{
    using System.Linq;
    using Commons.Util;
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Processo.Administrativo;
    using System.Collections.Generic;
    using static System.DateTime;
    public class DividaAtivaLivro : BaseEntity
    {
        public DividaAtivaLivro() { }
        public DividaAtivaLivro(int processoAdmID, int exercicio, int usuarioID)
        {
            ProcessoAdministrativoID = processoAdmID;
            Exercicio = exercicio;
            SituacaoValorID = ESituacaoDividaAtivaLivro.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaLivroID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int Exercicio { get; set; }
        public ESituacaoDividaAtivaLivro SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int? UsuarioFinalizacaoID { get; set; }
        public DateTime? DataFinalizacao { get; set; }


        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioFinalizacao { get; set; }
        public virtual ICollection<DividaAtivaTermoInscricao> Termos { get; set; } = new List<DividaAtivaTermoInscricao>();


        internal void VerficaSeEstaComSituacao(ESituacaoDividaAtivaLivro situacao)
        {
            if(SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação do livro não é {situacao.Descricao()}!");
        }

        internal void VerifcaSePodeFinalizar(int usuarioID)
        {
            VerficaSeEstaComSituacao(ESituacaoDividaAtivaLivro.ATIVO);

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioID);
            ProcessoAdministrativo.VerificaSeFoiRecebido();

            if (!ProcessoAdministrativo.EhValido)
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());            
        }
        internal void Finalizar(int usuarioID)
        {
            VerifcaSePodeFinalizar(usuarioID);

            if(!EhValido) return;

            SituacaoValorID = ESituacaoDividaAtivaLivro.FINALIZADO;
            DataFinalizacao = Now;
            UsuarioFinalizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if (Exercicio < Today.Year)
                AdicionarQuebraDeRegra($"O Exercício não pode ser menor que {Today.Year}!");

            if (ProcessoAdministrativoID <= 0)
                AdicionarQuebraDeRegra("O Processo administrativo não foi gerado!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("A Situação não foi informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("O Usuário de cadastro não foi informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("A Data de cadastro não foi informada!");


            return EhValido;
        }

        public override string ToString()
        {
            return $"Nº {ProcessoAdministrativo.NumeroProtocoloFormatado} - Exercício {Exercicio}";
        }
    }
}
