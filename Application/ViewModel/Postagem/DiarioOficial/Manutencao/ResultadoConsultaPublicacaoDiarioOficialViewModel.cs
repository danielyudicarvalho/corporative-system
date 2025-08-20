using Domain.Logic.ConstantTypes.Postagem;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using Domain.Logic.ConstantTypes;
using System;

namespace Application.ViewModel.Postagem.DiarioOficial.Manutencao
{
    public class ResultadoConsultaPublicacaoDiarioOficialViewModel
    {
        public int PublicacaoDiarioOficialID { get; set; }
        public ETipoPublicacaoDiarioOficial TipoPublicacaoDiarioOficialValorID { get; set; }
        public ETipoDocumentoDiarioOficial TipoDocumentoValorID { get; set; }
        public DateTime DataPublicacao { get; set; }
        public int Edicao { get; set; }
        public int Secao { get; set; }
        public int Pagina { get; set; }
        public string Link { get; set; }
        public ESituacaoPublicacaoDiarioOficial SituacaoValorID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }        
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
