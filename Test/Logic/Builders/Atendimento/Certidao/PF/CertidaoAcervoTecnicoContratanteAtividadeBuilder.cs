namespace Test.Logic.Builders.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;

    internal class CertidaoAcervoTecnicoContratanteAtividadeBuilder
    {
        private int _certidaoAcervoTecnicoContratanteAtividadeID;
        private int _certidaoAcervoTecnicoContratanteID;
        private int _numero;
        private string _descricaoAtividadeArt;
        private string _descricaoGrupoArt;
        private string _descricaoGrupoArtPai;
        private string _descricaoTipoObraServicoArt;
        private string _descricaoTipoObraServicoArtComplementar;
        private string _descricaoUnidadeAtividadeArt;
        private decimal _quantidade;
        private string _descricaoNivelAtividadeArt;
        private CertidaoAcervoTecnicoContratante _certidaoAcervoTecnicoContratante;

        internal static CertidaoAcervoTecnicoContratanteAtividadeBuilder CriarUmaNovaCertidaoAcervoTecnicoContratanteAtividade()
        {
            return new CertidaoAcervoTecnicoContratanteAtividadeBuilder();
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComCertidaoAcervoTecnicoContratanteAtividadeID(int certidaoAcervoTecnicoContratanteAtividadeID)
        {
            _certidaoAcervoTecnicoContratanteAtividadeID = certidaoAcervoTecnicoContratanteAtividadeID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComCertidaoAcervoTecnicoContratanteID(int certidaoAcervoTecnicoContratanteID)
        {
            _certidaoAcervoTecnicoContratanteID = certidaoAcervoTecnicoContratanteID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComCertidaoAcervoTecnicoContratante(CertidaoAcervoTecnicoContratante certidaoAcervoTecnicoContratante)
        {
            _certidaoAcervoTecnicoContratante = certidaoAcervoTecnicoContratante;
            _certidaoAcervoTecnicoContratanteID = certidaoAcervoTecnicoContratante.CertidaoAcervoTecnicoContratanteID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComNumero(int numero)
        {
            _numero = numero;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoAtividadeArt(string descricaoAtividadeArt)
        {
            _descricaoAtividadeArt = descricaoAtividadeArt;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoGrupoArt(string descricaoGrupoArt)
        {
            _descricaoGrupoArt = descricaoGrupoArt;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoGrupoArtPai(string descricaoGrupoArtPai)
        {
            _descricaoGrupoArtPai = descricaoGrupoArtPai;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoTipoObraServicoArt(string descricaoTipoObraServicoArt)
        {
            _descricaoTipoObraServicoArt = descricaoTipoObraServicoArt;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoTipoObraServicoArtComplementar(string descricaoTipoObraServicoArtComplementar)
        {
            _descricaoTipoObraServicoArtComplementar = descricaoTipoObraServicoArtComplementar;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoUnidadeAtividadeArt(string descricaoUnidadeAtividadeArt)
        {
            _descricaoUnidadeAtividadeArt = descricaoUnidadeAtividadeArt;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComQuantidade(decimal quantidade)
        {
            _quantidade = quantidade;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividadeBuilder ComDescricaoNivelAtividadeArt(string descricaoNivelAtividadeArt)
        {
            _descricaoNivelAtividadeArt = descricaoNivelAtividadeArt;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteAtividade Criar()
        {
            return new CertidaoAcervoTecnicoContratanteAtividade
            {
                CertidaoAcervoTecnicoContratante = _certidaoAcervoTecnicoContratante,
                Numero = _numero,
                CertidaoAcervoTecnicoContratanteID = _certidaoAcervoTecnicoContratanteID,
                CertidaoAcervoTecnicoContratanteAtividadeID = _certidaoAcervoTecnicoContratanteAtividadeID,
                DescricaoAtividadeArt = _descricaoAtividadeArt,
                DescricaoGrupoArt = _descricaoGrupoArt,
                DescricaoGrupoArtPai = _descricaoGrupoArtPai,
                DescricaoTipoObraServicoArt = _descricaoTipoObraServicoArt,
                DescricaoTipoObraServicoArtComplementar = _descricaoTipoObraServicoArtComplementar,
                DescricaoUnidadeAtividadeArt = _descricaoUnidadeAtividadeArt,
                Quantidade = _quantidade,
                DescricaoNivelAtividadeArt = _descricaoNivelAtividadeArt
            };
        }
    }
}