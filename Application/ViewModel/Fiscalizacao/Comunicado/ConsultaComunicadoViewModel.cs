using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.PF;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ConsultaComunicadoViewModel : BaseViewModel
    {
        public int? AcaoEnviadoPorEmailPrazoNovaAcao { get; set; }
        public int? AcaoPostadoPelosCorreiosPrazoNovaAcao { get; set; }

        [Display(Name = "Nº FV:")]
        public int? FichaVisitaID { get; set; }

        [Display(Name = "Nº Comunicado:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public IQueryable<PessoaFisica> Fiscais { get; set; }

        [Display(Name = "CPF/CNPJ Contratante:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Contratante:")]
        public string NomeContratante { get; set; }

        [Display(Name = "CPF/CNPJ Responsável:")]
        public string CpfCnpjResponsavel { get; set; }

        [Display(Name = "Responsável:")]
        public string NomeResponsavel { get; set; }

        [Display(Name = "Nº Registro/Visto do Responsável:")]
        public string RegistroVistoResponsavel { get; set; }

        [Display(Name = "Município (Obra):")]
        public int? MunicipioID { get; set; }
        public IQueryable<Municipio> Municipios { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Tipo Local da Obra:")]
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public IQueryable<MotivoFiscalizacao> LocaisObraServicoMotivoFiscalizacao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoComunicado? SituacaoValorID { get; set; }

        [Display(Name = "Situação Atual do Envio:")]
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }

        [Display(Name = "Ação:")]
        public EFiltroComunicadoAcao? FiltroComunicadoAcao { get; set; }

        public List<ComunicadoFiscalizacao> Comunicados { get; set; }

    }
}