namespace Application.ViewModel.Administracao.Servico
{
    using System.Web.Mvc;
    using System;
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class ServicoViewModel : BaseViewModel
    {
        public int ServicoID { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Selecione um área.")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }

        [Display(Name = "Qtd de horas prevista para o atendimento:"), Required(ErrorMessage = "Informe a qtd de horas.")]
        public int? HoraPrevistaAtendimento { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Informe a descrição.")]
        public string Descricao { get; set; }

        [Display(Name = "Requer anexo obrigatório?")]
        public bool AnexoObrigatorio { get; set; }

        [Display(Name = "Serviço é interno?")]
        public bool EhServicoInterno { get; set; }

        [Display(Name = "Serviço é externo?")]
        public bool EhServicoExterno { get; set; }

        [Display(Name = "Serviço é para o profissional do sistema?")]
        public bool EhProfissionalEmpresa { get; set; }

        [Display(Name = "É um serviço automático?")]
        public bool EhAutomatico { get; set; }

        [Display(Name = "Exige entrega de documentação?")]
        public bool ExigeEntregaDocumento { get; set; }

        [Display(Name = "Exige motivo?")]
        public bool TemMotivo { get; set; }

        [Display(Name = "Pertence ao catálogo de tarefa?")]
        public bool EhTarefa { get; set; }

        [Display(Name = "Tipo pessoa:")]
        public ETipoPessoa? TipoPessoaValorID { get; set; }

        [Display(Name = "Pertence ao catálogo de Processo Administrativo?")]
        public bool EhProcessoAdministrativo { get; set; }

        [Display(Name = "Áreas permitidas:")]
        public List<int> AreasPermitidas { get; set; }

        [Display(Name = "Usuários permitidos:")]
        public List<int> UsuariosPermitidos { get; set; }
        public List<SelectListItem> Usuarios { get; set; }
        public AreaViewModel Area { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}