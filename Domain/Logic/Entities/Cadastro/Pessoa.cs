namespace Domain.Logic.Entities.Cadastro
{
    using Anuidade;
    using Architecture;
    using Atendimento;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Financeiro;
    using Fiscalizacao.FichaVisita;
    using PF;
    using PF.Profissional;
    using PJ;
    using PJ.Empresa;
    using Processo.Administrativo;
    using Processo.AutoInfracao;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Tarefa;
    using static Commons.Util.Util.InscricaoEstadual;
    using static System.DateTime;

    public partial class Pessoa : Auditor
    {
        public int PessoaID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public string NovoEmail { get; protected set; }//Não mapeado
        public ESituacaoPessoa SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AnuidadeAutomaticaAuditoria> LogsGeracaoAnuidade { get; set; } = new List<AnuidadeAutomaticaAuditoria>();
        public virtual ICollection<Solicitacao> Solicitacoes { get; set; } = new List<Solicitacao>();
        public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();
        public virtual ICollection<Telefone> Telefones { get; set; } = new List<Telefone>();
        public virtual ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
        public virtual ICollection<Titulo> TitulosFinanceiro { get; set; } = new List<Titulo>();
        public virtual ICollection<Restricao> Restricoes { get; set; } = new List<Restricao>();
        public virtual ICollection<ResponsavelFichaVisita> ResponsavelFichaVisita { get; set; } = new List<ResponsavelFichaVisita>();
        public virtual ICollection<PessoaLogEmail> LogEmails { get; set; } = new List<PessoaLogEmail>();
        public virtual ICollection<ProcessoAdmInteressado> ProcessosAdmInteressado { get; set; } = new List<ProcessoAdmInteressado>();
        public virtual ICollection<ContaBancaria> ContasBancarias { get; set; } = new List<ContaBancaria>();
        public virtual ICollection<UsuarioWbs> UsuarioWbs { get; set; } = new List<UsuarioWbs>();
        public virtual ICollection<RecuperacaoCredito> RecuperacoesCredito { get; set; } = new List<RecuperacaoCredito>();
        public virtual ICollection<ChavePix> ChavesPix { get; set; } = new List<ChavePix>();
        public virtual ICollection<PessoaAtualizacaoCadastral> AtualizacoesCadastrais { get; set; } = new List<PessoaAtualizacaoCadastral>();
        public virtual ICollection<DividaAtivaTermoConfissao> TermosConfissaoDividaAtiva { get; set; } = new List<DividaAtivaTermoConfissao>();

        public bool EhPessoaCreaOuSistema => new[] { (int)EPessoaRestritaECREA.SISTEMA, (int)EPessoaRestritaECREA.CREA }.Contains(PessoaID);

        public IEnumerable<Solicitacao> SolicitacoesComProtocolo => Solicitacoes.Where(e => e.Protocolo != null);
        public IEnumerable<Solicitacao> SolicitacoesComProcesso => SolicitacoesComProtocolo.Where(e => e.Processo != null && e.Processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO);
        public IEnumerable<Endereco> EnderecosValidos => Enderecos.Where(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO);
        public IEnumerable<Telefone> TelefonesValidos => Telefones.Where(x => x.SituacaoValorID == ESituacaoTelefone.ATIVO);
        public IEnumerable<Restricao> RestricoesAtivas => Restricoes.Where(x => x.SituacaoValorID == ESituacaoRestricao.ATIVO);
        public IEnumerable<PessoaAtualizacaoCadastral> AtualizacoesCadastraisComSituacao(ESituacaoAtualizacaoCadastral situaca) => AtualizacoesCadastrais.Where(x => x.SituacaoValorID == situaca);
        public IQueryable<Endereco> ObterEnderecosValidosMS => EnderecosValidos.Where(x => x.Municipio.UnidadeFederativaID == (int)EUF.MS).AsQueryable();
        public bool ExisteLogPendente => LogEmails.Any(x => x.SituacaoEmailValorID == ESituacaoEmail.PENDENTE);
        public IEnumerable<ProcessoAdmInteressado> ProcessosAdmInteressadoComSituacao(ESituacao situacao) => ProcessosAdmInteressado.Where(x => x.SituacaoValorID == ESituacao.ATIVO);
        public IEnumerable<ContaBancaria> ContasBancariasAtivas => ContasBancarias.Where(e => e.SituacaoValorID == ESituacaoContaBancaria.ATIVA);
        public IEnumerable<DividaAtiva> DividasAtivaValidas => ProcessosAdmInteressado.Where(pai => pai.ProcessoAdministrativo.DividasAtivaValidas.Any()).Select(pai => pai.ProcessoAdministrativo.DividasAtivaValidas.Last());
        public IEnumerable<RecuperacaoCredito> RecuperacoesCreditoAtivas => RecuperacoesCredito.Where(x => x.SituacaoValorID == ESituacaoRecuperacaoCredito.ATIVA);
        public IEnumerable<RecuperacaoCredito> RecuperacoesCreditoAtivasPorTipo(ETipoDividaRecuperacaoCredito tipo) => RecuperacoesCreditoAtivas.Where(x => x.TipoDividaRecuperacaoCreditoValorID == tipo);
        public IEnumerable<RecuperacaoCredito> RecuperacoesCreditoAtivasEmAberto => RecuperacoesCreditoAtivas.Where(x => !x.QuitouTodasAsParcelas || x.ExisteParcelamentoComBaixaManual);
        public IEnumerable<ProcessoAutoInfracao> ProcessosAutoInfracao => ProcessosAdmInteressado.Where(pai => pai.ProcessoAdministrativo.ProcessosAutoInfracao.Any()).Select(pai => pai.ProcessoAdministrativo.ProcessosAutoInfracao.Last());
        public IEnumerable<ChavePix> ChavesPixAtivas => ChavesPix.Where(c => c.SituacaoValorID == ESituacaoChavePix.ATIVA);

        public IEnumerable<DividaAtivaTermoConfissao> TermosDeConfissaoAtivos => TermosConfissaoDividaAtiva.Where(t => t.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO);

        public ContaBancaria ObterUltimaContaBancariaAtiva()
        {
            return ContasBancariasAtivas.LastOrDefault();
        }

        public ChavePix ObterUltimaChavePixAtiva()
        {
            return ChavesPixAtivas.LastOrDefault();
        }

        public ETipoPessoa ObterTipoPessoa()
        {
            switch (this)
            {
                case PessoaFisica _:
                    return ETipoPessoa.FÍSICA;
                case PessoaJuridica _:
                    return ETipoPessoa.JURÍDICA;
                default:
                    return 0;
            }
        }

        public void VerificaSePossuiTermosDeConfissaoEmAtraso()
        {
            if(TermosConfissaoDividaAtiva.Any(t => t.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO && t.PossuiParcelaEmAtraso()))
                AdicionarQuebraDeRegra($"{Nome} Possui Termo De Confissão Dívida Ativa em Aberto!");
        }

        public void VerificaSePossuiEnderecoDoTipo(ETipoEndereco tipo)
        {
            if (EnderecosValidos.All(x => x.TipoEnderecoValorID != tipo))
                AdicionarQuebraDeRegra($"{Nome} Não possui endereço {tipo.Descricao()}!");
        }

        public void VerificaSePossuiEnderecoDeCorrespondencia()
        {
            if (!PossuiEnderecoCorrespondenciaAtivo())
                AdicionarQuebraDeRegra($"{Nome} Não possui endereço de correspondência!");

        }

        public void VerificaSePossuiEnderecoEmMS()
        {
            if (EnderecosValidos.All(x => x.Municipio.UnidadeFederativaID != (int)EUF.MS))
                AdicionarQuebraDeRegra($"{Nome} Não possui endereço no Estado de Mato Grosso do Sul!");
        }

        internal void VerificaSePossuiRestricaoDeAnuidadeAtiva()
        {
            if (Restricoes == null || !Restricoes.Any()) return;

            if (!PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)) return;

            AdicionarQuebraDeRegra($"{Nome} possui restrição de {ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade.Descricao()}!");
        }

        public bool PossuiUsuarioWbs()
        {
            return UsuarioWbs.Any();
        }

        public bool PossuiEnderecoCorrespondenciaAtivo()
        {
            return Enderecos.Any() && EnderecosValidos.Any(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
        }

        public void ValidarCadastroPessoaSimplificada()
        {
            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("O CPF/CNPJ não foi informado!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("A situação não foi informada!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("A o usuário de cadastro não foi informado!");

            ValidarCadastroOuEdicaoPessoaSimplificada();
        }

        public void ValidarEdicaoPessoaSimplificada()
        {
            ValidarCadastroOuEdicaoPessoaSimplificada();
        }

        public void ValidarCadastroPessoa()
        {
            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("O CPF/CNPJ não foi informado!");

            ValidarEmail();

            VerificaSePossuiTelefone();

            if (!PossuiEnderecoCorrespondenciaAtivo())
                AdicionarQuebraDeRegra("Informe ao menos um endereço de correspondência!");
        }
        protected void VerificaSePossuiTelefone()
        {
            if (!TelefonesValidos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um telefone!");
        }

        public Endereco ObterEnderecoPorTipo(ETipoEndereco tipoEndereco)
        {
            return EnderecosValidos.LastOrDefault(x => x.TipoEnderecoValorID == tipoEndereco);
        }

        public Endereco ObterEnderecoCorrespondencia()
        {
            return EnderecosValidos.LastOrDefault(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
        }

        public List<Endereco> ObterEnderecosCorrespondencia()
        {
            return EnderecosValidos.Where(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA).ToList();
        }

        internal void VerificaSePossuiBloqueioDeEmissaoDeCertidao()
        {
            if (!ProcessosAdmInteressadoComSituacao(ESituacao.ATIVO).Any(i => i.ProcessoAdministrativo.ProcessosAutoInfracao.Any(pai => pai.BloquearEmissaoDeCertidao))) return;

            var processosDeAutoDeInfracao = ProcessosAdmInteressadoComSituacao(ESituacao.ATIVO).Where(i => i.ProcessoAdministrativo.ProcessosAutoInfracao.Any(pai => pai.BloquearEmissaoDeCertidao)).Select(x => x.ProcessoAdministrativo.NumeroProtocoloFormatado).ToList();
            var msg = this is EmpresaSistema ? "A empresa" : "O profissional";

            AdicionarQuebraDeRegra($"{msg} {Nome} está com bloqueio de emissão de certidão referente {(processosDeAutoDeInfracao.Count > 1 ? "aos processos" : "ao processo")} {string.Join(", ", processosDeAutoDeInfracao)}!");
        }

        public bool EhEmpresaOuProfissionalDoSistemaConfeaCrea()
        {
            return this is ProfissionalSistema || this is EmpresaSistema;
        }

        public bool EmailPodeSerEditadoPessoaSimplificada()
        {
            return
                !EhPessoaCreaOuSistema && !EhEmpresaOuProfissionalDoSistemaConfeaCrea()
                && new[] { ESituacaoPessoa.PENDENTE, ESituacaoPessoa.ATIVO }.Contains(SituacaoValorID)
                && (!(this is PessoaFisica) || !((PessoaFisica)this).EstaLotadoNoCrea());
        }

        public bool PossuiUsuarioCadastrado()
        {
            return this is PessoaFisica && ((PessoaFisica)this).PossuiUsuario() ||
                   this is PessoaJuridica && ((PessoaJuridica)this).UsuariosAtivos.Any();
        }


        public void ConfigurarParaInserirSimplificado(int usuarioID)
        {
            CpfCnpj = CpfCnpj.RemoveMascara();
            Enderecos.ToList().ForEach(t => t.TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA);
            SituacaoValorID = ESituacaoPessoa.ATIVO;
            ConfigurarCamposParaInsercao(usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoPessoa.ATIVO) return;

            SituacaoValorID = ESituacaoPessoa.ATIVO;
            ConfigurarCamposAtualizacao(usuarioID);
        }

        public void ConfigurarCamposAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void ConfigurarCamposParaInsercao(int usuarioID)
        {
            if (PessoaID != 0) return;

            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            foreach (var telefone in Telefones)
                telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);

            foreach (var endereco in Enderecos)
                endereco.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
        }

        public void ExcluirEndereco(int enderecoID, int usuarioID)
        {
            var endereco = Enderecos.FirstOrDefault(x => x.EnderecoID == enderecoID);
            if (endereco == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o endereço!");
                return;
            }
            endereco.Excluir(usuarioID);
        }

        public void AdicionarEndereco(Endereco endereco, int usuarioID)
        {
            endereco.AtribuirSituacaoUsuarioDataCadastro(usuarioID);

            if (endereco.ValidarNovoEndereco())
            {
                Enderecos.Add(endereco);
                return;
            }

            AdicionarQuebrasDeRegra(endereco.ObterMensagens());
        }

        public bool AdicionarExcluirEnderecos(Pessoa pessoaEdicao, int usuarioID)
        {
            // remove os endereços removidos na edição

            List<int> enderecoIDsRemover = EnderecosValidos.Where(e => pessoaEdicao.Enderecos.All(t => t.EnderecoID != e.EnderecoID)).Select(x => x.EnderecoID).ToList();
            foreach (var enderecoID in enderecoIDsRemover)
            {
                ExcluirEndereco(enderecoID, usuarioID);

                if (EhValido) continue;

                return EhValido;
            }
            // adiciona os novos enderecos
            foreach (var endereco in pessoaEdicao.Enderecos.Where(x => x.EnderecoID == 0))
            {
                AdicionarEndereco(endereco, usuarioID);
                if (EhValido) continue;

                return EhValido;
            }

            return EhValido;
        }

        public bool AdicionarExcluirTelefones(Pessoa pessoaEdicao, int usuarioID)
        {
            // remove os telefones removidos na edição
            List<int> telefonesIDsRemover = TelefonesValidos.Where(x => pessoaEdicao.Telefones.All(t => t.TelefoneID != x.TelefoneID)).Select(x => x.TelefoneID).ToList();
            foreach (var telefoneID in telefonesIDsRemover)
            {
                ExcluirTelefone(telefoneID, usuarioID);
                if (!EhValido)
                    return EhValido;
            }

            // adiciona os novos telefones
            foreach (var telefone in pessoaEdicao.Telefones.Where(x => x.TelefoneID == 0))
                AdicionarTelefone(telefone, usuarioID);

            return EhValido;
        }

        public void AdicionarTelefone(Telefone telefone, int usuarioID)
        {

            telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);

            if (telefone.ValidarNovoTelefone())
            {
                Telefones.Add(telefone);
                return;
            }
            AdicionarQuebrasDeRegra(telefone.ObterMensagens());
        }

        public void ExcluirTelefone(int telefoneID, int usuarioID)
        {
            var telefone = Telefones.FirstOrDefault(x => x.TelefoneID == telefoneID);
            if (telefone == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o telefone!");
                return;
            }
            telefone.Excluir(usuarioID);
        }

        internal void InformarAtualizacaoCadastral(Calendario.Calendario calendatrio, int usuarioID)
        {
            CancelarAtualizacaoCadastralPorCalendario(calendatrio.CalendarioID, usuarioID);
            AdicionarAtualizacaoCadastral(calendatrio, usuarioID);
        }

        public void CancelarContaBancaria(int contaBancariaID, int usuarioID)
        {
            var contaBancaria = ContasBancariasAtivas.FirstOrDefault(c => c.ContaBancariaID == contaBancariaID);
            if (contaBancaria == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a conta bancária!");
                return;
            }

            if (contaBancaria.SituacaoValorID == ESituacaoContaBancaria.CANCELADA)
            {
                AdicionarQuebraDeRegra("A conta bancária já foi cancelada!");
                return;
            }

            contaBancaria.Cancelar(usuarioID);
        }

        public void AdicionarContaBancaria(ContaBancaria contaBancaria, int usuarioID)
        {
            contaBancaria.SituacaoValorID = ESituacaoContaBancaria.ATIVA;
            contaBancaria.DataCadastro = Now;
            contaBancaria.UsuarioCadastroID = usuarioID;

            contaBancaria.EstadoValido();
            if (contaBancaria.EhValido)
            {
                ContasBancarias.Add(contaBancaria);
                return;
            }

            AdicionarQuebrasDeRegra(contaBancaria.ObterMensagens());
        }

        public bool PossuiRestricaoAtiva(ETipoRestricao tipoRestricao)
        {
            return RestricoesAtivas.Any(r => r.Tipos.Any(t=> t.ValorID == tipoRestricao.ToInt16()));
        }

        public Restricao ObterRestricaoPorTipo(ETipoRestricao tipoRestricao)
        {
            return RestricoesAtivas.LastOrDefault(r => r.Tipos.Any(t => t.ValorID == tipoRestricao.ToInt16()));
        }

        private void CancelarAtualizacaoCadastralPorCalendario(int calendarioID, int usuarioID)
        {
            foreach (var atualizacao in AtualizacoesCadastrais.Where(x => x.SituacaoValorID == ESituacaoAtualizacaoCadastral.ATIVO && x.CalendarioID == calendarioID))
            {
                atualizacao.Cancelar(usuarioID);
            }
        }
        private void AdicionarAtualizacaoCadastral(Calendario.Calendario calendatrio, int usuarioID)
        {
            var atualizacaoCadastral = new PessoaAtualizacaoCadastral(calendatrio, EnderecosValidos.ToList(), TelefonesValidos.ToList(), usuarioID);

            if (atualizacaoCadastral.EstadoValido())
                AtualizacoesCadastrais.Add(atualizacaoCadastral);
            else
                AdicionarQuebrasDeRegra(atualizacaoCadastral.ObterMensagens());
        }
        private void ValidarCadastroOuEdicaoPessoaSimplificada()
        {
            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o Nome da pessoa!");

            if (!string.IsNullOrEmpty(Email) || !string.IsNullOrEmpty(NovoEmail))
                ValidarEmail();

            if (EnderecosValidos.Any())
            {
                EnderecosValidos.ToList().ForEach(endereco =>
                {
                    if (!endereco.EstadoValido())
                    {
                        AdicionarQuebrasDeRegra(endereco.ObterMensagens());
                    }
                });
            }

            if (!PossuiEnderecoCorrespondenciaAtivo())
                AdicionarQuebraDeRegra("Informe ao menos um endereço de correspondência!");
        }

        public override string ToString()
        {
            return $"{CpfCnpj.FormatarIeCpfCnpj()} - {Nome}";
        }
    }
}