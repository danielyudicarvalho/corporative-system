namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using Atendimento;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Financeiro;
    using GestaoDocumento;
    using Ouvidoria;
    using Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class Servico : Auditor
    {
        public int ServicoID { get; set; }
        public int AreaID { get; set; }
        public int HoraPrevistaAtendimento { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool AnexoObrigatorio { get; set; }
        public bool EhServicoInterno { get; set; }
        public bool EhServicoExterno { get; set; }
        public bool EhProfissionalEmpresa { get; set; }
        public bool EhAutomatico { get; set; }
        public bool EhProcessoAdministrativo { get; set; }
        public bool TemMotivo { get; set; }
        public bool EhTarefa { get; set; }
        public bool ExigeEntregaDocumento { get; set; }
        public string Descricao { get; set; }
        public ETipoPessoa? TipoPessoaValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Area Area { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Area> AreasPermitidas { get; set; } = new List<Area>();
        public virtual ICollection<Usuario> UsuariosPermitidos { get; set; } = new List<Usuario>();
        public virtual ICollection<ServicoAnexo> ServicoAnexos { get; set; } = new List<ServicoAnexo>();
        public virtual ICollection<ManifestoTipo> ManifestoTipos { get; set; } = new List<ManifestoTipo>();
        public virtual ICollection<ServicoCriterioCobranca> ServicosCriterioCobranca { get; set; } = new List<ServicoCriterioCobranca>();
        public virtual ICollection<ProcessoAdministrativo> ProcessoAdministrativosServicos { get; set; } = new List<ProcessoAdministrativo>();
        public virtual ICollection<Solicitacao> Solicitacoes { get; set; } = new List<Solicitacao>();
        public virtual ICollection<Titulo> TitulosFinanceiro { get; set; } = new List<Titulo>();
        public virtual ICollection<DocumentoServico> Documentos { get; set; } = new List<DocumentoServico>();
        public virtual ICollection<GeDoc> GeDocs { get; set; } = new List<GeDoc>();
        public virtual ICollection<ServicoAprovador>  Aprovadores { get; set; } = new List<ServicoAprovador>();

        public List<ManifestoTipo> ManifestoTiposAtivos => ManifestoTipos.Where(x => x.SituacaoValorID == ESituacaoManifestoTipo.ATIVO).ToList();
        public IEnumerable<ServicoAnexo> AnexosAtivos => ServicoAnexos.Where(sa => sa.SituacaoValorID == ESituacaoServicoAnexo.ATIVO);

        internal IEnumerable<ServicoAprovador> AprovadoresAtivos =>
            Aprovadores.Where(x => x.SituacaoValorID == ESituacaoServicoAprovador.ATIVO).OrderBy(x=>x.Ordem);

        public string DescricaoTarefaOuProcessoAdmOuSolicitacao => EhTarefa ? "Tarefa" : EhProcessoAdministrativo ? "Processo Adm." : TipoPessoaValorID.HasValue ? $"Solicitação {(TipoPessoaValorID == ETipoPessoa.FÍSICA ? "PF" : "PJ")}" : string.Empty;

        public void VerificaSePodeSerSolicitadoPeloSolicitante(List<EServicoPessoaJuridica> servicosPermitidos, EServicoPessoaJuridica servicoPessoaJuridica, Pessoa pessoa)
        {
            if (servicosPermitidos.Contains(servicoPessoaJuridica)) return;

            AdicionarQuebraDeRegra($"O serviço {servicoPessoaJuridica.Descricao()} não pode ser utilizado pela empresa {pessoa.Nome}!");
        }

        public override string ToString()
        {
            return Descricao;
        }

        internal void ConfigurarCamposInsersao(int usuarioID)
        {
            SituacaoValorID = ESituacao.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }

        public void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        internal void Editar(Servico servico, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);

            if(!EhValido) return;

            AreaID = servico.AreaID;
            HoraPrevistaAtendimento = servico.HoraPrevistaAtendimento;
            AnexoObrigatorio = servico.AnexoObrigatorio;
            EhServicoInterno = servico.EhServicoInterno;
            EhServicoExterno = servico.EhServicoExterno;
            EhProfissionalEmpresa = servico.EhProfissionalEmpresa;
            EhAutomatico = servico.EhAutomatico;
            EhProcessoAdministrativo = servico.EhProcessoAdministrativo;
            TemMotivo = servico.TemMotivo;
            EhTarefa = servico.EhTarefa;
            ExigeEntregaDocumento = servico.ExigeEntregaDocumento;
            Descricao = servico.Descricao;
            TipoPessoaValorID = servico.TipoPessoaValorID;
            UsuariosPermitidos.Clear();
            UsuariosPermitidos = servico.UsuariosPermitidos;
            AreasPermitidas.Clear();
            AreasPermitidas = servico.AreasPermitidas;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacao.CANCELADO) return;

            SituacaoValorID = ESituacao.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O serviço não está {situacao.Descricao()}!");
        }

        internal void VerificaSePertenceAhTarefa()
        {
            if(EhTarefa) return;

            AdicionarQuebraDeRegra($"O serviço {Descricao} não pertênce ao catálogo de tarefas!");
        }

        internal void VerificaSeExisteAprovadorAtivoNaOrdem(int ordem)
        {
            if(AprovadoresAtivos.Any(x=>x.Ordem == ordem))
                AdicionarQuebraDeRegra($"Já existe um arovador para ordem {ordem}!");
        }

        internal void VerificaSeExisteAprovadorAtivoParaAreaECargo(int areaID, int cargoID)
        {
            if (AprovadoresAtivos.Any(x => x.AreaID == areaID && x.CargoID == cargoID))
                AdicionarQuebraDeRegra($"Já existe um arovador para esta área e cargo!");
        }

        internal void AdicionarAprovador(int areaID, int cargoID, int ordem, int usuarioID)
        {
            VerificaSeExisteAprovadorAtivoNaOrdem(ordem);
            VerificaSeExisteAprovadorAtivoParaAreaECargo(areaID,cargoID);
            VerificaSePertenceAhTarefa();

            if (!EhValido)return;

            var aprovador = new  ServicoAprovador(areaID,cargoID,ordem,usuarioID);
            if(aprovador.EstadoValido())
                Aprovadores.Add(aprovador);
            else
                AdicionarQuebrasDeRegra(aprovador.ObterMensagens());
        }

        internal void CancelarAprovador(int servicoAprovadorID, int usuarioID)
        {
            var aprovador = AprovadoresAtivos.FirstOrDefault(x => x.ServicoAprovadorID == servicoAprovadorID);
            if (aprovador == null)
            {
                AdicionarQuebraDeRegra("Aprovador não não encontrado!");
                return;
            }

            aprovador.Cancelar(usuarioID);

            if(aprovador.EhValido) return;

            AdicionarQuebrasDeRegra(aprovador.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição.");

            if (AreaID <= 0)
                AdicionarQuebraDeRegra("Informe a área do serviço.");

            if (HoraPrevistaAtendimento <= 0)
                AdicionarQuebraDeRegra("Informe a quantidade de horas prevista para o atendimento.");

            return EhValido;
        }
    }
}