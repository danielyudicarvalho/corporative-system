using System;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Processo.Administrativo.Classificacao
{
    public class ClassificacaoProcessoAdmViewModel
    {
        public int ClassificacaoProcessoAdmID { get; set; }
        public int ServicoID { get; set; }
        public string ServicoDescricao { get; set; }
        public string Descricao { get; set; }
        public ESituacaoClassificacaoProcessoAdm SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
