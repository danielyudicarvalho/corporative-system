using System;
using System.Collections.Generic;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro.Correios;

namespace Core.Logic.Cadastro.Postagem
{
    public class RelatorioPostagem
    {
        public RelatorioPostagem()
        {
            Postagens = new List<ControlePostagem>();
        }

        public int RelatorioPostagemID { get; set; }
        public DateTime DataPostagem { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int ConvenioCorreiosID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual ConvenioCorreios ConvenioCorreios { get; set; }

        public virtual ICollection<ControlePostagem> Postagens { get; set; }        
    }
}
