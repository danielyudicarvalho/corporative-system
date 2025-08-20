namespace Domain.Logic.Entities.Processo.Administrativo.Relacionado
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class ProcessoAdmRelacionado : BaseEntity
    {
        public ProcessoAdmRelacionado() { }

        public ProcessoAdmRelacionado(int processoRelacionadoID, int areaID, int usuarioID)
        {
            ProcessoAdministrativoRelacionadoID = processoRelacionadoID;
            AreaCadastroID = areaID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacao.ATIVO;
        }

        public int ProcessoAdmRelacionadoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int ProcessoAdministrativoRelacionadoID { get; set; }
        public int AreaCadastroID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativoRelacionado { get; set; }
        public virtual Area AreaCadastro { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        internal void Excluir(int usuarioID, int areaAtualProcessoID)
        {
            if (!ValidarExclusao(areaAtualProcessoID)) return;

            SituacaoValorID = ESituacao.EXCLUÍDO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override bool EstadoValido()
        {
            if (ProcessoAdministrativoRelacionadoID <= 0)
                AdicionarQuebraDeRegra("Processo não informado!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (AreaCadastroID <= 0)
                AdicionarQuebraDeRegra("Área não informada!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            return EhValido;
        }

        private bool ValidarExclusao(int areaAtualProcessoID)
        {
            if (AreaCadastroID != areaAtualProcessoID)
                AdicionarQuebraDeRegra($"Somente usuários da área {AreaCadastro?.Descricao} podem excluir este relacionamento!");

            if (SituacaoValorID == ESituacao.EXCLUÍDO)
                AdicionarQuebraDeRegra("Este relacionamento já foi excluído!");

            return EhValido;
        }
    }
}