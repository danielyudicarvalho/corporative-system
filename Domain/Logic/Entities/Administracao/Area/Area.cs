namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Estrutura;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Diaria.AlcadaAprovacao;
    using GestaoDocumento;
    using Processo.Administrativo;
    using Processo.Administrativo.Postagem;
    using Processo.AutoInfracao;
    using Reuniao.Agenda;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class Area : BaseEntity
    {
        public int AreaID { get; set; }
        public string Sigla { get; set; }
        public string Descricao { get; set; }
        public string Email { get; set; }
        public int? AreaPaiID { get; set; }
        public int MunicipioID { get; set; }
        public bool PermiteTarefaExterna { get; set; }
        public ESituacaoArea SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Area AreaPai { get; set; }
        public virtual Municipio Municipio { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Area> AreasOrigemTarefa { get; set; } = new List<Area>();
        public virtual ICollection<Area> AreasDestinoTarefa { get; set; } = new List<Area>();
        public virtual ICollection<Area> AreasFilhas { get; set; } = new List<Area>();
        public virtual ICollection<PessoaArea> PessoasAreas { get; set; } = new List<PessoaArea>();
        public virtual ICollection<Servico> Servicos { get; set; } = new List<Servico>();
        public virtual ICollection<Servico> ServicosPermitidos { get; set; } = new List<Servico>();
        public virtual ICollection<Tarefa.Tarefa> TarefasOrigem { get; set; } = new List<Tarefa.Tarefa>();
        public virtual ICollection<Tarefa.Tarefa> TarefasDestino { get; set; } = new List<Tarefa.Tarefa>();
        public virtual ICollection<AreaCargo> Cargos { get; set; } = new List<AreaCargo>();
        public virtual ICollection<Valor> ModalidadesCursoValor { get; set; } = new List<Valor>();
        public virtual ICollection<ProcessoAdministrativo> ProcessoAdministrativosOrigem { get; set; } = new List<ProcessoAdministrativo>();
        public virtual ICollection<ProcessoAdministrativo> ProcessoAdministrativosAtual { get; set; } = new List<ProcessoAdministrativo>();
        public virtual ICollection<ProcessoAdministrativo> ProcessoAdministrativosInteressada{ get; set; } = new List<ProcessoAdministrativo>();
        public virtual ICollection<ProcessoAIInstanciaJulgadora> InstanciasJulgadoras { get; set; } = new List<ProcessoAIInstanciaJulgadora>();
        public virtual ICollection<ProcessoAdmPostagem> ProcessoAdmPostagens { get; set; } = new List<ProcessoAdmPostagem>();
        public virtual ICollection<AreaRamal> Ramais { get; set; } = new List<AreaRamal>();
        public virtual ICollection<DiariaAlcadaAprovacao> AlcadasAprovacoes { get; set; } = new List<DiariaAlcadaAprovacao>();
        public virtual ICollection<GeDoc> GeDocs { get; set; } = new List<GeDoc>();
        public virtual ICollection<EstruturaBasica> EstruturasBasicas { get; set; } = new List<EstruturaBasica>();
        public virtual ICollection<AgendaReuniao> AgendaReunioes { get; set; } = new List<AgendaReuniao>();
        public virtual ICollection<ProfissionalSistemaConselheiro> Conselheiros { get; set; } = new List<ProfissionalSistemaConselheiro>();

        public string DescricaoComSigla => $"{Sigla} - {Descricao}{(SituacaoValorID == ESituacaoArea.CANCELADA ? $" ({SituacaoValorID.Descricao()})" : string.Empty)}";
        public IEnumerable<Area> AreasOrigemTarefaAtivas => AreasOrigemTarefa.Where(a => a.SituacaoValorID == ESituacaoArea.ATIVA);
        public IEnumerable<Area> AreasDestinoTarefaAtivas => AreasDestinoTarefa.Where(a => a.SituacaoValorID == ESituacaoArea.ATIVA);
        public IEnumerable<Area> AreasFilhasAtivas => AreasFilhas.Where(a => a.SituacaoValorID == ESituacaoArea.ATIVA);
        public IEnumerable<PessoaArea> PessoasAreasAtivas => PessoasAreas.Where(a => !a.DataFinal.HasValue);
        public IEnumerable<AreaRamal> RamaisAtivos => Ramais.Where(r => r.SituacaoValorID == ESituacaoAreaRamal.ATIVO);
        public IEnumerable<DiariaAlcadaAprovacao> AlcadasAprovacoesAtivas => AlcadasAprovacoes.Where(r => r.SituacaoValorID == ESituacaoDiariaAlcadaAprovacao.ATIVA);
        public IEnumerable<Cargo> CargoComSituacao(ESituacaoCargo situacao) => Cargos.Where(x => x.SituacaoValorID == situacao && x.Cargo.SituacaoValorID == situacao).Select(x => x.Cargo);
        public IEnumerable<EstruturaBasica> EstruturasBasicasAtivas => EstruturasBasicas.Where(x => x.SituacaoValorID == ESituacaoEstruturaBasica.ATIVO);

        public IEnumerable<AreaCargo> ObterAreaCargosAtivos()
        {
            return Cargos.Where(x => x.SituacaoValorID == ESituacaoCargo.ATIVO);
        }


        internal int ObtemQuantidadeMaximaDePessoasPorCargo(int cargoID)
        {
            return Cargos.FirstOrDefault(x => x.CargoID == cargoID && x.SituacaoValorID == ESituacaoCargo.ATIVO)?.QtdMaximaCargo ?? 0;
        }

        internal int ObtemQuantidadeMaximaDePessoasEfetivasPorCargo(int cargoID)
        {
            return Cargos.FirstOrDefault(x => x.CargoID == cargoID && x.CargoPaiID == null && x.SituacaoValorID == ESituacaoCargo.ATIVO)?.QtdMaximaCargo ?? 0;
        }

        internal bool UsuarioEstaLotadoNaArea(int usuarioID)
        {
            return PessoasAreasAtivas.Any(x => x.Pessoa.Usuarios.Any(u => u.UsuarioID == usuarioID));
        }

        internal void VerificaSeUsuarioEstaLotadoNaArea(int usurioID)
        {
            if(UsuarioEstaLotadoNaArea(usurioID)) return;

            AdicionarQuebraDeRegra($"Usuário não pertence a área {Descricao}!");
        }

        internal bool PessoaEstaLotadaNaArea(int pessoaID)
        {
            return PessoasAreasAtivas.Any(x => x.PessoaID == pessoaID);
        }

        internal void AdicionarCargo(int cargoID, int qtdMaxima,int? cargoPaiID, int usuarioID)
        {
            VerificaSeCargoAindaNaoFoiAdicionado(cargoID,cargoPaiID);

            if (!EhValido) return;

            AreaCargo cargo;

            if (cargoPaiID.HasValue)
            {
                var areaCargo = ObterAreaCargosAtivos().LastOrDefault(x => x.CargoID == cargoPaiID.Value);
                if (areaCargo == null)
                {
                    AdicionarQuebraDeRegra("Não foi possível obter o cargo pai!");
                    return;
                }

                cargo = new AreaCargo(cargoID, qtdMaxima,areaCargo.AreaCargoID, usuarioID);
            }
            else
                cargo = new AreaCargo(cargoID, qtdMaxima, usuarioID);

            if (cargo.EstadoValido())
                Cargos.Add(cargo);
            else
                AdicionarQuebrasDeRegra(cargo.ObterMensagens());
        }

        internal void CancelarCargo(int cargoID, int usuarioID)
        {
            var cargo = Cargos.Where(x => x.SituacaoValorID == ESituacaoCargo.ATIVO)
                .FirstOrDefault(x => x.CargoID == cargoID);

            if (cargo == null)
            {
                AdicionarQuebraDeRegra("Cargo não encontrado!");
                return;
            }

            cargo.Cancelar(usuarioID);

            if (cargo.EhValido) return;

            AdicionarQuebrasDeRegra(cargo.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Sigla))
                AdicionarQuebraDeRegra("Obrigatório informar a Sigla!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a Descrição!");

            if (!string.IsNullOrWhiteSpace(Email) && !Email.ValidaEmail())
                AdicionarQuebraDeRegra("O E-mail está inválido!");

            EstadoValidoAreaPrincipal();
            EstadoValidoMunicipio();
            EstadoValidoRamaisAtivos();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        internal void VerificaSePodeSolicitarCiencia()
        {
            VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
            if (!EhValido) return;

            if (PessoasAreas.Any() && PessoasAreasAtivas.Any()) return;

            AdicionarQuebraDeRegra($"A área {Descricao} não possui usuários ativos!");
        }

        public bool PossuiRamalAtivoDuplicado()
        {
            return RamaisAtivos.GroupBy(r => r.Ramal).Any(r => r.Count() > 1);
        }

        public void VerificaSeEstaComSituacao(ESituacaoArea situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A área {Descricao} não está {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeCargoAindaNaoFoiAdicionado(int cargoID, int? cargoPaiID)
        {
            if (Cargos.Any(x => x.SituacaoValorID == ESituacaoCargo.ATIVO && x.CargoID == cargoID && x.CargoPaiID == cargoPaiID))
                AdicionarQuebraDeRegra("O cargo já foi adicionado!");
        }

        internal void VerificaSePossuiCargoAtivo()
        {
            if (CargoComSituacao(ESituacaoCargo.ATIVO).Any()) return;

            AdicionarQuebraDeRegra($"A área {Descricao} não possui nenhum cargo vinculado");
        }

        internal void VerificaSePossuiCargoAtivoDaEstruturaBasica()
        {
            if (CargoComSituacao(ESituacaoCargo.ATIVO).Any(x => x.PertenceEstruturaBasica)) return;

            AdicionarQuebraDeRegra($"A área {Descricao} não possui nenhum cargo vinculado");
        }

        internal void VerificaSePossuiCargoAtivoDaEstruturaBasica(int cargoID)
        {
            if (CargoComSituacao(ESituacaoCargo.ATIVO).Any(x => x.CargoID == cargoID && x.PertenceEstruturaBasica)) return;

            AdicionarQuebraDeRegra($"A área {Descricao} não possui o cargo informado!");
        }

        public override string ToString()
        {
            return DescricaoComSigla;
        }

        private void EstadoValidoAreaPrincipal()
        {
            if (!AreaPaiID.HasValue) return;

            if (AreaPai == null)
                AdicionarQuebraDeRegra("A Área Principal não foi encontrada!");
            else
            {
                if (AreaPaiID == AreaID)
                    AdicionarQuebraDeRegra("Não é permitido informar a mesma área como a área principal!");

                AreaPai.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
                if (AreaPai.EhValido) return;

                EhValido = false;
                AdicionarMensagens(AreaPai.ObterMensagens());
            }
        }
        private void EstadoValidoMunicipio()
        {
            if (MunicipioID <= 0 || Municipio == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Município!");
            else
            {
                Municipio.VerificaSePertenceAoEstado(EUF.MS);
                if (Municipio.EhValido) return;

                EhValido = false;
                AdicionarMensagens(Municipio.ObterMensagens());
            }
        }
        private void EstadoValidoRamaisAtivos()
        {
            if (!RamaisAtivos.Any()) return;

            foreach (var ramal in RamaisAtivos)
            {
                ramal.EstadoValido();
                if (ramal.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(ramal.ObterMensagens());
            }

            if (!PossuiRamalAtivoDuplicado()) return;

            foreach (var ramalDuplicado in RamaisAtivos.GroupBy(r => r.Ramal).Where(r => r.Count() > 1))
            {
                AdicionarQuebraDeRegra($"o ramal {ramalDuplicado.First().Ramal} está duplicado!");
            }
        }
    }
}