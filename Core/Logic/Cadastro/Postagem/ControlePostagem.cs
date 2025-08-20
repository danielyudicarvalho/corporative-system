using System;
using System.Collections.Generic;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro.Correios;
using Core.Logic.Fiscalizacao.Auto;

namespace Core.Logic.Cadastro.Postagem
{
    public class ControlePostagem
    {
        public int ControlePostagemID { get; set; }
        public string NumeroAR { get; set; }
        public int? AutoInfracaoID { get; set; }
        public DateTime DataCadastroAR { get; set; }
        public int UsuarioCadastroARID { get; set; }
        public DateTime? DataPostagem { get; set; }
        public int? UsuarioPostagemID { get; set; }
        public DateTime? DataRecebimento { get; set; }
        public int? UsuarioRecebimentoID { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public int? UsuarioDevolucaoID { get; set; }
        public int? RelatorioPostagemID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public string Complemento { get; set; }
        public bool MaoPropria { get; set; }
        public string Nome { get; set; }
        
        public virtual RelatorioPostagem RelatorioPostagem { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual Municipio Municipio { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioPostagem { get; set; }
        public virtual Usuario UsuarioRecebimento { get; set; }
        public virtual Usuario UsuarioDevolucao { get; set; }

        public virtual ICollection<MotivoDevolucaoAR>  MotivosDevolucaoAR { get; set; }

        public string NumeroARComMascara => string.Format("{0} {1} {2} {3}",
                                                          NumeroAR.Substring(0, 2),
                                                          NumeroAR.Substring(2, 8),
                                                          NumeroAR.Substring(10, 1),
                                                          NumeroAR.Substring(11, 2));

        public bool FoiRecebido => UsuarioRecebimentoID.HasValue;
        public bool FoiDevolvido => UsuarioDevolucaoID.HasValue;
    }
}