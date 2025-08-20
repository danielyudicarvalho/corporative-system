namespace Domain.Logic.Entities.Administracao
{
    using System.Linq;
    using System.Collections.Generic;
    using Diaria;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using System;
    public class ConfiguracaoModulo : BaseEntity
    {
        public int ConfiguracaoModuloID { get; set; }
        public int ModuloID { get; set; }
        public ETipoConfiguracaoModulo TipoValorID { get; set; }
        public decimal? Decimal { get; set; }
        public DateTime? Data { get; set; }
        public string Texto { get; set; }
        public int? Inteiro { get; set; }
        public bool? Logico { get; set; }
        public ESituacaoConfiguracaoModulo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Modulo Modulo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<DiariaMotivo> MotivosDiaria { get; set; } = new List<DiariaMotivo>();


        public IEnumerable<DiariaMotivo> MotivosDiariaAtivos =>
            MotivosDiaria.Where(x => x.SituacaoValorID == ESituacaoDiariaMotivo.ATIVO);


        internal DiariaMotivo ObterUltimoMotivoAtivo()
        {
            return MotivosDiariaAtivos.LastOrDefault();
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}