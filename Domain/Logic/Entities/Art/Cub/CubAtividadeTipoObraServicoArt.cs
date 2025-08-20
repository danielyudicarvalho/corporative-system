using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Art.Tos;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Art.Cub
{
    public class CubAtividadeTipoObraServicoArt : BaseEntity
    {
        public int CubAtividadeTipoObraServicoArtID { get; set; }
        public int AtividadeArtID { get; set; }
        public int TipoObraServicoArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }
        public ESituacaoCubAtividadeTipoObraServicoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AtividadeArt AtividadeArt { get; set; }
        public virtual  TipoObraServicoArt TipoObraServicoArt { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArtComplemento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public override bool EstadoValido()
        {
            if (AtividadeArtID < 1)
                AdicionarQuebraDeRegra("Informe a Atividade!");

            if(TipoObraServicoArtID < 1)
                AdicionarQuebraDeRegra("Informe o tipo Obra/Serviço");

            return EhValido;
        }

        public void ConfigurarCadastro(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacaoCubAtividadeTipoObraServicoArt.ATIVO;
        }

        public void Cancelar(int usuarioID)
        {
            if(SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.CANCELADO)
                return;

            SituacaoValorID = ESituacaoCubAtividadeTipoObraServicoArt.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}
