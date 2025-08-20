namespace Application.ViewModel.Administracao.Servico
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class VisualizarServicoViewModel
    {
        public int ServicoID { get; set; }

        [Display(Name = "Área:")]
        public int AreaID { get; set; }
        public int HoraPrevistaAtendimento { get; set; }

        [Display(Name = "Situação:")]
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

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
        public ETipoPessoa? TipoPessoaValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Area { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public List<string> AreasPermitidas { get; set; } = new List<string>();
        public List<string> UsuariosPermitidos { get; set; } = new List<string>();
        public LinkedList<VisualizarServicoAprovadorViewModel> Aprovadores { get; set; } = new LinkedList<VisualizarServicoAprovadorViewModel>();

    }
}
