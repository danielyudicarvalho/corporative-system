namespace Application.ViewModel.Atendimento.Solicitacao.PF.CarteiraProfissional
{
    using Base;
    using Domain.Logic.ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaCarteiraProfissionalSistemaViewModel : BaseViewModel
    {
        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Inspetoria de Envio:")]
        public int? InsperiaEnvioID { get; set; }
        public IEnumerable<SelectListItem> Municipios { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo da Data:")]
        public ETipoDataCarteiraProfissionalSistema? TipoDataCarteiraProfissionalSistemaValorID { get; set; }

        [Display(Name = "Período:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Período:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Serviço:")]
        public EServicoCarteiraProfissionalSistema? ServicoID { get; set; }

        [Display(Name = "Situação:")]
        public string Situacao { get; set; }
        public List<SelectListItem> Situacoes => new List<SelectListItem>
        {
            new SelectListItem { Text = "Não Confeccionada", Value = "0" },
            new SelectListItem { Text = "Confeccionada", Value = "1" },
            new SelectListItem { Text = "Entregue", Value = "2" },
            new SelectListItem { Text = "Enviada para Inspetoria", Value = "3" },
            new SelectListItem { Text = "Devolvida", Value = "4" }
        };

        public List<ResultadoConsultaCarteiraProfissionalSistemaViewModel> Carteiras { get; set; } = new List<ResultadoConsultaCarteiraProfissionalSistemaViewModel>();
    }

    public enum ETipoDataCarteiraProfissionalSistema
    {
        Confecção,
        Entrega,
        Envio,
        Devolução,
        Solicitação
    }

    public enum EServicoCarteiraProfissionalSistema
    {
        Registro = EServicoPF.Registro,
        Registro_Definitivo__________Diplomados_no_exterior = EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
        Conversão_de_Registro_Provisório_para_Registro_Definitivo = EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
        Expedição_2ª_Via_da_Carteira_ = EServicoPF.Expedição_2ª_Via_da_Carteira_,
        Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________ = EServicoPF.Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________,
        Expedição_2ª_Via_da_Carteira_____extravio_________ = EServicoPF.Expedição_2ª_Via_da_Carteira_____extravio_________,
        Expedição_2ª_Via_da_Carteira_____validade_________ = EServicoPF.Expedição_2ª_Via_da_Carteira_____validade_________,
        Inclusão_de_Novo_Título = EServicoPF.Inclusão_de_Novo_Título,
        Prorrogação_da_Validade_de_Registro_Provisório = EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório,
        Anotação_de_Curso = EServicoPF.Anotação_de_Curso,
        Recadastramento = EServicoPF.Recadastramento,
        Reabilitação_do_Registro_Definitivo_____validade_________ = EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________
    }
}