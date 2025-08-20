namespace Domain.Logic.Entities.Diaria.DeslocamentoTerrestre
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public partial class DiariaDeslocamentoTerrestre : BaseEntity
    {
        public int DiariaDeslocamentoTerrestreID { get; set; }
        public int MunicipioOrigemID { get; set; }
        public int MunicipioDestinoID { get; set; }
        public int Quilometro { get; set; }
        public ESituacaoDiariaDeslocamentoTerrestre SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Municipio MunicipioOrigem { get; set; }
        public virtual Municipio MunicipioDestino { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (MunicipioOrigemID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o município de origem!");

            if (MunicipioDestinoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o município de destino!");

            if (MunicipioOrigemID > 0 && MunicipioDestinoID > 0 && MunicipioOrigemID == MunicipioDestinoID)
                AdicionarQuebraDeRegra("O município de destino não pode ser o mesmo do de origem!");

            if (Quilometro <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quilometragem!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.ATIVO;
        }

        public DiariaDeslocamentoTerrestre ClonarInvertendoMunicipio()
        {
            return new DiariaDeslocamentoTerrestre
            {
                MunicipioDestinoID = MunicipioOrigemID,
                MunicipioOrigemID = MunicipioDestinoID,
                Quilometro = Quilometro
            };
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaDeslocamentoTerrestre situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O deslocamento terrestre não está {situacao.Descricao()}!");
        }

        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override string ToString()
        {
            return $"{MunicipioOrigem} - {MunicipioDestino} {Quilometro} Km.";
        }
    }
}