namespace Application.ViewModel.Art.Atividade
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using System.Collections.Generic;
    public class AtividadeArtViewModel
    {
        public int AtividadeArtID { get; set; }
        public string Descricao { get; set; }
        public int? GaleraCodigo { get; set; }
        public bool EhMultipla { get; set; }
        public int? CodigoCONFEA { get; set; }
        public string Ajuda { get; set; }
        public int? NovaAtividadeArtID { get; set; }
        public EGrupoAtividadeArt? GrupoAtividadeArtID { get; set; }
        public ESituacaoAtividadeArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public List<ETipoArt> TiposArts { get; set; } = new List<ETipoArt>();

        public string ObterAjuda()
        {
            return Ajuda ?? $"Não foi encontrada ajuda para {Descricao}!";
        }
    }
}