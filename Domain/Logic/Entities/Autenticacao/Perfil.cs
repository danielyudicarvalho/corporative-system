namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class Perfil : BaseEntity
    {
        public int PerfilID { get; set; }
        public string Nome { get; set; }
        public ESituacaoPerfil SituacaoID { get; set; }        
        public int Peso { get; set; }
        public EGrupoPerfil GrupoPerfilID { get; set; }
        public bool ValidaHorarioAcesso { get; set; }
        public bool ValidaAfastamento { get; set; }    
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }


        public virtual ICollection<GrupoAcessoPerfil> GrupoAcessoPerfils { get; set; } = new List<GrupoAcessoPerfil>();
        public virtual ICollection<PerfilMetodo> Metodos { get; set; } = new List<PerfilMetodo>();
        public virtual ICollection<Modulo> ModulosAcessoRapido { get; set; } = new List<Modulo>();

        public IEnumerable<PerfilMetodo> MetodosAtivos => Metodos.Where(metodo => metodo.Metodo.SituacaoID == ESituacao.ATIVO);



        public void Editar(Perfil perfil, int usuarioID)
        {
            Nome = perfil.Nome;
            Peso = perfil.Peso;
            GrupoPerfilID = perfil.GrupoPerfilID;
            ValidaAfastamento = perfil.ValidaAfastamento;
            ValidaHorarioAcesso = perfil.ValidaHorarioAcesso;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoID == ESituacaoPerfil.CANCELADO) return;

            SituacaoID = ESituacaoPerfil.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);

            foreach (var grupoAcesso in GrupoAcessoPerfils)
                grupoAcesso.Cancelar(usuarioID);
        }

        public void ConfigurarCadastro(int usuarioID)
        {
            if(PerfilID > 0) return;

            SituacaoID = ESituacaoPerfil.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o nome.");

            if (Peso < 0)
                AdicionarQuebraDeRegra("Informe o peso.");

            if (GrupoPerfilID == 0)
                AdicionarQuebraDeRegra("Informe o grupo perfil.");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoPerfil situacao)
        {
            if (SituacaoID == situacao) return;

            AdicionarQuebraDeRegra($"A situação do perfil {Nome} não é {situacao.Descricao()}");
        }

        public void VerificaSePertenceAoGrupoPerfil(EGrupoPerfil grupoPerfilValorID)
        {
            if (GrupoPerfilID == grupoPerfilValorID) return;

            AdicionarQuebraDeRegra($"O perfil {Nome} não pertence ao grupo {grupoPerfilValorID.Descricao()}");
        }

        public override string ToString()
        {
            return $"{GrupoPerfilID.Descricao()} - {Nome}";
        }
    }
}