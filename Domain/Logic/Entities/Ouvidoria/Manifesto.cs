namespace Domain.Logic.Entities.Ouvidoria
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Manifesto : Auditor
    {
        public int ManifestoID { get; set; }
        public bool Sigiloso { get; set; }
        public bool Anonimo { get; set; }
        public int? PessoaID { get; set; }
        public string NomeManifestante { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public string Ip { get; set; }
        public EOrigemManifesto OrigemManifestoValorID { get; set; }
        public string NumeroProtocoloInformado { get; set; }
        public long ProtocoloIDManifesto { get; set; }
        public int ServicoIDAssunto { get; set; }
        public int? ManifestoTipoID { get; set; }
        public string DescricaoManifesto { get; set; }
        public DateTime DataPrevisaoResposta { get; set; }
        public ESituacaoManifesto SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public bool? SolicitacaoAtendida { get; set; }
        public string RespostaOuvidoria { get; set; }

        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual ManifestoTipo ManifestoTipo { get; set; }
        public virtual Servico ServicoAssunto { get; set; }
        public virtual Protocolo ProtocoloManifesto { get; set; }
        public virtual Pessoa Pessoa { get; set; }

        public virtual ICollection<Telefone> TelefonesManifestante { get; set; } = new List<Telefone>();
        public virtual ICollection<ManifestoTarefa> ManifestoTarefas { get; set; } = new List<ManifestoTarefa>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        public IEnumerable<Telefone> TelefonesAtivosManifestante => TelefonesManifestante.Where(x => x.SituacaoValorID == ESituacaoTelefone.ATIVO);
        public IEnumerable<ManifestoTarefa> ManifestoTarefasAtivas => ManifestoTarefas?.Where(x => x.SituacaoValorID == ESituacaoManifestoTarefa.ATIVO);
        public bool PodeVincularTarefa => SituacaoValorID == ESituacaoManifesto.AGUARDANDO_TRÂMITE || SituacaoValorID == ESituacaoManifesto.EM_ANDAMENTO;
        public bool PodeDesVincularTarefa => ManifestoTarefasAtivas != null && ManifestoTarefasAtivas.Any() && SituacaoValorID == ESituacaoManifesto.EM_ANDAMENTO;
        public bool PodeEditar => ESituacaoManifesto.AGUARDANDO_TRÂMITE == SituacaoValorID && UsuarioCadastroID.HasValue && UsuarioCadastroID.Value != 0; // manifesto externo não pode ser editado
        public bool PodeFinalizar
        {
            get
            {
                if (SituacaoValorID != ESituacaoManifesto.EM_ANDAMENTO)
                    return false;

                if (ManifestoTarefasAtivas == null || !ManifestoTarefasAtivas.Any())
                    return false;

                if (!ManifestoTarefasAtivas.Any())
                    return false;

                return true;
            }
        }

        public bool PodeVisualizar(UsuarioLogado usuarioLogado)
        {
            return usuarioLogado.PessoaAreas.Any(pa => pa.AreaID == (int)EArea.OUVIDORIA) || (UsuarioCadastroID.HasValue && usuarioLogado.UsuarioID == UsuarioCadastroID);
        }

        public bool TemManifestoTipoAtivoParaSetar
        {
            get
            {
                if (ServicoAssunto == null) return false;

                return ServicoAssunto.ManifestoTiposAtivos.Any();
            }
        }

        public void LimparCamposParaManifestoAnonimo(int usuarioID)
        {
            NomeManifestante = null;
            CpfCnpj = null;
            Email = null;
            PessoaID = null;
            TelefonesAtivosManifestante.ToList().ForEach(t => t.Excluir(usuarioID));
        }
    }
}