namespace Domain.Logic.Entities.Cadastro.Noticia
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Arquivo;
    public class Noticia : BaseEntity
    {
        public Noticia()
        {
            Leituras = new List<NoticiaLida>();
            Perfis = new List<Perfil>();
            SituacaoValorID = ESituacaoNoticia.PENDENTE;
        }

        public int NoticiaID { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public ESituacaoNoticia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtivacao { get; set; }
        public int? UsuarioAtivacaoID { get; set; }
        public Anexo Anexo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioAtivacao { get; set; }
        public virtual ICollection<NoticiaLida> Leituras { get; set; }
        public virtual ICollection<Perfil> Perfis { get; set; }

        public bool UsuarioJaLeuNoticia(int usuarioID)
        {
            return Leituras.Any(x => x.UsuarioLeituraID == usuarioID);
        }

        public bool UsuarioPodeLerNoticia(int perfilID)
        {
            return SituacaoValorID == ESituacaoNoticia.ATIVO && Perfis.Any(x => x.PerfilID == perfilID);
        }

        public void Atualizar(Noticia noticia, int usuarioID)
        {
            Titulo = noticia.Titulo;
            Descricao = noticia.Descricao;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void Ativar(int usuarioID)
        {
            if (!ValidarAtivacao()) return;

            if (SituacaoValorID == ESituacaoNoticia.ATIVO) return;

            SituacaoValorID = ESituacaoNoticia.ATIVO;
            DataAtivacao = DateTime.Now;
            UsuarioAtivacaoID = usuarioID;
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoNoticia.CANCELADO) return;

            SituacaoValorID = ESituacaoNoticia.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void RegistrarLeitura(int usuarioID)
        {
            if (UsuarioJaLeuNoticia(usuarioID)) return;

            var noticiaLida = new NoticiaLida(NoticiaID, usuarioID);

            if (!noticiaLida.EstadoValido())
            {
                AdicionarMensagens(noticiaLida.ObterMensagens());
                EhValido = false;
                return;
            }

            Leituras.Add(noticiaLida);
        }

        public void AdicionarPerfil(Perfil perfil)
        {
            if (Perfis.Any(x=>x.PerfilID == perfil.PerfilID))return;

            Perfis.Add(perfil);
        }

        internal void ConfiguraCadastroAnexo()
        {
            Anexo.NomeTabela = ToString();
            Anexo.ChavePrimariaTabela = NoticiaID;
        }

        private bool ValidarAtivacao()
        {
            EstadoValido();

            if (!Perfis.Any())
                AdicionarQuebraDeRegra("É necessário informar ao menos um perfil para ativar a Notícia!");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Titulo))
                AdicionarQuebraDeRegra("Informe o Título da Notícia!");

            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe o Descrição da Notícia!");

            return EhValido;
        }
    }
}
