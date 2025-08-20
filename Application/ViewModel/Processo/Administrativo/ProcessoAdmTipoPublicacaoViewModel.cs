namespace Application.ViewModel.Processo.Administrativo
{
    using Administracao;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;

    public class ProcessoAdmTipoPublicacaoViewModel : BaseViewModel
    {
        public int ProcessoAdmTipoPublicacaoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int TipoPublicacaoProcessoAdmID { get; set; }
        public int AreaCadastroID { get; set; }
        public ESituacaoProcessoAdmTipoPublicacao SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public ProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }
        public TipoPublicacaoProcessoAdmViewModel TipoPublicacaoProcessoAdm { get; set; }
        public AreaViewModel AreaCadastro { get; set; }
    }
}