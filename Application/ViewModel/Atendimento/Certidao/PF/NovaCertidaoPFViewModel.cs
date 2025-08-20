namespace Application.ViewModel.Atendimento.Certidao.PF
{
    using Domain.Logic.ConstantTypes.Art;
    using System.Linq;
    using Cadastro.ProfissionalSistema;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Solicitacao.PF;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class NovaCertidaoPFViewModel : SolicitanteViewModel
    {
        public int CertidaoPessoaFisicaID { get; set; }
        public Guid Numero { get; set; }
        public bool EhProfissional { get; set; }

        [Display(Name = "Tipo da Certidão:"), Required(ErrorMessage = "Informe o Tipo da Certidão!")]
        public ETipoCertidaoPFConsulta? TipoCertidaoPFValorID { get; set; }

        [Display(Name = "ART's:"), Required(ErrorMessage = "Informe ao menos uma ART!")]
        public List<NovaCertidaoCatArtViewModel> AtrtsSelecionadas => SelecionadasEcrea
            .Select(x => new NovaCertidaoCatArtViewModel {ArtID = x, OrigemArtValorID = EOrigemArt.eCrea}).Union(
                SelecionadasLegado.Select(a => new NovaCertidaoCatArtViewModel
                    {ArtID = a, OrigemArtValorID = EOrigemArt.Legado})).ToList();
        public List<NovaCertidaoCatArtViewModel> Arts { get; set; } = new List<NovaCertidaoCatArtViewModel>();
        public List<NovaCertidaoCatArtViewModel> ArtsLegado { get; set; } = new List<NovaCertidaoCatArtViewModel>();

        public List<int> SelecionadasEcrea { get; set; } = new List<int>();
        public List<int> SelecionadasLegado { get; set; } = new List<int>();

        public void ConfigurarParaEmitir(ETipoCertidaoPFConsulta tipoCertidaoPFValorID)
        {
            if (UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO && UsuarioLogado.UsuarioLogadoEhProfissionalRegistrado)
            {
                CpfCnpj = UsuarioLogado.CPF;
                PessoaID = UsuarioLogado.PessoaID;
                Nome = UsuarioLogado.Nome;
                Email = UsuarioLogado.Email;
                EhProfissional = !string.IsNullOrEmpty(UsuarioLogado.RegistroProfissional);
            }

            if (tipoCertidaoPFValorID != 0)
                TipoCertidaoPFValorID = tipoCertidaoPFValorID;
        }
        public void ConfigurarParaEmitirCat(ETipoCertidaoPFConsulta? tipoCertidaoPFValorID, List<NovaCertidaoCatArtViewModel> arts, ProfissionalSistemaViewModel profissionalSistema)
        {
            PessoaID = profissionalSistema.PessoaID;
            Nome = profissionalSistema.Nome;
            Email = profissionalSistema.Email;
            CpfCnpj = profissionalSistema.CpfCnpj;
            EhProfissional = !string.IsNullOrEmpty(profissionalSistema.NumeroRegistro);
            Arts = arts;

            if (tipoCertidaoPFValorID != 0)
                TipoCertidaoPFValorID = tipoCertidaoPFValorID;
        }

        public bool VerificaSeInformouAoMenosUmaCata()
        {
            if (AtrtsSelecionadas.Any()) return true;

            AdicionarQuebraDeRegra("Informe ao menos uma ART!");

            return EhValido;
        }
    }
}