namespace Domain.Logic.Entities.Processo.Administrativo
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;
    using System.Linq;

    public class ProcessoAdmNivelAcesso : BaseEntity
    {
        public ProcessoAdmNivelAcesso() { }

        public ProcessoAdmNivelAcesso(int usuarioID, int usuarioCadastroID)
        {
            UsuarioID = usuarioID;
            UsuarioCadastroID = usuarioCadastroID;
            DataCadastro = Now;
            SituacaoValorID = ESituacao.ATIVO;
        }

        public int ProcessoAdmNivelAcessoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int UsuarioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public void Excluir(int usuarioID)
        {
            if(!ValidarExcluir()) return;

            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
            SituacaoValorID = ESituacao.EXCLUÍDO;
        }
        public override bool EstadoValido()
        {
            if (UsuarioID == 0)
                AdicionarQuebraDeRegra("Usuário não informado!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informado!");

            return EhValido;
        }

        public bool ValidarExcluir()
        {
            if (SituacaoValorID != ESituacao.ATIVO)
                AdicionarQuebraDeRegra($"Usuário {Usuario.Nome} já foi excluido do nível de acesso!");

            return EhValido;
        }

        public bool ValidarNovoNivelAcesso(ProcessoAdministrativo processoAdministrativo)
        {
            if (processoAdministrativo == null)
            {
                AdicionarQuebraDeRegra("Informe o processo ao qual deseja adicionar o usuário!");
                return EhValido;
            }

            EstadoValido();

            if (processoAdministrativo.NivelAcessos.Any(x => x.UsuarioID == UsuarioID && x.SituacaoValorID == ESituacao.ATIVO))
                AdicionarQuebraDeRegra("O usuário informado já está no nível de acesso do processo!");

            return EhValido;
        }
    }
}
