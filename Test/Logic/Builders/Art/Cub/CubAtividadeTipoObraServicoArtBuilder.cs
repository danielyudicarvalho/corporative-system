using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Entities.Art.Tos;

namespace Test.Logic.Builders.Art.Cub
{
    internal class CubAtividadeTipoObraServicoArtBuilder
    {
        private int _cubAtividadeTipoObraServicoArtID;
        private int _atividadeArtID;
        private int _tipoObraServicoArtID;
        private int? _tipoObraServicoComplementoArtID;
        private ESituacaoCubAtividadeTipoObraServicoArt _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        //private int? _usuarioAtualizacaoID;
        //private DateTime? _dataAtualizacao;

        private AtividadeArt _atividadeArt;
        private TipoObraServicoArt _tipoObraServicoArt;
        private TipoObraServicoArt _tipoObraServicoArtComplemento;

        internal static CubAtividadeTipoObraServicoArtBuilder CriarUmNovoCubAtividadeObraServico()
        {
            return new CubAtividadeTipoObraServicoArtBuilder();
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComCubAtividadeTipoObraServicoArtID(int cubAtividadeTipoObraServicoArtID)
        {
            _cubAtividadeTipoObraServicoArtID = cubAtividadeTipoObraServicoArtID;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComAtividadeArtID(int atividadeArtID)
        {
            _atividadeArtID = atividadeArtID;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComAtividadeArt(AtividadeArt atividadeArt)
        {
            _atividadeArt = atividadeArt;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComTipoObraServicoArtID(int tipoObraServicoArtID)
        {
            _tipoObraServicoArtID = tipoObraServicoArtID;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComTipoObraServicoArt(TipoObraServicoArt tipoObraServicoArt)
        {
            _tipoObraServicoArt = tipoObraServicoArt;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComTipoObraServicoComplementoArtID(int? tipoObraServicoComplementoArtID)
        {
            _tipoObraServicoComplementoArtID = tipoObraServicoComplementoArtID;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComTipoObraServicoComplementoArt(TipoObraServicoArt tipoObraServicoComplementoArt)
        {
            _tipoObraServicoArtComplemento = tipoObraServicoComplementoArt;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComSituacaoValorID(ESituacaoCubAtividadeTipoObraServicoArt situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal CubAtividadeTipoObraServicoArtBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }


        internal CubAtividadeTipoObraServicoArt Criar()
        {
            return new CubAtividadeTipoObraServicoArt
            {
                CubAtividadeTipoObraServicoArtID = _cubAtividadeTipoObraServicoArtID,
                AtividadeArtID = _atividadeArtID,
                TipoObraServicoArtID = _tipoObraServicoArtID,
                TipoObraServicoComplementoArtID = _tipoObraServicoComplementoArtID,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                // DataAtualizacao = _dataAtualizacao,
                //UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                AtividadeArt = _atividadeArt,
                TipoObraServicoArt = _tipoObraServicoArt,
                TipoObraServicoArtComplemento = _tipoObraServicoArtComplemento

            };
        }

    }


}
