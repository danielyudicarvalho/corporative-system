namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Art;
    using Cub;
    using System.Collections.Generic;
    using System.Linq;
    using Tos;
    public class AtividadeTecnicaArt : BaseEntity
    {
        public AtividadeTecnicaArt() { }

        public AtividadeTecnicaArt(AtividadeTecnicaArt atividadeTecnica)
        {
            NivelOperacaoArtID = atividadeTecnica.NivelOperacaoArtID;
            AtividadeArtID = atividadeTecnica.AtividadeArtID;
            TipoObraServicoArtID = atividadeTecnica.TipoObraServicoArtID;
            TipoObraServicoComplementoArtID = atividadeTecnica.TipoObraServicoComplementoArtID;
            Quantidade = atividadeTecnica.Quantidade;
            UnidadeMedidaAtividadeArtID = atividadeTecnica.UnidadeMedidaAtividadeArtID;
        }

        public int AtividadeTecnicaArtID { get; set; }
        public int ArtID { get; set; }
        public int AtividadeArtID { get; set; }
        public int? TipoObraServicoArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }
        public int UnidadeMedidaAtividadeArtID { get; set; }
        public decimal? Quantidade { get; set; }
        public int? CubAtividadeTipoObraServicoArtID { get; set; }
        public int? NivelOperacaoArtID { get; set; }

        public string DescricaoObraServico => ObterDescricaoCompleta();
        public bool DeveCalcularCub => new[]{ (int)EUnidadeAtividadeArt.METRO_QUADRADO ,
                                             (int)EUnidadeAtividadeArt.metro_quadrado }.Contains(UnidadeMedidaAtividadeArtID)
                                       && CubAtividadeTipoObraServicoArtID.HasValue
                                       && CubAtividadeTipoObraServicoArt.SituacaoValorID == ESituacaoCubAtividadeTipoObraServicoArt.ATIVO;

        public bool Excluir { get; private set; }

        public virtual Art Art { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArt { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArtComplemento { get; set; }
        public virtual UnidadeAtividadeArt UnidadeMedidaAtividadeArt { get; set; }
        public virtual AtividadeArt AtividadeArt { get; set; }
        public virtual CubAtividadeTipoObraServicoArt CubAtividadeTipoObraServicoArt { get; set; }
        public virtual NivelOperacaoArt NivelOperacaoArt { get; set; }

        public virtual ICollection<ArtQuantidadeAtividadeContratante> QuantidadeContratantes { get; set; } = new List<ArtQuantidadeAtividadeContratante>();

        internal string ObterDescricaoCompleta()
        {
            return $"{AtividadeArt?.Descricao} " + (!TipoObraServicoArtID.HasValue ? "" : TipoObraServicoComplementoArtID.HasValue ? TipoObraServicoArtComplemento?.ObterObraServicoComplementoAtividade() : TipoObraServicoArt?.ObterObraServicoComplementoAtividade());
        }

        internal void RemoverAtividade()
        {
            Excluir = true;
        }

        public bool ValidarCalculoCub(ReferenciaCalculoCub referencia, decimal valorContrato)
        {
            if (!referencia.AreaEhMaiorQueAreaMinima(Quantidade ?? 0)) return true;

            if (!referencia.ValorContratoEstaAbaixoDoValorMinimo(valorContrato)) return true;

            if (valorContrato >= referencia.CalcularCub(Quantidade ?? 0)) return true;

            return false;
        }

        internal bool TosPossuiDeXParaOuCodigoCONFEA()
        {
            return Art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ||
                    TipoObraServicoArt != null && TipoObraServicoArt.PossuiDeXParaOuCodigoCONFEA() ||
                    TipoObraServicoArtComplemento != null && TipoObraServicoArtComplemento.PossuiDeXParaOuCodigoCONFEA();
        }

        public bool AtividadePossuiDeXParaOuCodigoCONFEA()
        {
            return TosPossuiDeXParaOuCodigoCONFEA()
                   && (UnidadeMedidaAtividadeArt?.CodigoCONFEA != null || UnidadeMedidaAtividadeArt?.NovaUnidadeAtividadeArtID != null)
                   && (AtividadeArt?.CodigoCONFEA != null || AtividadeArt?.NovaAtividadeArtID != null);
        }

        internal void Editar(AtividadeTecnicaArt atividade)
        {

            if (atividade == null || AtividadeTecnicaArtID <= 0) return;

            AtividadeArtID = atividade.AtividadeArtID;
            AtividadeArt = atividade.AtividadeArt;
            TipoObraServicoArtID = atividade.TipoObraServicoArtID;
            TipoObraServicoArt = atividade.TipoObraServicoArt;
            TipoObraServicoComplementoArtID = atividade.TipoObraServicoComplementoArtID;
            TipoObraServicoArtComplemento = atividade.TipoObraServicoArtComplemento;
            Quantidade = atividade.Quantidade;
            UnidadeMedidaAtividadeArtID = atividade.UnidadeMedidaAtividadeArtID;
            UnidadeMedidaAtividadeArt = atividade.UnidadeMedidaAtividadeArt;
            CubAtividadeTipoObraServicoArtID = atividade.CubAtividadeTipoObraServicoArtID;
            NivelOperacaoArtID = atividade.NivelOperacaoArtID;
            NivelOperacaoArt = atividade.NivelOperacaoArt;
        }

        internal AtividadeTecnicaArt Clone()
        {
            return new AtividadeTecnicaArt
            {
                AtividadeArtID = AtividadeArt.CodigoCONFEA.HasValue ? AtividadeArtID : AtividadeArt.NovaAtividadeArtID ?? 0,
                TipoObraServicoArtID = ObterTipoObraServicoArtIDValido(),
                TipoObraServicoComplementoArtID = ObterTipoObraServicoComplementoArtIDValido(),
                Quantidade = Quantidade,
                UnidadeMedidaAtividadeArtID = UnidadeMedidaAtividadeArt.CodigoCONFEA.HasValue ? UnidadeMedidaAtividadeArtID : UnidadeMedidaAtividadeArt.NovaUnidadeAtividadeArtID ?? 0,
                CubAtividadeTipoObraServicoArtID = CubAtividadeTipoObraServicoArtID,
                NivelOperacaoArtID = NivelOperacaoArtID
            };
        }

        public bool GetHashCode(AtividadeTecnicaArt obj)
        {
            if (!(obj is AtividadeTecnicaArt atividadeTecnicaArt)) return false;

            return AtividadeArtID == atividadeTecnicaArt.AtividadeArtID
                   && TipoObraServicoArtID == atividadeTecnicaArt.TipoObraServicoArtID
                   && TipoObraServicoComplementoArtID == atividadeTecnicaArt.TipoObraServicoComplementoArtID
                   && UnidadeMedidaAtividadeArtID == atividadeTecnicaArt.UnidadeMedidaAtividadeArtID
                   && Quantidade == atividadeTecnicaArt.Quantidade
                   && NivelOperacaoArtID == atividadeTecnicaArt.NivelOperacaoArtID;
        }

        public override bool EstadoValido()
        {
            if (AtividadeArtID == 0 || AtividadeArt == null)
                AdicionarQuebraDeRegra("Informe a Atividade.");

            if (Art.TipoArtValorID != ETipoArt.CARGO__FUNÇÃO)
            {
                if (!NivelOperacaoArtID.HasValue || NivelOperacaoArtID <= 0 || NivelOperacaoArt == null)
                    AdicionarQuebraDeRegra($"Informe o Nível para {DescricaoObraServico}!");

                if (!TipoObraServicoArtID.HasValue || TipoObraServicoArtID <= 0 || TipoObraServicoArt == null)
                    AdicionarQuebraDeRegra("Informe a Obra/Serviço.");

                if (TipoObraServicoArt != null && TipoObraServicoArt.TipoObraServicoArtFilhos.Any() && (TipoObraServicoComplementoArtID == null || TipoObraServicoComplementoArtID <= 0 || TipoObraServicoArtComplemento == null))
                    AdicionarQuebraDeRegra("O Complemento da Obra/Serviço não foi informado!");

                if (TipoObraServicoArtComplemento != null && TipoObraServicoArtComplemento.TipoObraServicoArtPaiID != TipoObraServicoArtID)
                    AdicionarQuebraDeRegra("O Complemento não pertence a obra/serviço!");
            }

            if (UnidadeMedidaAtividadeArtID == 0 || UnidadeMedidaAtividadeArt == null)
                AdicionarQuebraDeRegra("Informe a Unidade Medida.");

            if (Art.TipoArtValorID != ETipoArt.MULTIPLA_MENSAL && (Quantidade == null || Quantidade <= 0))
                AdicionarQuebraDeRegra("Informe a Quantidade.");

            if (CubAtividadeTipoObraServicoArtID.HasValue && !new[] { (int)EUnidadeAtividadeArt.METRO_QUADRADO, (int)EUnidadeAtividadeArt.metro_quadrado }.Contains(UnidadeMedidaAtividadeArtID))
                AdicionarQuebraDeRegra("Para esta combinação de Atividade e obra/serviço a unidade de medida deve ser Metro Quadrado!");

            ValidarCodigosConfea();

            return EhValido;
        }

        public bool PodeGerarSaldoRA()
        {
            return (NivelOperacaoArt?.PodeGerarSaldoRA() ?? false) && AtividadeArt.PodeGerarSaldoRA() && ((TipoObraServicoArt?.PodeGerarSaldoRA() ?? false) || (TipoObraServicoArtComplemento?.PodeGerarSaldoRA() ?? false));
        }

        public int? ObterTipoObraServicoArtIDValido()
        {
            if (!TosPossuiDeXParaOuCodigoCONFEA() || TipoObraServicoArt == null) return null;

            if (TipoObraServicoArt.CONFEAID.HasValue) return TipoObraServicoArtID;

            if (TipoObraServicoArt.NovoTipoObraServicoArtID.HasValue) return TipoObraServicoArt.NovoTipoObraServicoArtID;

            if (TipoObraServicoArtComplemento?.NovoTipoObraServicoArtID != null && !TipoObraServicoArtComplemento.NovoTipoObraServicoArt.EhComplemento())
                return TipoObraServicoArtComplemento.NovoTipoObraServicoArtID;

            if (TipoObraServicoArtComplemento?.NovoTipoObraServicoArtID != null && TipoObraServicoArtComplemento.NovoTipoObraServicoArt.EhComplemento())
                return TipoObraServicoArtComplemento.NovoTipoObraServicoArt.TipoObraServicoArtPaiID;

            return null;
        }

        public int? ObterTipoObraServicoComplementoArtIDValido()
        {
            if (!TosPossuiDeXParaOuCodigoCONFEA()) return null;

            if (TipoObraServicoArtComplemento?.CONFEAID != null) return TipoObraServicoComplementoArtID;

            if (TipoObraServicoArtComplemento?.NovoTipoObraServicoArtID != null
                && TipoObraServicoArtComplemento.NovoTipoObraServicoArt.EhComplemento())
                return TipoObraServicoArtComplemento.NovoTipoObraServicoArtID;

            return null;
        }

        private void ValidarCodigosConfea()
        {
            if (NivelOperacaoArt != null)
            {
                NivelOperacaoArt.VerificaSePossuiCodigoDoConfea();
                if (!NivelOperacaoArt.EhValido)
                    AdicionarQuebrasDeRegra(NivelOperacaoArt.ObterMensagens());
            }

            if (AtividadeArt != null)
            {
                AtividadeArt.VerificaSePossuiCodigoDoConfea();
                if (!AtividadeArt.EhValido)
                    AdicionarQuebrasDeRegra(AtividadeArt.ObterMensagens());
            }

            if (TipoObraServicoArt != null)
            {
                TipoObraServicoArt.VerificaSePossuiCodigoDoConfea();
                if (!TipoObraServicoArt.EhValido)
                    AdicionarQuebrasDeRegra(TipoObraServicoArt.ObterMensagens());
            }
            if (TipoObraServicoArtComplemento != null)
            {
                TipoObraServicoArtComplemento.VerificaSePossuiCodigoDoConfea();
                if (!TipoObraServicoArtComplemento.EhValido)
                    AdicionarQuebrasDeRegra(TipoObraServicoArtComplemento.ObterMensagens());
            }

            if (UnidadeMedidaAtividadeArt != null)
            {
                UnidadeMedidaAtividadeArt.VerificaSePossuiCodigoDoConfea();
                if (!UnidadeMedidaAtividadeArt.EhValido)
                    AdicionarQuebrasDeRegra(UnidadeMedidaAtividadeArt.ObterMensagens());
            }
        }
    }
}