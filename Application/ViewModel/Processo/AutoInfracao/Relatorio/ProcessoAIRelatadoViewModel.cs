namespace Application.ViewModel.Processo.AutoInfracao.Relatorio
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    public class ProcessoAIRelatadoViewModel : BaseViewModel
    {
        public ProcessoAIRelatadoViewModel() {}

        public ProcessoAIRelatadoViewModel(UsuarioLogado usuarioLogado)
        {
            UsuarioLogado = usuarioLogado;
            EhConselheiro =
                new[] { (int)EPerfil.CONSELHEIRO, (int)EPerfil.COORDENADOR_DE_CÂMARA }.Contains(usuarioLogado.PerfilID);
        }

        [Display(Name = "Data Inicial:")]
        [Required(ErrorMessage = "Informe a Data Inicial!")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        [Required(ErrorMessage = "Informe a Data Final!")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Relator:")]
        public int? RelatorPessoaID { get; set; }
        public List<SelectListItem> Relatores { get; set; }
        public bool EhConselheiro { get; private set; }

        [Display(Name = "Nível Instância:")]
        public ENivelInstanciaProcesso? NivelInstancia { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoInstanciaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAutoInfracao? SituacaoProcesso { get; set; }

        public bool EstadoValido()
        {
            if(DataInicial > DataFinal)
                AdicionarQuebraDeRegra("A Data Inicial não pode ser maior que a Data Final!");

            return EhValido;
        }

    }
}
