namespace Domain.Logic.Entities.Atendimento.Certidao.PF
{
    using Domain.Logic.ConstantTypes.Art;
    using Architecture;
    using Art;
    using Galera;
    public class CertidaoAcervoTecnicoContratanteAtividade : BaseEntity
    {
        public CertidaoAcervoTecnicoContratanteAtividade() { }

        public CertidaoAcervoTecnicoContratanteAtividade(AtividadeTecnicaArt atividadeTecnica, int numero, decimal quantidade)
        {
            Quantidade = quantidade;
            AtividadeTecnica = atividadeTecnica;
            ConfigurarCampos(numero);
        }

        public CertidaoAcervoTecnicoContratanteAtividade(AtividadeTecnicaArt atividadeTecnica, int numero)
        {
            Quantidade = atividadeTecnica.Quantidade ?? 0;
            AtividadeTecnica = atividadeTecnica;
            ConfigurarCampos(numero);
        }

        public CertidaoAcervoTecnicoContratanteAtividade(ArtAtividadeSistemaLegado atividadeArtLegado, int numero)
        {
            Numero = numero;
            DescricaoAtividadeArt = atividadeArtLegado.AtividadeArt?.Descricao;
            DescricaoGrupoArt = atividadeArtLegado.ObterClassificacao();
            DescricaoNivelAtividadeArt = atividadeArtLegado.NivelArt?.Nivel;
            Quantidade = atividadeArtLegado.Quantidade ?? 0;
            DescricaoUnidadeAtividadeArt = atividadeArtLegado.UnidadeMedida?.Descricao;
        }

        public int CertidaoAcervoTecnicoContratanteAtividadeID { get; set; }
        public int CertidaoAcervoTecnicoContratanteID { get; set; }
        public int Numero { get; set; }
        public string DescricaoAtividadeArt { get; set; }
        public string DescricaoGrupoArt { get; set; }
        public string DescricaoGrupoArtPai { get; set; }
        public string DescricaoTipoObraServicoArt { get; set; }
        public string DescricaoTipoObraServicoArtComplementar { get; set; }
        public string DescricaoUnidadeAtividadeArt { get; set; }
        public decimal Quantidade { get; set; }
        public string DescricaoNivelAtividadeArt { get; set; }

        public virtual CertidaoAcervoTecnicoContratante CertidaoAcervoTecnicoContratante { get; set; }
        public AtividadeTecnicaArt AtividadeTecnica { get; set; }


        public CertidaoAcervoTecnicoContratanteAtividade Clone()
        {
            return new CertidaoAcervoTecnicoContratanteAtividade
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
                AdicionarQuebraDeRegra($"Obrigatório informar o número da atividade da ART n º {CertidaoAcervoTecnicoContratante?.CertidaoAcervoTecnico?.Numero}!");

            if (string.IsNullOrWhiteSpace(DescricaoAtividadeArt))
                AdicionarQuebraDeRegra($"Obrigatório informar a descrição da atividade da ART n º {CertidaoAcervoTecnicoContratante?.CertidaoAcervoTecnico?.Numero}!");

            if (string.IsNullOrWhiteSpace(DescricaoUnidadeAtividadeArt))
                AdicionarQuebraDeRegra($"Obrigatório informar a descrição da unidade de medida da ART n º {CertidaoAcervoTecnicoContratante?.CertidaoAcervoTecnico?.Numero}!");

            if (CertidaoAcervoTecnicoContratante?.CertidaoAcervoTecnico?.OrigemArtValorID == EOrigemArt.Legado) return EhValido;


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