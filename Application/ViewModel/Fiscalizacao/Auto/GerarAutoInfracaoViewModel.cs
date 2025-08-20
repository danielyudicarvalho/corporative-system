namespace Application.ViewModel.Fiscalizacao.Auto
{
    using Application.ViewModel.Fiscalizacao.FichaVisita.Auto;
    using Base;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;
    using Domain.Logic.Entities.Autenticacao;
    public class GerarAutoInfracaoViewModel : BaseViewModel
    {
        //seleção da fv
        [Display(Name = "Fiscal:")]
        public int? FiscalID { get; set; }
        public IEnumerable<SelectListItem> Fiscais { get; set; }
        public IEnumerable<ResultadoFichaParaGerarAutoViewModel> Fichas { get; set; }

        //geraçao

        public int FichaVisitaID { get; set; }

        [Display(Name = "Cep:")]
        public string Cep { get; set; }

        [Display(Name = "Nº Caixa Postal:")]
        public string CaixaPostal { get; set; }

        [Display(Name = "Cadastrar Caixa Postal?")]
        public bool CadastrarCaixaPostal { get; set; }

        public List<EnderecoResponsavelComunicadoAutoPoco> EnderecosAuto { get; set; }
        public List<IrregularidadeAtividadeResponsavelFichaVisita> Irregularidades { get; set; }
        public List<ResponsavelFichaVisita> Responsaveis => Irregularidades.Select(i => i.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita).Distinct().OrderBy(x => x.Nome).ToList();

        public void SelecionarFiscalDefault(UsuarioLogado usuarioLogado)
        {
            if (Fiscais != null && Fiscais.Any(x => x.Value == usuarioLogado?.PessoaID.ToString()))
                FiscalID = usuarioLogado.PessoaID;
        }


    }
}
