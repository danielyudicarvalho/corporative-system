namespace Application.ViewModel.Receituario.Credencimamento.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class VisualizarReceitaAgroCredenciamentoViewModel : BaseViewModel
    {
        public VisualizarReceitaAgroCredenciamentoViewModel()
        {
            Profissionais = new List<VisualizarReceitaAgroCredenciamentoProfissionalViewModel>();
        }

        public int ReceitaAgroCredenciamentoID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReceitaAgroCredenciamento SituacaoValorID { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data de Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string UsuarioCadastroNome { get; set; }

        [Display(Name = "Usuário de Atualização:")]
        public string UsuarioAtualizacaoNome { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Chave de Acesso:")]
        public string ChaveAcesso { get; set; }

        public List<VisualizarReceitaAgroCredenciamentoProfissionalViewModel> Profissionais { get; set; }

        public List<VisualizarReceitaAgroCredenciamentoProfissionalViewModel> ProfissionaisAtivos => Profissionais.Where(p => p.SituacaoValorID == ESituacao.ATIVO).ToList();
        public List<VisualizarReceitaAgroCredenciamentoProfissionalViewModel> ProfissionaisCancelados => Profissionais.Where(p => p.SituacaoValorID == ESituacao.CANCELADO).ToList();
        public List<VisualizarReceitaAgroCredenciamentoProfissionalViewModel> ProfissionaisAguardandoAprovacao => Profissionais.Where(p => p.SituacaoValorID == ESituacao.AGUARDANDO_APROVAÇÃO).ToList();
        public List<VisualizarReceitaAgroCredenciamentoProfissionalViewModel> ProfissionaisRejeitados => Profissionais.Where(p => p.SituacaoValorID == ESituacao.NÃO_AUTORIZADO).ToList();
    }
}