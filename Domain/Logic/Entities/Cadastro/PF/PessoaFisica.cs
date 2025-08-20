namespace Domain.Logic.Entities.Cadastro.PF
{
    using Administracao;
    using Autenticacao;
    using Avaliacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Diaria.Solicitacao;
    using Fiscalizacao.Denuncia;
    using Fiscalizacao.FichaVisita;
    using GestaoPessoal.Colaborador;
    using Processo.Administrativo;
    using Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class PessoaFisica : Pessoa
    {
        public PessoaFisica() { }

        public PessoaFisica(ProcessoAdmInteressado interessado)
        {
            CpfCnpj = interessado.CpfCnpj;
            Nome = interessado.Nome;
            Email = interessado.Email;
        }

        public PessoaFisica(string cpf, string nome, string email, int usuarioID)
        {
            CpfCnpj = cpf;
            Nome = nome;
            Email = email;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoPessoa.PENDENTE;
        }

        public string RG { get; set; }
        public EUF? UFRG { get; set; }
        public ETipoEstadoCivil? TipoEstadoCivilID { get; set; }
        public ETipoSexo? TipoSexoID { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Naturalidade { get; set; }
        public int? MunicipioNaturalidadeID { get; set; }
        public int? MunicipioEleitoralID { get; set; }
        public string NomePai { get; set; }
        public string NomeMae { get; set; }
        public EPais? PaisNaturalidadeID { get; set; }
        public EPais? PaisNacionalidadeID { get; set; }
        public ETipoNecessidadeEspecial? TipoNecessidadeEspecialValorID { get; set; }
        public ETipoSanguineo? TipoSanguineoValorID { get; set; }
        public EFatorRH? FatorRHValorID { get; set; }
        public DateTime? DataEmissaoRG { get; set; }
        public int? OrgaoEmissorID { get; set; }
        public string NumeroTituloEleitoral { get; set; }
        public short? ZonaEleitoral { get; set; }
        public short? SecaoEleitoral { get; set; }

        public virtual Municipio MunicipioNaturalidade { get; set; }
        public virtual Municipio MunicipioEleitoral { get; set; }
        public virtual OrgaoEmissor OrgaoEmissor { get; set; }

        public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public virtual ICollection<Colaborador> Colaboradores { get; set; } = new List<Colaborador>();
        public virtual ICollection<FichaVisita> FichasDeVisitasFiscalizadas { get; set; } = new List<FichaVisita>();
        public virtual ICollection<DenunciaFiscalizacao> Denuncias { get; set; } = new List<DenunciaFiscalizacao>();
        public virtual ICollection<PessoaArea> PessoasAreas { get; set; } = new List<PessoaArea>();
        public virtual ICollection<DiariaSolicitacao> Diarias { get; set; } = new List<DiariaSolicitacao>();

        public virtual ICollection<AvaliacaoPessoa> Avaliados { get; set; } = new List<AvaliacaoPessoa>();
        public virtual ICollection<AvaliacaoPessoa> Avaliadores { get; set; } = new List<AvaliacaoPessoa>();

        public IEnumerable<PessoaArea> PessoasAreasValidas => PessoasAreas.Where(pa => !pa.DataFinal.HasValue);
        public IEnumerable<Colaborador> ColaboradoresAtivos => Colaboradores.Where(c => c.SituacaoValorID == ESituacaoColaborador.ATIVO);

        public PessoaArea ObterPessoaArea(int pessoaAreaID)
        {
            return PessoasAreasValidas.FirstOrDefault(x => x.PessoaAreaID == pessoaAreaID);
        }

        public PessoaArea ObterPessoaAreaPorAreaID(int areaID)
        {
            return PessoasAreasValidas.FirstOrDefault(x => x.AreaID == areaID);
        }

        internal DateTime? ObterDataPrevisaoTerminoPorInstanciaJulgadora(int processoAIInstanciaJulgadoraID)
        {
            return PessoasAreasValidas.LastOrDefault(a => a.Area.InstanciasJulgadoras.Any(i =>
                    i.ProcessoAIInstanciaJulgadoraID == processoAIInstanciaJulgadoraID &&
                    i.Cargos.Any(c => c.CargoID == a.CargoID)))
                ?.DataPrevisaoTermino;
        }

        public string Cpf => CpfCnpj;
        public string NomeAbreviado => !string.IsNullOrEmpty(Nome) && Nome.Length > 3 ? Nome.Substring(0, 3).ToUpper() + PessoaID : Nome;
        public int Idade => !DataNascimento.HasValue ? 0 : Now.Month < DataNascimento.Value.Month || Now.Month == DataNascimento.Value.Month && Now.Day < DataNascimento.Value.Day ? Now.Year - DataNascimento.Value.Year - 1 : Now.Year - DataNascimento.Value.Year;
        public bool EhAgenteFiscalDaFiscalizacao => PessoasAreasValidas.Any() && PessoasAreasValidas.Any(pa => pa.CargoID == (int)ECargo.AGENTE_FISCAL);
        public bool EhFuncionarioDoCrea => PessoasAreasValidas.Any();

        public bool PossuiUsuario()
        {
            return Usuarios.Any();
        }

        public bool PossuiUsuarioGrupoAcessoPerfilAtivo()
        {
            return PossuiUsuario() && Usuarios.Any(x => x.UsuarioGrupoAcessoPerfilsAtivos.Any());
        }


        public bool VerificaSeDeveAtualizarCadastroParaSolicitarRegistro()
        {
            ValidarCadastroPessoaFisica();

            return !EhValido && !EhPessoaCreaOuSistema && !EhProfissionalDoSistemaConfeaCrea() &&
                   !Solicitacoes.Any(x => x.Situacoes.Any(s => s.SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO) && x.RegistrosAtivos.Any());

        }

        internal bool EhProfissionalDoSistemaConfeaCrea()
        {
            return this is ProfissionalSistema && ((ProfissionalSistema)this).MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO;
        }

        internal bool EstaLotadoNoCrea()
        {
            return PessoasAreasValidas.Any();
        }

        internal bool PermiteAcessoForaDoExpediente(DateTime data) 
        {
            return ColaboradoresAtivos.Any(c => c.AcessosForaExpediente.Any(a => a.SituacaoValorID == ESituacaoColaboradorAcesso.ATIVO 
                                                && a.DataInicio <= data && a.DataFinal >= data));
        }

        internal bool PossuiCargoAtivo(int cargoID)
        {
            return PessoasAreasValidas.Any(x => x.CargoID == cargoID);
        }

        internal bool EstaLotadoNaArea(int areaID)
        {
            return PessoasAreasValidas.Any(x => x.AreaID == areaID);
        }

        public bool PossuiCargoAtivoNaAreaOuNaAreaFilha(int cargoID, int areaID)
        {
            return PessoasAreasValidas.Any(x => x.CargoID == cargoID && (x.AreaID == areaID || x.Area.AreasFilhas.Any(f => f.AreaID == areaID)));
        }

        internal void VerificaSeEhColaborador()
        {
            if (ColaboradoresAtivos.Any()) return;

            AdicionarQuebraDeRegra($"{Nome} não é colaborador!");
        }

        internal void VerificaSeNaoPossuiAfastamentoValido() 
        {
            if(ColaboradoresAtivos.Any(x=>x.Afastamentos.Any(af=>af.AfastamentoEstaValido())))
                AdicionarQuebraDeRegra($"{Nome} possui um afastamento do tipo ({ColaboradoresAtivos.Last().Afastamentos.First(af=>af.AfastamentoEstaValido()).TipoAfastamento})!");
        }

        internal void VerificaSePossuiCargoAtivo(int cargoID)
        {
            if (PossuiCargoAtivo(cargoID)) return;

            AdicionarQuebraDeRegra($"O usuário {Nome} não possui o cargo informado!");
        }

        internal void VerificaSeEstaVinculadaAArea(Area area)
        {
            if (PessoasAreasValidas.Any(x => x.AreaID == area.AreaID)) return;

            AdicionarQuebraDeRegra($"{Nome} não está vinculado(a) a Área {area?.Descricao}!");
        }

        public void VerificaSeNaoEstaVinculadaNaArea(int areaID, int pessoaAreaID)
        {
            if (PessoasAreasValidas.Any(x => x.AreaID == areaID && x.PessoaAreaID != pessoaAreaID))
                AdicionarQuebraDeRegra($"{Nome} já está vinculado(a) na Área!");
        }

        internal void AtualizarEmailUsuario(int usuarioID)
        {
            if (!PossuiUsuario() || !EmailPodeSerEditadoPessoaSimplificada()) return;

            var usuario = Usuarios.First();
            if (Email.Equals(usuario.Email)) return;

            usuario.AtualizarEmailParaOInformadoNaPessoa(usuarioID);
        }

        public void EditarPessoaSimplificada(PessoaFisica pessoaFisica, int usuarioID)
        {
            Nome = pessoaFisica.Nome;
            //Não editar o e-mail pois manda email de confirmação
            if (!string.IsNullOrEmpty(Email) && !EmailPodeSerEditadoPessoaSimplificada())
                ConfigurarNoveEmailParaValidacao(pessoaFisica);
            else
                Email = pessoaFisica.Email;

            AdicionarExcluirEnderecos(pessoaFisica, usuarioID);
            AdicionarExcluirTelefones(pessoaFisica, usuarioID);
            AtualizarEmailUsuario(usuarioID);
            ConfigurarCamposAtualizacao(usuarioID);
        }

        internal void AtualizarCadastro(PessoaFisica pessoaFisica, int usuarioID)
        {
            ConfigurarNoveEmailParaValidacao(pessoaFisica);

            AdicionarExcluirEnderecos(pessoaFisica, usuarioID);
            AdicionarExcluirTelefones(pessoaFisica, usuarioID);
            AtualizarEmailUsuario(usuarioID);
            ConfigurarCamposAtualizacao(usuarioID);
        }

        public void Editar(PessoaFisica pessoaFisica, int usuarioID)
        {
            //Não editar o e-mail pois manda email de confirmação
            ConfigurarNoveEmailParaValidacao(pessoaFisica);

            Nome = pessoaFisica.Nome;
            NomePai = pessoaFisica.NomePai;
            NomeMae = pessoaFisica.NomeMae;
            RG = pessoaFisica.RG;
            DataEmissaoRG = pessoaFisica.DataEmissaoRG;
            OrgaoEmissorID = pessoaFisica.OrgaoEmissorID;
            UFRG = pessoaFisica.UFRG;
            PaisNacionalidadeID = pessoaFisica.PaisNacionalidadeID;
            PaisNaturalidadeID = pessoaFisica.PaisNaturalidadeID;
            MunicipioNaturalidadeID = pessoaFisica.MunicipioNaturalidadeID;
            Naturalidade = pessoaFisica.Naturalidade;
            DataNascimento = pessoaFisica.DataNascimento;
            TipoSexoID = pessoaFisica.TipoSexoID;
            TipoEstadoCivilID = pessoaFisica.TipoEstadoCivilID;
            TipoSanguineoValorID = pessoaFisica.TipoSanguineoValorID;
            FatorRHValorID = pessoaFisica.FatorRHValorID;
            TipoNecessidadeEspecialValorID = pessoaFisica.TipoNecessidadeEspecialValorID;

            AdicionarExcluirEnderecos(pessoaFisica, usuarioID);
            AdicionarExcluirTelefones(pessoaFisica, usuarioID);
            ConfigurarCamposAtualizacao(usuarioID);
        }

        private void ConfigurarNoveEmailParaValidacao(PessoaFisica pessoaFisica)
        {
            if (Email != pessoaFisica.Email)
                NovoEmail = pessoaFisica.Email;
        }

        internal void VerificaSePossuiUsuarioAtivo()
        {
            if (Usuarios.Any(u => u.SituacaoUsuarioID == ESituacao.ATIVO)) return;

            AdicionarQuebraDeRegra($"{Nome} não possui usuário ativo no sistema!");
        }

        public bool EhCoordenadorDaCamaraOuAdjuntoOuConselheiro(int areID)
        {
            var cargosValidos = new[] { (int)ECargo.COORDENADOR, (int)ECargo.COORDENADOR_ADJUNTO, (int)ECargo.CONSELHEIRO, (int)ECargo.CONSELHEIRO_SUPLENTE };

            return PessoasAreasValidas.Any(x => x.AreaID == areID && cargosValidos.Contains(x.CargoID ?? 0));
        }

        internal void VerificaSeCpfEhValido()
        {
            if (!Cpf.ValidarCPF())
                AdicionarQuebraDeRegra("O CPF está incorreto!");
        }

        public void ValidarPessoaFisicaSimplificada()
        {
            ValidarCadastroPessoaSimplificada();
            VerificaSeCpfEhValido();
        }

        public void ValidarCadastroPessoaFisica()
        {
            ValidarCadastroPessoa();
            if (!EhValido) return;

            VerificaSeCpfEhValido();

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Informe o nome completo!");

            if (string.IsNullOrEmpty(RG))
                AdicionarQuebraDeRegra("Informe o RG!");

            if (!OrgaoEmissorID.HasValue || OrgaoEmissorID <= 0)
                AdicionarQuebraDeRegra("Informe o órgão emissor do RG!");

            if (!UFRG.HasValue || UFRG <= 0)
                AdicionarQuebraDeRegra("Informe a UF do RG!");

            if (!DataNascimento.HasValue || DataNascimento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de nascimento!");
            else if (DataNascimento.Value >= Today)
                AdicionarQuebraDeRegra("A data de nascimento não pode ser superior a data atual!");

            if (string.IsNullOrEmpty(NomePai))
                AdicionarQuebraDeRegra("Informe o nome do pai!");

            if (string.IsNullOrEmpty(NomeMae))
                AdicionarQuebraDeRegra("Informe o nome da mãe!");

            if (!DataEmissaoRG.HasValue || DataEmissaoRG == MinValue)
                AdicionarQuebraDeRegra("Informe a data de emissão do RG!");
            else
            {
                if (DataEmissaoRG > Today)
                    AdicionarQuebraDeRegra("A data de emissão do RG não pode ser superior a data atual!");

                if (DataEmissaoRG < DataNascimento)
                    AdicionarQuebraDeRegra("A data de emissão do RG deve ser maior que a data de nascimento!");
            }

            if (!PaisNacionalidadeID.HasValue || PaisNacionalidadeID <= 0)
                AdicionarQuebraDeRegra("Informe o País de Nacionalidade!");

            if (!PaisNaturalidadeID.HasValue || PaisNaturalidadeID <= 0)
                AdicionarQuebraDeRegra("Informe o País de Naturalidade!");
            else
            {
                if (PaisNaturalidadeID == EPais.Brasil)
                {
                    if (!MunicipioNaturalidadeID.HasValue || MunicipioNaturalidadeID <= 0)
                        AdicionarQuebraDeRegra("Informe a UF e o município de naturalidade!");

                    if (PaisNacionalidadeID != EPais.Brasil)
                        AdicionarQuebraDeRegra("Nacionalidade deve ser brasileira!");
                }
                else if (string.IsNullOrWhiteSpace(Naturalidade))
                    AdicionarQuebraDeRegra("Informe a naturalidade!");
            }

            if (DataNascimento.HasValue && Today.Year - DataNascimento.Value.Year < 16)
                AdicionarQuebraDeRegra("A data de nascimento não pode ser inferior a 16 anos!");

            if (!TipoSexoID.HasValue || TipoSexoID <= 0)
                AdicionarQuebraDeRegra("Informe o sexo!");

            if (!TipoEstadoCivilID.HasValue || TipoEstadoCivilID <= 0)
                AdicionarQuebraDeRegra("Informe o estado civil!");

            if (TipoSanguineoValorID.HasValue && (!FatorRHValorID.HasValue || FatorRHValorID <= 0))
                AdicionarQuebraDeRegra("Informe o fator RH!");

            if (!TipoNecessidadeEspecialValorID.HasValue || TipoNecessidadeEspecialValorID <= 0)
                AdicionarQuebraDeRegra("Informe se possui alguma necessidade especial!");
        }

        internal void AdicionarPessoaArea(PessoaArea pessoaArea, int usuarioID)
        {
            VerificaSeNaoEstaVinculadaNaArea(pessoaArea.AreaID, pessoaArea.AreaID);
            if (!EhValido) return;

            pessoaArea = new PessoaArea(pessoaArea, usuarioID);
            if (pessoaArea.EstadoValido())
                PessoasAreas.Add(pessoaArea);
            else
                AdicionarQuebrasDeRegra(pessoaArea.ObterMensagens());
        }

        internal void AdicionarNaArea(int areaID, int cargoID, DateTime dataInicio, DateTime dataPrevisaoTermino, int usuarioID)
        {
            if (EstaLotadoNaArea(areaID))
            {
                FinalizarPessoaAreaPorAreaID(areaID, usuarioID);
                if (!EhValido) return;
            }

            AdicionarPessoaArea(new PessoaArea(areaID, cargoID, dataInicio, dataPrevisaoTermino), usuarioID);
        }

        internal void EditarPessoaArea(PessoaArea pessoaArea, int usuarioID)
        {
            var pessoaAreaBD = ObterPessoaArea(pessoaArea.PessoaAreaID);
            if (pessoaAreaBD == null)
            {
                AdicionarQuebraDeRegra("Pessoa área não encontrada!");
                return;
            }

            VerificaSeNaoEstaVinculadaNaArea(pessoaArea.AreaID, pessoaArea.PessoaAreaID);
            if (!EhValido) return;

            pessoaAreaBD.Editar(pessoaArea, usuarioID);
            if (pessoaAreaBD.EstadoValido()) return;

            AdicionarQuebrasDeRegra(pessoaAreaBD.ObterMensagens());
        }

        internal void FinalizarPessoaAreaPorAreaID(int areaID, int usuarioID)
        {
            FinalizarPessoaArea(PessoasAreasValidas.LastOrDefault(x => x.AreaID == areaID)?.PessoaAreaID ?? 0, usuarioID);
        }

        internal void FinalizarPessoaArea(int pessoaAreaID, int usuarioID)
        {
            var pessoaAreaBD = ObterPessoaArea(pessoaAreaID);
            if (pessoaAreaBD == null)
            {
                AdicionarQuebraDeRegra("Pessoa área não encontrada!");
                return;
            }
            if (!EhValido) return;

            pessoaAreaBD.Finalizar(Now, usuarioID);
            if (pessoaAreaBD.EhValido) return;

            AdicionarQuebrasDeRegra(pessoaAreaBD.ObterMensagens());
        }

        public string ObterVogalDeAcordoComSexo()
        {
            return !TipoSexoID.HasValue || TipoSexoID == ETipoSexo.MASCULINO ? "o" : "a";
        }

        public override string ToString()
        {
            return $"{Cpf.FormatarCPF()} - {Nome}";
        }
    }
}