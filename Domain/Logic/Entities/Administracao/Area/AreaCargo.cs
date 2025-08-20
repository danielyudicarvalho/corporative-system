namespace Domain.Logic.Entities.Administracao
{
    using Autenticacao;
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using static System.DateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class AreaCargo : BaseEntity
    {
        public AreaCargo() { }

        internal AreaCargo(int cargoID, int qtdMaxima, int usuarioID)
        {
            ConfigurarCadastro(cargoID, qtdMaxima, usuarioID);
        }

        internal AreaCargo(int cargoID, int qtdMaxima,int areaCargoID, int usuarioID)
        {
            AreaCargoPaiID = areaCargoID;
            ConfigurarCadastro(cargoID, qtdMaxima, usuarioID);
        }


        public int AreaCargoID { get; set; }
        public int AreaID { get; set; }
        public int CargoID { get; set; }
        public int  QtdMaximaCargo { get; set; }
        public int? AreaCargoPaiID { get; set; } 
        public ESituacaoCargo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        //Não mapeado
        public int? CargoPaiID  { get; set; }

        public virtual Area Area { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual AreaCargo AreaCargoPai { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AreaCargo> Filhos { get; set; } = new List<AreaCargo>();


        public bool PossuiFilhosAtivos()
        {
            return Filhos.Any(x => x.SituacaoValorID == ESituacaoCargo.ATIVO);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoCargo situacao)
        {
            if(SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O Cargo não está {situacao.Descricao()}!");
        }
        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoCargo.ATIVO);
            if(!EhValido) return;

            foreach (var filho in Filhos.Where(x=>x.SituacaoValorID == ESituacaoCargo.ATIVO))
                filho.Cancelar(usuarioID);

            SituacaoValorID = ESituacaoCargo.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override bool EstadoValido()
        {
            if(CargoID <=0)
                AdicionarQuebraDeRegra("Informe o Cargo!");

            if(QtdMaximaCargo <=0)
                AdicionarQuebraDeRegra("Informe a quantidade máxima do cargo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            return EhValido;
        }

        private void ConfigurarCadastro(int cargoID, int qtdMaxima, int usuarioID)
        {
            CargoID = cargoID;
            QtdMaximaCargo = qtdMaxima;
            SituacaoValorID = ESituacaoCargo.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}
