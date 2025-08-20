namespace Application.ViewModel.Administracao.Servico
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class ResultadoPesquisaServicoViewModel
    {
        public int ServicoID { get; set; }
        public int AreaID { get; set; }
        public int HoraPrevistaAtendimento { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool AnexoObrigatorio { get; set; }
        public bool EhServicoInterno { get; set; }
        public bool EhServicoExterno { get; set; }
        public bool EhProfissionalEmpresa { get; set; }
        public bool EhAutomatico { get; set; }
        public bool EhProcessoAdministrativo { get; set; }
        public bool TemMotivo { get; set; }
        public bool EhTarefa { get; set; }
        public bool ExigeEntregaDocumento { get; set; }
        public string Descricao { get; set; }
        public ETipoPessoa? TipoPessoaValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Area { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

    }
}
