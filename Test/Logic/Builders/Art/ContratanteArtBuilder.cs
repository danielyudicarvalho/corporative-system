namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using System.Collections.Generic;

    internal class ContratanteArtBuilder
    {
        private int _contratanteArtID;
        private int _artID;
        private string _nomeContratante;
        private string _cpfCnpjContratante;
        private ETipoContratante _tipoContratanteValorID;
        private EnderecoArt _enderecoArt;
        private int? _ordem;
        private int? _contratanteSubstituidoID;
        private ObraServicoArt _obraServicoArt;
        private VinculoContratual _vinculoContratual;
        private ObraServicoArtMultiplaMensal _obraServicoArtMultiplaMensal;
        private ContratanteArt _contratanteSubstituido;
        private Art _art;
        private readonly List<ArtQuantidadeAtividadeContratante> _quantidades = new List<ArtQuantidadeAtividadeContratante>();

        internal static ContratanteArtBuilder CriarUmNovoContratante()
        {
            return new ContratanteArtBuilder();
        }

        internal ContratanteArtBuilder ComContratanteArtID(int contratanteArtID)
        {
            _contratanteArtID = contratanteArtID;
            return this;
        }

        internal ContratanteArtBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal ContratanteArtBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal ContratanteArtBuilder ComNomeContratante(string nomeContratante)
        {
            _nomeContratante = nomeContratante;
            return this;
        }

        internal ContratanteArtBuilder ComCpfCnpjContratante(string cpfCnpjContratante)
        {
            _cpfCnpjContratante = cpfCnpjContratante;
            return this;
        }

        internal ContratanteArtBuilder ComTipoContratante(ETipoContratante tipoContratanteValorID)
        {
            _tipoContratanteValorID = tipoContratanteValorID;
            return this;
        }

        internal ContratanteArtBuilder ComEndereco(EnderecoArt enderecoArt)
        {
            _enderecoArt = enderecoArt;
            return this;
        }

        internal ContratanteArtBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal ContratanteArtBuilder ComObraServico(ObraServicoArt obraServicoArt)
        {
            _obraServicoArt = obraServicoArt;
            return this;
        }

        internal ContratanteArtBuilder ComCargoFuncao(VinculoContratual vinculoContratual)
        {
            _vinculoContratual = vinculoContratual;
            return this;
        }

        internal ContratanteArtBuilder ComMultiplaMensal(ObraServicoArtMultiplaMensal obraServicoArtMultiplaMensal)
        {
            _obraServicoArtMultiplaMensal = obraServicoArtMultiplaMensal;
            return this;
        }

        internal ContratanteArtBuilder ComContratanteSubstituido(ContratanteArt contratanteSubstituido)
        {
            _contratanteSubstituido = contratanteSubstituido;
            _contratanteSubstituidoID = contratanteSubstituido.ContratanteArtID;
            return this;
        }

        internal ContratanteArtBuilder AdicionarQuantidadeAtividade(ArtQuantidadeAtividadeContratante quantidadeAtividade)
        {
            _quantidades.Add(quantidadeAtividade);
            return this;
        }

        internal ContratanteArt Criar()
        {
            return new ContratanteArt
            {
                ContratanteArtID = _contratanteArtID,
                ArtID = _artID,
                Art = _art,
                NomeContratante = _nomeContratante,
                CpfCnpjContratante = _cpfCnpjContratante,
                TipoContratanteValorID = _tipoContratanteValorID,
                EnderecoArt = _enderecoArt,
                Ordem = _ordem,
                ObraServicoArt = _obraServicoArt,
                VinculoContratual = _vinculoContratual,
                ObraServicoArtMultiplaMensal = _obraServicoArtMultiplaMensal,
                ContratanteSubstituidoID = _contratanteSubstituidoID,
                ContratanteSubstituido = _contratanteSubstituido,
                QuantidadeAtividades = _quantidades
            };
        }
    }
}