using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Fiscalizacao.FichaVisita;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    public class DenunciaFiscalizacaoViewModel
    {
        public DenunciaFiscalizacaoViewModel()
        {
            Anexos = new List<Anexo>();
        }

        [Display(Name = "CPF:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CPFDenunciante { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string NomeDenunciante { get; set; }

        [Display(Name = "E-mail:"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), DataType(DataType.EmailAddress), EmailAddress(ErrorMessage = "E-mail inválido")]
        public string EmailDenunciante { get; set; }

        [Display(Name = "Descricao:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Descricao { get; set; }

        [Display(Name = "Cep:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Cep { get; set; }

        [Display(Name = "Anônima?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool Anonima { get; set; }

        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        public EnderecoFiscalizacaoViewModel EnderecoLocalDenuncia { get; set; }
        public List<Anexo> Anexos { get; set; }
        public UsuarioLogado UsuarioLogado { get; set; }
        public bool BloquearCampos => UsuarioLogado != null && UsuarioLogado.EhProfissionalSistema;
        public bool EhDenunciaExterna => UsuarioLogado == null;
    }
}