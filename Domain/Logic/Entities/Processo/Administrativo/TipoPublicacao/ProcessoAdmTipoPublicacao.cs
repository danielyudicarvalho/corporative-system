using System;
using System.Linq;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao
{
    public class ProcessoAdmTipoPublicacao : BaseEntity
    {
        public int ProcessoAdmTipoPublicacaoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int TipoPublicacaoProcessoAdmID { get; set; }
        public int AreaCadastroID { get; set; }
        public ESituacaoProcessoAdmTipoPublicacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual TipoPublicacaoProcessoAdm TipoPublicacaoProcessoAdm { get; set; }
        public virtual Area AreaCadastro { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (AreaCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe a área de cadastro!");

            if (TipoPublicacaoProcessoAdmID <= 0 || TipoPublicacaoProcessoAdm == null)
                AdicionarQuebraDeRegra("Informe o tipo de publicação!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe o tipo de publicação!");

            return EhValido;
        }

        public void ValidarAssociar(ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado)
        {
            if (processoAdministrativo == null)
            {
                AdicionarQuebraDeRegra("Informe o processo ao qual deseja associar o tipo de publicação!");
                return;
            }
            processoAdministrativo.VerificaSePodeAssociarOuAtivarTipoPublicacao(usuarioLogado);
            if (!processoAdministrativo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(processoAdministrativo.ObterMensagens());
                return;
            }

            EstadoValido();
            if (!EhValido) return;

            if (TipoPublicacaoProcessoAdm.SituacaoValorID != ESituacao.ATIVO)
            {
                AdicionarQuebraDeRegra("O tipo de publicação não está ativa!");
                return;
            }

            if (SituacaoValorID != ESituacaoProcessoAdmTipoPublicacao.PENDENTE)
            {
                AdicionarQuebraDeRegra($"A situação da associação deve ser {ESituacaoProcessoAdmTipoPublicacao.PENDENTE.Descricao()}!");
                return;
            }

            if (processoAdministrativo.TipoPublicacoesComSituacao(ESituacaoProcessoAdmTipoPublicacao.ATIVO).Any(x => x.TipoPublicacaoProcessoAdmID == TipoPublicacaoProcessoAdmID))
            {
                AdicionarQuebraDeRegra($"Tipo de publicação {TipoPublicacaoProcessoAdm.Descricao} já associada ao processo!");
                return;
            }

            if (processoAdministrativo.TipoPublicacoesComSituacao(ESituacaoProcessoAdmTipoPublicacao.PENDENTE).Any(x => x.TipoPublicacaoProcessoAdmID == TipoPublicacaoProcessoAdmID))
                AdicionarQuebraDeRegra($"Tipo de publicação {TipoPublicacaoProcessoAdm.Descricao} já associada ao processo e está aguardando ativação!");
        }

        public void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoProcessoAdmTipoPublicacao.ATIVO) return;

            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
            SituacaoValorID = ESituacaoProcessoAdmTipoPublicacao.ATIVO;
        }

        public void Excluir(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoProcessoAdmTipoPublicacao.EXCLUÍDO) return;

            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
            SituacaoValorID = ESituacaoProcessoAdmTipoPublicacao.EXCLUÍDO;
        }
    }
}