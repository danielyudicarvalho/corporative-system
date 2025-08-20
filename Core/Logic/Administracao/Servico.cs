using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Administracao
{
    using System.Collections.Generic;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using Financeiro;
    using System.Linq;
    using Ouvidoria;

    public class Servico : Auditor
    {
        public Servico()
        {
            AreasPermitidas = new List<Area>();
            UsuariosPermitidos = new List<Usuario>();
            ServicoAnexos = new List<ServicoAnexo>();
            ManifestoTipos = new List<ManifestoTipo>();
            ServicosCriterioCobranca = new List<ServicoCriterioCobranca>();
        }

        public int ServicoID { get; set; }
        public int AreaID { get; set; }
        public int HoraPrevistaAtendimento { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool AprovacaoGerente { get; set; }
        public bool AprovacaoCamara { get; set; }
        public bool AprovacaoSuperitendente { get; set; }
        public bool AprovacaoPresidente { get; set; }
        public bool AnexoObrigatorio { get; set; }
        public bool EhServicoInterno { get; set; }
        public bool EhServicoExterno { get; set; }
        public bool EhProfissionalEmpresa { get; set; }
        public bool EhAutomatico { get; set; }
        public bool TemMotivo { get; set; }
        public bool EhTarefa { get; set; }
        public string Descricao { get; set; }
        public ETipoPessoa? TipoPessoaValorID { get; set; }

        public virtual Area Area { get; set; }

        public virtual ICollection<Area> AreasPermitidas { get; set; }
        public virtual ICollection<Usuario> UsuariosPermitidos { get; set; }
        public virtual ICollection<ServicoAnexo> ServicoAnexos { get; set; }
        public virtual ICollection<ManifestoTipo> ManifestoTipos { get; set; }
        public virtual ICollection<ServicoCriterioCobranca> ServicosCriterioCobranca { get; set; }

        public List<ManifestoTipo> ManifestoTiposAtivos => ManifestoTipos.Where(x => x.SituacaoValorID == ESituacaoManifestoTipo.ATIVO).ToList();
    }
}