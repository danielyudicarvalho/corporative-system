namespace Domain.Logic.Entities.Administracao
{
    using Autenticacao;
    using Commons.Util;
    using Architecture;
    using System;
    using ConstantTypes;
    public class ServicoAprovador : BaseEntity
    {
        public ServicoAprovador() { }

        public ServicoAprovador(int areaID, int cargoID, int ordem, int usuarioID)
        {
            AreaID = areaID;
            CargoID = cargoID;
            Ordem = ordem;
            SituacaoValorID = ESituacaoServicoAprovador.ATIVO;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ServicoAprovadorID { get; set; }
        public int ServicoID { get; set; }
        public int AreaID { get; set; }
        public int CargoID { get; set; }
        public int  Ordem { get; set; }
        public ESituacaoServicoAprovador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual  Area Area { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual  Servico Servico { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if(AreaID <= 0)
                AdicionarQuebraDeRegra("Informe a Área!");

            if(CargoID <=0)
                AdicionarQuebraDeRegra("Informe o Cargo!");

            if(Ordem < 0)
                AdicionarQuebraDeRegra("Informe a Ordem!");

            if(SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if(UsuarioCadastroID <=0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if(DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoServicoAprovador situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O serviço não está {situacao.Descricao()}!");
        }

        internal void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoServicoAprovador.CANCELADO) return;

            SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

      
    }
}
