namespace Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Galera;

    public class CertidaoAcervoOperacionalContratanteAtividade : BaseEntity
    {
        public CertidaoAcervoOperacionalContratanteAtividade() { }

        public CertidaoAcervoOperacionalContratanteAtividade(AtividadeTecnicaArt atividadeTecnica, int numero, decimal quantidade)
        {
            Quantidade = quantidade;
            AtividadeTecnica = atividadeTecnica;
            ConfigurarCampos(numero);
        }

        public CertidaoAcervoOperacionalContratanteAtividade(AtividadeTecnicaArt atividadeTecnica, int numero)
        {
            Quantidade = atividadeTecnica.Quantidade ?? 0;
            AtividadeTecnica = atividadeTecnica;
            ConfigurarCampos(numero);
        }

        public CertidaoAcervoOperacionalContratanteAtividade(ArtAtividadeSistemaLegado atividadeArtLegado, int numero)
        {
            Numero = numero;
            DescricaoAtividadeArt = atividadeArtLegado.AtividadeArt?.Descricao;
            DescricaoGrupoArt = atividadeArtLegado.ObterClassificacao();
            DescricaoNivelAtividadeArt = atividadeArtLegado.NivelArt?.Nivel;
            Quantidade = atividadeArtLegado.Quantidade ?? 0;
            DescricaoUnidadeAtividadeArt = atividadeArtLegado.UnidadeMedida?.Descricao;
        }

        public int CertidaoAcervoOperacionalContratanteAtividadeID { get; set; }
        public int CertidaoAcervoOperacionalContratanteID { get; set; }
        public int Numero { get; set; }
        public string DescricaoAtividadeArt { get; set; }
        public string DescricaoGrupoArt { get; set; }
        public string DescricaoGrupoArtPai { get; set; }
        public string DescricaoTipoObraServicoArt { get; set; }
        public string DescricaoTipoObraServicoArtComplementar { get; set; }
        public string DescricaoUnidadeAtividadeArt { get; set; }
        public decimal Quantidade { get; set; }
        public string DescricaoNivelAtividadeArt { get; set; }

        public virtual CertidaoAcervoOperacionalContratante CertidaoAcervoOperacionalContratante { get; set; }
        public AtividadeTecnicaArt AtividadeTecnica { get; set; }


        public CertidaoAcervoOperacionalContratanteAtividade Clone()
        {
            return new CertidaoAcervoOperacionalContratanteAtividade
            {

                Numero = Numero,
                DescricaoAtividadeArt = DescricaoAtividadeArt,
                DescricaoGrupoArt = DescricaoGrupoArt,
                DescricaoGrupoArtPai = DescricaoGrupoArtPai,
                DescricaoTipoObraServicoArt = DescricaoTipoObraServicoArt,
                DescricaoTipoObraServicoArtComplementar = DescricaoTipoObraServicoArtComplementar,
                DescricaoUnidadeAtividadeArt = DescricaoUnidadeAtividadeArt,
                Quantidade = Quantidade,
                DescricaoNivelAtividadeArt = DescricaoNivelAtividadeArt,
            };
        }

        public override bool EstadoValido()
        {
            if (Numero <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o número da atividade da ART n º {CertidaoAcervoOperacionalContratante?.CertidaoAcervoOperacional?.Numero}!");

            if (string.IsNullOrWhiteSpace(DescricaoAtividadeArt))
                AdicionarQuebraDeRegra($"Obrigatório informar a descrição da atividade da ART n º {CertidaoAcervoOperacionalContratante?.CertidaoAcervoOperacional?.Numero}!");

            if (string.IsNullOrWhiteSpace(DescricaoUnidadeAtividadeArt))
                AdicionarQuebraDeRegra($"Obrigatório informar a descrição da unidade de medida da ART n º {CertidaoAcervoOperacionalContratante?.CertidaoAcervoOperacional?.Numero}!");

            if (CertidaoAcervoOperacionalContratante?.CertidaoAcervoOperacional?.OrigemArtValorID == EOrigemArt.Legado) return EhValido;


            if (Quantidade <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade!");

            if (string.IsNullOrWhiteSpace(DescricaoNivelAtividadeArt) && AtividadeTecnica.NivelOperacaoArtID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a descrição do nível!");

            if (AtividadeTecnica.TipoObraServicoArtID.HasValue)
            {
                if (string.IsNullOrWhiteSpace(DescricaoGrupoArt))
                    AdicionarQuebraDeRegra("Obrigatório informar a descrição do grupo!");

                if (string.IsNullOrWhiteSpace(DescricaoGrupoArtPai) && AtividadeTecnica.TipoObraServicoArt.GrupoArt.GrupoArtPaiID.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a descrição do grupo pai!");

                if (string.IsNullOrWhiteSpace(DescricaoTipoObraServicoArt))
                    AdicionarQuebraDeRegra("Obrigatório informar a descrição do tipo da obra/serviço!");
            }

            if (string.IsNullOrWhiteSpace(DescricaoTipoObraServicoArtComplementar) && AtividadeTecnica.TipoObraServicoComplementoArtID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a descrição do tipo da obra/serviço complementar!");

            return EhValido;
        }

        private void ConfigurarCampos(int numero)
        {
            Numero = numero;
            DescricaoAtividadeArt = AtividadeTecnica.AtividadeArt.Descricao;
            DescricaoGrupoArt = AtividadeTecnica.TipoObraServicoArt?.GrupoArt?.Descricao;
            DescricaoGrupoArtPai = AtividadeTecnica.TipoObraServicoArt?.GrupoArt?.GrupoArtPai?.Descricao;
            DescricaoTipoObraServicoArt = AtividadeTecnica.TipoObraServicoArt?.Descricao;
            DescricaoTipoObraServicoArtComplementar = AtividadeTecnica.TipoObraServicoArtComplemento?.Descricao;
            DescricaoUnidadeAtividadeArt = AtividadeTecnica.UnidadeMedidaAtividadeArt.Descricao;
            DescricaoNivelAtividadeArt = AtividadeTecnica.NivelOperacaoArt?.Descricao;
        }
    }
}
