namespace Test.Logic.Builders.DividaAtiva
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Processo.Administrativo;
    public class DividaAtivaLivroBuilder
    {
        private int dividaAtivaLivroID ;
        private int processoAdministrativoID ;
        private int exercicio ;
        private ESituacaoDividaAtivaLivro situacaoValorID ;
        private int usuarioCadastroID ;
        private DateTime dataCadastro ;
        private int? usuarioAtualizacaoID ;
        private DateTime? dataAtualizacao ;
        private int? usuarioFinalizacaoID ;
        private DateTime? dataFinalizacao ;

        private ProcessoAdministrativo processoAdministrativo ;
        private Usuario usuarioCadastro ;
        private Usuario usuarioAtualizacao ;
        private Usuario usuarioFinalizacao ;
        private readonly IList<DividaAtivaTermoInscricao> termos  = new List<DividaAtivaTermoInscricao>();


        public static DividaAtivaLivroBuilder CrirNovoLivro()
        {
            return new DividaAtivaLivroBuilder();
        }

        public DividaAtivaLivroBuilder ComDividaAtivaLivroID(int dividaAtivaLivroID)
        {
            this.dividaAtivaLivroID = dividaAtivaLivroID;
            return this;
        }

        public DividaAtivaLivroBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        public DividaAtivaLivroBuilder ComProcessoAdministrativoID(ProcessoAdministrativo processoAdm)
        {
            processoAdministrativo = processoAdm;
            return this;
        }

        public DividaAtivaLivroBuilder ComExercicio(int exercicio)
        {
            this.exercicio = exercicio;
            return this;
        }

        public DividaAtivaLivroBuilder ComSituacaoValorID(ESituacaoDividaAtivaLivro situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }


        public DividaAtivaLivroBuilder ComProcessoAdministrativo(ProcessoAdministrativo processo)
        {
            processoAdministrativo = processo;
            return this;
        }

        public DividaAtivaLivroBuilder AdicionarTermo(DividaAtivaTermoInscricao termo)
        {
            termos.Add(termo);
            return this;
        }

        public DividaAtivaLivro Criar()
        {
            return new DividaAtivaLivro
            {
                DividaAtivaLivroID = dividaAtivaLivroID,
                ProcessoAdministrativoID = processoAdministrativoID,
                Exercicio = exercicio,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataFinalizacao = dataFinalizacao,
                DataAtualizacao = dataAtualizacao,
                UsuarioAtualizacao = usuarioAtualizacao,
                UsuarioFinalizacaoID = usuarioFinalizacaoID,
                Termos = termos,
                ProcessoAdministrativo = processoAdministrativo,
                UsuarioCadastro = usuarioCadastro,
                UsuarioFinalizacao = usuarioFinalizacao
            };
        }
    }
}
