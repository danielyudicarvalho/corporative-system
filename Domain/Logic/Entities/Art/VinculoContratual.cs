namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using System;
    using static System.DateTime;

    public class VinculoContratual : BaseEntity
    {
        public int ContratanteArtID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? PrevisaoTermino { get; set; }
        public ETipoVinculo TipoVinculoValorID { get; set; }
        public string DesignacaoCargoFuncao { get; set; }
        public int EnderecoArtID { get; set; }
        public int? UnidadeAdministrativaID { get; set; }
        public bool EhAposteriori { get; set; }

        public virtual ContratanteArt ContratanteArt { get; set; }
        public virtual UnidadeAdministrativa UnidadeAdministrativa { get; set; }
        public virtual EnderecoArt EnderecoArt { get; set; }

        public VinculoContratual Clone()
        {
            return new VinculoContratual
            {
                DataInicio = DataInicio,
                DesignacaoCargoFuncao = DesignacaoCargoFuncao,
                PrevisaoTermino = PrevisaoTermino,
                TipoVinculoValorID = TipoVinculoValorID,
                UnidadeAdministrativaID = UnidadeAdministrativaID,
                EnderecoArt = EnderecoArt?.Clone()
            };
        }

        internal void CopiarDadosVinculoContratualTela(VinculoContratual vinculoContratualTela)
        {
            DataInicio = vinculoContratualTela.DataInicio;
            PrevisaoTermino = vinculoContratualTela.PrevisaoTermino;
            TipoVinculoValorID = vinculoContratualTela.TipoVinculoValorID;
            DesignacaoCargoFuncao = vinculoContratualTela.DesignacaoCargoFuncao;
            UnidadeAdministrativaID = vinculoContratualTela.UnidadeAdministrativaID;
            EhAposteriori = vinculoContratualTela.EhAposteriori;
            ContratanteArt.Art.EhAposteriori = vinculoContratualTela.EhAposteriori;

            EnderecoArt = EnderecoArt ?? new EnderecoArt();
            EnderecoArt.Cep = vinculoContratualTela.EnderecoArt?.Cep;
            EnderecoArt.Logradouro = vinculoContratualTela.EnderecoArt?.Logradouro;
            EnderecoArt.Numero = vinculoContratualTela.EnderecoArt?.Numero;
            EnderecoArt.Bairro = vinculoContratualTela.EnderecoArt?.Bairro;
            EnderecoArt.MunicipioID = vinculoContratualTela.EnderecoArt?.MunicipioID;
            EnderecoArt.Complemento = vinculoContratualTela.EnderecoArt?.Complemento;
            EnderecoArt.PaisID = (int)EPais.Brasil;
            EnderecoArt.Cidade = null;
            EnderecoArt.Estado = null;
        }

        public override bool EstadoValido()
        {
            if (TipoVinculoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo de vínculo!");
            else if (TipoVinculoValorID == ETipoVinculo.PRESTADOR_DE_SERVIÇOS && (!PrevisaoTermino.HasValue || PrevisaoTermino == MinValue))
                AdicionarQuebraDeRegra($"Obrigatório informar a previsão do término quando o tipo do vínculo for {ETipoVinculo.PRESTADOR_DE_SERVIÇOS.Descricao()}!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de início!");
            else if (PrevisaoTermino.HasValue && PrevisaoTermino < DataInicio)
                AdicionarQuebraDeRegra("A data de previsão de término não pode ser menor que a data de início!");

            if (EnderecoArt == null)
                AdicionarQuebraDeRegra("Obrigatório informar o endereço!");
            else
            {
                EnderecoArt.EstadoValido();
                if (!EnderecoArt.EhValido) AdicionarQuebrasDeRegra(EnderecoArt.ObterMensagens());
            }

            ContratanteArt.Art.ValidarDatasContrato(DataInicio, PrevisaoTermino);
            if (ContratanteArt.Art.EhValido) return EhValido;

            AdicionarQuebrasDeRegra(ContratanteArt.Art.ObterMensagens());
            ContratanteArt.Art.LimparMensagem();
            return EhValido;
        }
    }
}