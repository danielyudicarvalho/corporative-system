using System;
using System.Collections.Generic;
using System.Web;

namespace MVC.Sessao
{
    public class TelefoneSessao : IDisposable
    {
        public static TelefoneSessao Sessao
        {
            get
            {
                if (HttpContext.Current.Session["TelefonesTelefoneController"] == null)
                {
                    HttpContext.Current.Session["TelefonesTelefoneController"] = new TelefoneSessao();
                }
                return (TelefoneSessao)(HttpContext.Current.Session["TelefonesTelefoneController"]);
            }
        }

        private List<Domain.Logic.Entities.Cadastro.Telefone> _Telefones;

        public TelefoneSessao()
        {
            _Telefones = new List<Domain.Logic.Entities.Cadastro.Telefone>();
        }

        public List<Domain.Logic.Entities.Cadastro.Telefone> Telefones
        {
            get { return _Telefones ?? new List<Domain.Logic.Entities.Cadastro.Telefone>(); }
            set { _Telefones = value; }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                HttpContext.Current.Session.Remove("TelefoneSessao");
            }
        }
    }
}