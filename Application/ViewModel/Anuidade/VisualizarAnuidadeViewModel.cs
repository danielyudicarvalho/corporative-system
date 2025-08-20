namespace Application.ViewModel.Anuidade
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Empresa.Visualizar;
    using Financeiro.TitulosReceber;
    using Profissional.Visualizar;
    using SistemaLegado.Anuidade.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using static System.DateTime;
    public class VisualizarAnuidadeViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Campo Obrigatório!"), Display(Name = "Profissional/Empresa:")]
        public int PessoaID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string NomeOuRazaoSocial { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEmpresaSistema? SituacaoEmpresaSistemaValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProfissionalSistema? SituacaoProfissionalValorID { get; set; }

        public DateTime? DataInicioMultaAnuidade { get; set; }
        public bool PossuiRenegociacaoEmAberto { get; set; }
        public int QuantidadeExerciciosEmAberto { get; set; }

        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesProfissional { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
        public List<VisualizarAnuidadeEmpresaViewModel> AnuidadesEmpresa { get; set; } = new List<VisualizarAnuidadeEmpresaViewModel>();
        public List<VisualizarAnuidadeEmpresaSistemaLegadoViewModel> AnuidadesEmpresaGalera { get; set; } = new List<VisualizarAnuidadeEmpresaSistemaLegadoViewModel>();
        public List<VisualizarAnuidadeProfissionalSistemaLegadoViewModel> AnuidadesProfissionalGalera { get; set; } = new List<VisualizarAnuidadeProfissionalSistemaLegadoViewModel>();


        public bool AnuidedeEhDoExercicioENaoEstaNoPeriodoDeMulta(int ano) 
        {
            return ano >= Today.Year && (DataInicioMultaAnuidade.HasValue && Today < new DateTime(ano, DataInicioMultaAnuidade.Value.Month, DataInicioMultaAnuidade.Value.Day));
        }


        public bool PermiteCancelamento(int? tituloID, bool ehRenegociacao, DateTime? dataPagamento, ESituacaoAnuidade situacaoValorID)
        {
            return (!tituloID.HasValue || !ehRenegociacao) && !dataPagamento.HasValue && situacaoValorID == ESituacaoAnuidade.ATIVA;
        }

        public bool PermiteCancelamentoRenegociacao(bool ehRenegociacao, DateTime? dataPagamento, ESituacaoAnuidade situacaoValorID, ESituacaoTitulo situacaoTituloValorID)
        {
            return ehRenegociacao
                && !dataPagamento.HasValue
                && situacaoValorID == ESituacaoAnuidade.ATIVA
                && situacaoTituloValorID == ESituacaoTitulo.ATIVO;
        }

        public bool PermiteParcelamento(DateTime? dataPagamento, ESituacaoAnuidade situacaoValorID, TituloViewModel titulo, int ano, ETipoAnuidade tipoAnuidadeValorID)
        {
            return situacaoValorID == ESituacaoAnuidade.ATIVA
                && !dataPagamento.HasValue
                &&  tipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção
                && (DataInicioMultaAnuidade.HasValue && Today < new DateTime(ano, DataInicioMultaAnuidade.Value.Month, DataInicioMultaAnuidade.Value.Day) || tipoAnuidadeValorID != ETipoAnuidade.Integral && ano >= Today.Year)
                && titulo != null && titulo.GuiasAtivas.Any() && titulo.GuiasAtivas.All(g=>g.Exercicio == ano);
        }

        public bool AnuidadeDeveSerRenegociada(bool ehRenegociacao, DateTime? dataPagamento, int ano, ETipoAnuidade tipoAnuidadeValorID, TituloViewModel titulo)
        {
            return !dataPagamento.HasValue
                && !ehRenegociacao
                && (ano < Today.Year || QuantidadeExerciciosEmAberto > 1 || DataInicioMultaAnuidade.HasValue && Today >= new DateTime(ano, DataInicioMultaAnuidade.Value.Month, DataInicioMultaAnuidade.Value.Day))
                && (tipoAnuidadeValorID == ETipoAnuidade.Integral || (tipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && ano < Today.Year || !titulo.GuiasAtivas.Any()));
        }

        public bool DividaPodeSerAtualizada(bool ehDivida, ESituacaoAnuidade situacaoValorID, int ano, ETipoAnuidade tipoAnuidadeValorID)
        {
            return ehDivida
                && situacaoValorID == ESituacaoAnuidade.ATIVA
                && (!DataInicioMultaAnuidade.HasValue || new DateTime(ano, DataInicioMultaAnuidade.Value.Month, DataInicioMultaAnuidade.Value.Day) > Today)
                && ano >= Today.Year
                && tipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção;
        }

        public bool PodeGerarNovoParcelamento()
        {
            // Lista de Anuidades Profissional
            var anuidadesProfissionalEmAbertoNaoEstaNaDivida = AnuidadesProfissional.Where(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && !a.EstaNaDivida
                                                                                    && !((a.SituacaoPagamentoValorID == ESituacaoPagamento.Quite) || (a.TotalParcelas > 0 && (a?.TotalParcelasPagas ?? 0) == a.TotalParcelas)));
            var anuidadesProfissionalEmAbertoNaoParceladas   = anuidadesProfissionalEmAbertoNaoEstaNaDivida.Where(a => (!a.TituloID.HasValue || !a.Titulo.EhRenegociacao) 
                                                                                                                        &&(!a.EhParcelamento || (a.EhParcelamento && (a?.TotalParcelasPagas ?? 0) == 0)));
            var anuidadesProfissionalEmAbertoParceladasEmDia = anuidadesProfissionalEmAbertoNaoEstaNaDivida.Where(a => (a?.TotalParcelasPagas ?? 0) > 0 && !a.ExisteParcelamentoEmAtraso);

            // Lista de Anuidades Empresa
            var anuidadesEmpresaEmAbertoNaoEstaNaDivida = AnuidadesEmpresa.Where(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && !a.EstaNaDivida
                                                                                    && !((a.SituacaoPagamentoValorID == ESituacaoPagamento.Quite) || (a.TotalParcelas > 0 && (a?.TotalParcelasPagas ?? 0) == a.TotalParcelas)));
            var anuidadesEmpresaEmAbertoNaoParceladas   = anuidadesEmpresaEmAbertoNaoEstaNaDivida.Where(a => !a.Titulo.EhRenegociacao
                                                                                                                        && (!a.EhParcelamento || (a.EhParcelamento && (a?.TotalParcelasPagas ?? 0) == 0)));
            var anuidadesEmpresaEmAbertoParceladasEmDia = anuidadesEmpresaEmAbertoNaoEstaNaDivida.Where(a => (a?.TotalParcelasPagas ?? 0) > 0 && !a.ExisteParcelamentoEmAtraso);

            // um novo parcelamento so pode ser gerado quando todos os parcelamentos de anuidades anteriores
            // estiverem em dia
            bool podeGerarNovoParcelamento = false;
            if (anuidadesProfissionalEmAbertoNaoEstaNaDivida.Any())
                podeGerarNovoParcelamento = !anuidadesProfissionalEmAbertoNaoParceladas.Any(an1 => anuidadesProfissionalEmAbertoParceladasEmDia.Any(an2 => an1.Ano < an2.Ano))
                                                 && anuidadesProfissionalEmAbertoParceladasEmDia.Count() + anuidadesProfissionalEmAbertoNaoParceladas.Count() == anuidadesProfissionalEmAbertoNaoEstaNaDivida.Count();
            else if (anuidadesEmpresaEmAbertoNaoParceladas.Any())
                podeGerarNovoParcelamento = !anuidadesEmpresaEmAbertoNaoParceladas.Any(an1 => anuidadesEmpresaEmAbertoParceladasEmDia.Any(an2 => an1.Ano < an2.Ano))
                                              && anuidadesEmpresaEmAbertoParceladasEmDia.Count() + anuidadesEmpresaEmAbertoNaoParceladas.Count() == anuidadesEmpresaEmAbertoNaoEstaNaDivida.Count();

            return podeGerarNovoParcelamento;
        }

        public bool PossuiAnuidadesEmAbertoNaoParceladas(int ano)
        {
            return AnuidadesProfissional.Any(a => a.Ano == ano 
            && a.TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção
            && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && !a.EstaNaDivida
                                                                                    && !((a.SituacaoPagamentoValorID == ESituacaoPagamento.Quite) || (a.TotalParcelas > 0 && (a?.TotalParcelasPagas ?? 0) == a.TotalParcelas))
                                                                                    && !a.EhParcelamento && !a.Titulo.EhRenegociacao) ||

             AnuidadesEmpresa.Any(a => a.Ano == ano && 
             a.TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção &&
                    a.SituacaoValorID == ESituacaoAnuidade.ATIVA && !a.EstaNaDivida
                                                                                    && !((a.SituacaoPagamentoValorID == ESituacaoPagamento.Quite) || (a.TotalParcelas > 0 && (a?.TotalParcelasPagas ?? 0) == a.TotalParcelas))
                                                                                    && !a.EhParcelamento && !a.Titulo.EhRenegociacao);

            
        }
    }
}