namespace Domain.Logic.Entities.Atendimento.Certidao.PF
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Cadastro.Arquivo;
    public class CertidaoPessoaFisica : BaseEntity
    {
        public CertidaoPessoaFisica() { }

        public CertidaoPessoaFisica(Processo processoAtendimento, int usuarioID)
        {
            TipoCertidaoPFValorID = ETipoCertidaoPF.Acervo_Técnico_com_registro;
            Processo = processoAtendimento;
            ProcessoID = processoAtendimento?.ProcessoID ?? 0;

            if (processoAtendimento == null) return;

            ProfissionalPessoaID = processoAtendimento.Solicitacao.PessoaID;
            ProfissionalSistema = processoAtendimento.Solicitacao.Pessoa as ProfissionalSistema;

            ((ProcessoPessoaFisica)processoAtendimento).ObterArtsParaGerarCertidao().ForEach(art =>
            {
                //Início da regra inclusa através da tarefa nº 43407
                art.Art.Baixar(usuarioID);
                //Fim da regra inclusa através da tarefa nº 43407

                string restricao = null;
                foreach (var area in processoAtendimento.AreasResponsaveisAtivas)
                {
                    var relato = area.Historico.LastOrDefault(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.Relato.SituacaoRelatoValorID == ESituacaoRelato.DEFERIDO)?.Relato;
                    restricao += relato?.RelatoPessoaFisica?.Itens?.LastOrDefault(x => (!x.SituacaoValorID.HasValue || x.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR) && x.NumeroArt == art.Art.Numero)?.Restricao;
                }

                Cats.Add(new CertidaoAcervoTecnico(art.Art, restricao));
            });

            if (ProfissionalSistema == null) return;

            ConfigurarParaEmissaoDeCAT(usuarioID);
            SituacaoValorID = ESituacaoCertidaoPessoaFisica.PENDENTE;
        }

        public int CertidaoPessoaFisicaID { get; set; }
        public Guid Numero { get; set; }
        public ETipoCertidaoPF TipoCertidaoPFValorID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public string Nome { get; set; }
        public string RG { get; set; }
        public EUF UFRgID { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF UFRegistroValorID { get; set; }
        public string Titulo { get; set; }
        public string Endereco { get; set; }
        public string InformacoesComplementares { get; set; }
        public int? SeloInicial { get; set; }
        public int? SeloFinal { get; set; }
        public ETipoSelo? TipoSeloValorID { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public int UsuarioCadastroID { get; set; }
        public ESituacaoCertidaoPessoaFisica SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? ProcessoID { get; set; }
        public int? ContraprovaCertidaoPessoaFisicaID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public int? CertidaoPessoaFisicaSubstituidaID { get; set; }
        public string MotivoDesatualizacao { get; set; }
        public string Email { get; set; }
        public DateTime? DataEnvio { get; set; }
        public int? UsuarioEnvioID { get; set; }

        public string CertidaoPessoaFisicaIDNumero => CertidaoPessoaFisicaID.ToString().PadLeft(13, '0');
        public bool EstaValida => EhCat || DataValidade.HasValue && DataValidade.Value.Date >= Today;
        public bool EhCat => new[] { ETipoCertidaoPF.Acervo_Técnico_sem_registro, ETipoCertidaoPF.Acervo_Técnico_com_registro }.Contains(TipoCertidaoPFValorID);

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioEnvio { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual CertidaoPessoaFisica CertidaoPessoaFisicaContraprova { get; set; }
        public virtual CertidaoPessoaFisica CertidaoPessoaFisicaSubstituida { get; set; }

        public virtual SumarioAnexo Sumario { get; set; }
        public virtual ICollection<CertidaoAcervoTecnico> Cats { get; set; } = new List<CertidaoAcervoTecnico>();
        public virtual ICollection<ProcessoAdmDocumento> DocumentosAtestado { get; set; } = new List<ProcessoAdmDocumento>();
        public virtual ICollection<TituloCertidaoPessoaFisica> Titulos { get; set; } = new List<TituloCertidaoPessoaFisica>();
        public virtual ICollection<CertidaoPessoaFisicaAnotacaoCurso> Cursos { get; set; } = new List<CertidaoPessoaFisicaAnotacaoCurso>();
        public virtual ICollection<CertidaoPessoaFisica> CertidoesSubstitutas { get; set; } = new List<CertidaoPessoaFisica>();

        public bool PermiteImpressaoRegistroDesatualizada()
        {
            VerificaSeOTipoDaCertidaoEh(ETipoCertidaoPF.Registro_de_Pessoa_Física);

            return EhValido && (SituacaoValorID == ESituacaoCertidaoPessoaFisica.DESATUALIZADA || !EstaValida);
        }


        public bool PodeSubstituir()
        {
            return SituacaoValorID == ESituacaoCertidaoPessoaFisica.ATIVA
                   && TipoCertidaoPFValorID == ETipoCertidaoPF.Acervo_Técnico_com_registro
                   && TipoSeloValorID == ETipoSelo.Digital &&
                   SumarioAnexoID.HasValue &&
                   DocumentosAtestado.Any();
        }

        public bool PodeEnviarEmailCat()
        {
            return PodeSubstituir() && string.IsNullOrEmpty(Email);
        }


        internal void VerificaSeEstaComASituacao(ESituacaoCertidaoPessoaFisica situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A Certidão não está com a situação {situacao.Descricao()}!");
        }

        internal void VerificaSeOTipoDaCertidaoEh(ETipoCertidaoPF tipo)
        {
            if (TipoCertidaoPFValorID == tipo) return;

            AdicionarQuebraDeRegra($"A Certidão não é do tipo {tipo.Descricao()}!");
        }

        internal void VerificaSeNaoEstaVencida()
        {
            if (EstaValida) return;

            AdicionarQuebraDeRegra($"A Certidão venceu em {DataValidade.DateToStr()}!");
        }

        internal void VerificaSePermiteImpressaoCertidaoDeRegistro()
        {
            VerificaSeOTipoDaCertidaoEh(ETipoCertidaoPF.Registro_de_Pessoa_Física);
            VerificaSeNaoEstaVencida();
            VerificaSeEstaComASituacao(ESituacaoCertidaoPessoaFisica.ATIVA);
        }

        internal void VerificaSePermiteImpressaoCertidaoDeRegistroDesatualizada()
        {
            if (PermiteImpressaoRegistroDesatualizada()) return;

            AdicionarQuebraDeRegra("Somente é permitida a impressão de certidão VENCIDA ou DESATUALIZADA!");
        }

        internal bool PermiteImpressaoPorContraProva(CertidaoPessoaFisica contraprova)
        {
            return Equals(contraprova) && contraprova.DataValidade >= DataValidade;
        }

        internal void InformarContraProva(CertidaoPessoaFisica contraprova, int usuarioID)
        {
            if (contraprova.EhValido)
            {
                contraprova.SituacaoValorID = ESituacaoCertidaoPessoaFisica.CONTRAPROVA;
                CertidaoPessoaFisicaContraprova = contraprova;
            }
            else
            {
                MotivoDesatualizacao = contraprova.ObterMensagensPorExtenso();
            }
            InformarSituacaoDesatualizadaUsuarioDataAtualizacao(usuarioID);
        }

        internal void Substituir(int usuarioID) 
        {
            VerificaSePodeSubstituirCatDigital();

            if (!EhValido) return;

            var novaCertidao = Clone();
            novaCertidao.UsuarioCadastroID = usuarioID;

            SituacaoValorID = ESituacaoCertidaoPessoaFisica.SUBSTITUÍDA;
            InformarUsuarioDataAtualizacao(usuarioID);
            CertidoesSubstitutas.Add(novaCertidao);

        }

        internal void SalvarEmail(string email, int usuarioID)
        {
            VerificaSePodeEnviarEmailCatDisponivel();
            
            if (!EhValido) return;

            Email = email;
            UsuarioEnvioID = usuarioID;
            DataEnvio = Now;
        }

        public bool ValidarDesatualizacao()
        {
            if (string.IsNullOrEmpty(MotivoDesatualizacao) && CertidaoPessoaFisicaContraprova == null)
            {
                AdicionarQuebraDeRegra("Motivo desatualização não foi informado!");
                return false;
            }

            if (SituacaoValorID != ESituacaoCertidaoPessoaFisica.DESATUALIZADA)
            {
                AdicionarQuebraDeRegra("Situação desatualizada não foi informada!");
                return false;
            }

            if (!UsuarioAtualizacaoID.HasValue || UsuarioAtualizacaoID <= 0)
            {
                AdicionarQuebraDeRegra("Usuário desatualização não foi informado!");
                return false;
            }

            if (!DataAtualizacao.HasValue || DataAtualizacao == MinValue)
            {
                AdicionarQuebraDeRegra("Data desatualização não foi informada!");
                return false;
            }

            return true;
        }

        internal CertidaoPessoaFisica Clone()
        {
           return  new CertidaoPessoaFisica
            {               
                Numero = Guid.NewGuid(),
                TipoCertidaoPFValorID = TipoCertidaoPFValorID,
                ProfissionalPessoaID = ProfissionalPessoaID,
                Nome = Nome,
                RG = RG,
                UFRgID = UFRgID,
                NumeroRegistro = NumeroRegistro,
                NumeroVisto = NumeroVisto,
                RegistroNacionalProfissional = RegistroNacionalProfissional,
                UFRegistroValorID = UFRegistroValorID,
                Titulo = Titulo,
                Endereco = Endereco,
                InformacoesComplementares = InformacoesComplementares,
                DataRegistro = DataRegistro,
                DataCadastro = DateTime.Now,
                DataValidade = DataValidade,
                SituacaoValorID = ESituacaoCertidaoPessoaFisica.PENDENTE,
                ProcessoID = ProcessoID,
                Cats = Cats.Any() ? Cats.Select(c=>c.Clone()).ToList() : new List<CertidaoAcervoTecnico>(),
                Titulos = Titulos.Any() ? Titulos.Select(c=>c.Clone()).ToList() : new List<TituloCertidaoPessoaFisica>(),
                Cursos = Cursos.Any() ? Cursos.Select(c=>c.Clone()).ToList() : new List<CertidaoPessoaFisicaAnotacaoCurso>(),
            };
        }        


        public override bool EstadoValido()
        {
            if (TipoCertidaoPFValorID <= 0)
                AdicionarQuebraDeRegra("Informe o Tipo da Certidão!");

            if (ProfissionalPessoaID <= 0)
                AdicionarQuebraDeRegra("Informe o Profissional do Sistema!");

            if (string.IsNullOrWhiteSpace(Nome))
                AdicionarQuebraDeRegra("Informe o Nome do Profissional do Sistema!");

            if (string.IsNullOrWhiteSpace(RG))
                AdicionarQuebraDeRegra("Informe o RG do Profissional do Sistema!");

            if (UFRgID <= 0)
                AdicionarQuebraDeRegra("Informe a UF da RG do Profissional do Sistema!");

            if (string.IsNullOrWhiteSpace(NumeroRegistro))
                AdicionarQuebraDeRegra("Informe o Número do Registro do Profissional do Sistema!");

            //if (string.IsNullOrWhiteSpace(RegistroNacionalProfissional))
            //    AdicionarQuebraDeRegra("Informe o RNP do Profissional do Sistema!");

            //if (string.IsNullOrWhiteSpace(NumeroVisto))
            //    AdicionarQuebraDeRegra("Informe o Número do Visto do Profissional do Sistema!");

            if (UFRegistroValorID <= 0)
                AdicionarQuebraDeRegra("Informe a UF do Registro do Profissional do Sistema!");

            if (string.IsNullOrWhiteSpace(Titulo) || !Titulos.Any())
                AdicionarQuebraDeRegra("Informe o(s) Título(s) do Profissional do Sistema!");

            if (string.IsNullOrWhiteSpace(Endereco))
                AdicionarQuebraDeRegra("Informe o Endereço do Profissional do Sistema!");

            if (!EhCat && (!DataValidade.HasValue || DataValidade < Today))
                AdicionarQuebraDeRegra("A Data de Validade não pode ser menor que hoje!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro < Today)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            foreach (var titulo in Titulos)
            {
                if (titulo.EstadoValido()) continue;

                AdicionarQuebraDeRegra($"Título {titulo.Titulo}: {titulo.ObterMensagensPorExtenso()}");
            }

            foreach (var anotacaoCurso in Cursos)
            {
                if (anotacaoCurso.EstadoValido()) continue;

                AdicionarQuebraDeRegra($"Anotação de curso {anotacaoCurso.NomeCurso}: {anotacaoCurso.ObterMensagensPorExtenso()}");
            }

            return EhValido;
        }

        public void VerificaSePodeInformarIntervaloDeSelos(bool ehFuncionarioDoCrea)
        {
            if (!ehFuncionarioDoCrea)
            {
                AdicionarQuebraDeRegra("Usuário não permitido!");
                return;
            }

            if (SituacaoValorID != ESituacaoCertidaoPessoaFisica.PENDENTE)
            {
                AdicionarQuebraDeRegra("A certidão não esta mais PENDENTE!");
                return;
            }

            if (TipoCertidaoPFValorID != ETipoCertidaoPF.Acervo_Técnico_com_registro)
            {
                AdicionarQuebraDeRegra($"A certidão não é do tipo {ETipoCertidaoPF.Acervo_Técnico_com_registro.Descricao()}!");
                return;
            }

            if (Processo.Solicitacao.TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(x => x.Saldo > 0))
                AdicionarQuebraDeRegra("Existe boleto em aberto para a certidão!");
        }


        public void VerificaSePodeGerarCatDigital(List<int> documentosIDs)
        {
            VerificaSeProcessoAdminstrativoFoiGerado();
            
            if(!EhValido) return;

            if (documentosIDs == null || !documentosIDs.Any())
            {
                AdicionarQuebraDeRegra("O documento do atestado não foi selecionado!");
                return;
            }

            if (!documentosIDs.All(c => Processo.ProcessoAdministrativo.Documentos.Any(d => d.ProcessoAdmDocumentoID == c)))
            {
                AdicionarQuebraDeRegra("O documento não pertence ao processo administrativo!");
                return;
            }

            foreach (var documento in Processo.ProcessoAdministrativo.Documentos.Where(d => documentosIDs.Any(_ => _ == d.ProcessoAdmDocumentoID)))
            {
                documento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
                documento.VerificaSeDocumentoPodeSerConvertidoEmPdf();

                if (documento.EhValido) continue;

                AdicionarQuebrasDeRegra(documento.ObterMensagens());
            }
        }

        public void VerificaSeProcessoAdminstrativoFoiGerado()
        {
            if (!Processo.ProcessoAdministrativoID.HasValue)
                AdicionarQuebraDeRegra($"O processo administrativo não foi gerado para certidão nº {CertidaoPessoaFisicaID}!");

        }

        public void VerificaSePodeSalvarMergeCatDigital()
        {
            VerificaSeOTipoDaCertidaoEh(ETipoCertidaoPF.Acervo_Técnico_com_registro);

            if (!DocumentosAtestado.Any())
                AdicionarQuebraDeRegra("Os documentos do atestado não foram informados!");

            VerificaSeEstaComASituacao(ESituacaoCertidaoPessoaFisica.ATIVA);

            if (SumarioAnexoID.HasValue)
                AdicionarQuebraDeRegra("O pdf da cat já foi gerado!");

            if (!SeloInicial.HasValue || !SeloFinal.HasValue)
                AdicionarQuebraDeRegra("O intervalo de selos não foi informado!");

            if (TipoSeloValorID != ETipoSelo.Digital)
                AdicionarQuebraDeRegra("O selo da cat não é digital!");
        }

        internal void VerificaSePodeSubstituirCatDigital()
        {
            VerificaSeOTipoDaCertidaoEh(ETipoCertidaoPF.Acervo_Técnico_com_registro);

            if (!DocumentosAtestado.Any())
                AdicionarQuebraDeRegra("Os documentos do atestado não foram informados!");

            VerificaSeEstaComASituacao(ESituacaoCertidaoPessoaFisica.ATIVA);

            if (!SumarioAnexoID.HasValue)
                AdicionarQuebraDeRegra("O pdf da cat não foi gerado!");

            if (!SeloInicial.HasValue || !SeloFinal.HasValue)
                AdicionarQuebraDeRegra("O intervalo de selos não foi informado!");

            if (TipoSeloValorID != ETipoSelo.Digital)
                AdicionarQuebraDeRegra("O selo da cat não é digital!");

        }

        internal void VerificaSePodeEnviarEmailCatDisponivel()
        {
            VerificaSePodeSubstituirCatDigital();

            if(!string.IsNullOrEmpty(Email))
               AdicionarQuebraDeRegra("O e-mail já foi enviado!");
        }

        public void ConfigurarParaEmissao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            ProfissionalPessoaID = ProfissionalSistema.PessoaID;
            RG = ProfissionalSistema.RG;
            Nome = ProfissionalSistema.Nome;
            UFRgID = ProfissionalSistema.UFRG.Value;
            DataRegistro = ProfissionalSistema.DataRegistro;
            NumeroVisto = ProfissionalSistema.NumeroVisto;
            NumeroRegistro = ProfissionalSistema.NumeroRegistro;
            RegistroNacionalProfissional = ProfissionalSistema.RegistroNacionalProfissional;
            UFRegistroValorID = ProfissionalSistema.UFRegistroID;
            SituacaoValorID = ESituacaoCertidaoPessoaFisica.ATIVA;
            Numero = Guid.NewGuid();

            var endereco = ProfissionalSistema.EnderecosValidos.First(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
            Endereco = $"{endereco.Logradouro} {endereco.Numero}, {endereco.Bairro} {endereco.Municipio.Nome} / {endereco.Municipio.UnidadeFederativa.UF} {endereco.Cep.FormatarCep()}, {endereco.Complemento}";

            ConfigurarTitulosParaEmissao();
            ConfigurarCursosParaEmissao();
        }

        public void ConfigurarParaEmissaoDeCAT(int usuarioID)
        {
            ConfigurarParaEmissao(usuarioID);
            ConfigurarCatsParaEmissao();
        }

        public void EstadoValidoInformarIntervaloDeSelos(int maiorIntervaloDeSelo)
        {
            if (!SeloInicial.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o Selo Inicial!");
                return;
            }

            if (SeloInicial <= 0)
            {
                AdicionarQuebraDeRegra("Selo Inicial inválido!");
                return;
            }

            if (!SeloFinal.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o Selo Final!");
                return;
            }

            if (SeloFinal <= 0)
            {
                AdicionarQuebraDeRegra("Selo Final inválido!");
                return;
            }

            if (SeloFinal < SeloInicial)
            {
                AdicionarQuebraDeRegra("O Selo Final não pode ser menor que o inicial!");
                return;
            }

            if (maiorIntervaloDeSelo >= SeloInicial)
                AdicionarQuebraDeRegra("O intervalo informado já foi utilizado!");
        }

        public void InformarIntervaloDeSelos(int seloInicial, int seloFinal, ETipoSelo tipoSelo, int usuarioID)
        {
            SeloInicial = seloInicial;
            SeloFinal = seloFinal;
            TipoSeloValorID = tipoSelo;
            SituacaoValorID = ESituacaoCertidaoPessoaFisica.ATIVA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void InformarSumarioAnexo(int sumarioAnexoID, int usuarioID)
        {
            SumarioAnexoID = sumarioAnexoID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public bool Equals(CertidaoPessoaFisica certidaoPessoaFisica) =>
            TipoCertidaoPFValorID == certidaoPessoaFisica.TipoCertidaoPFValorID &&
            ProfissionalPessoaID == certidaoPessoaFisica.ProfissionalPessoaID &&
            Nome == certidaoPessoaFisica.Nome &&
            RG == certidaoPessoaFisica.RG &&
            UFRgID == certidaoPessoaFisica.UFRgID &&
            NumeroRegistro == certidaoPessoaFisica.NumeroRegistro &&
            DataRegistro.DateToStr() == certidaoPessoaFisica.DataRegistro.DateToStr() &&
            NumeroVisto == certidaoPessoaFisica.NumeroVisto &&
            RegistroNacionalProfissional == certidaoPessoaFisica.RegistroNacionalProfissional &&
            UFRegistroValorID == certidaoPessoaFisica.UFRegistroValorID &&
            Titulo == certidaoPessoaFisica.Titulo &&
            Endereco == certidaoPessoaFisica.Endereco &&
            InformacoesComplementares == certidaoPessoaFisica.InformacoesComplementares &&
            Titulos.Count == certidaoPessoaFisica.Titulos.Count &&
            Titulos.All(certidaoPessoaFisica.Titulos.Contains) &&
            Cursos.Count == certidaoPessoaFisica.Cursos.Count &&
            Cursos.All(certidaoPessoaFisica.Cursos.Contains);

        public override bool Equals(object obj) => obj is CertidaoPessoaFisica certidaoPessoaFisica && Equals(certidaoPessoaFisica);

        internal void EstadoValidoNovaCertidaoPorProcessoAtendimento()
        {
            if (Processo == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o processo!");
                return;
            }

            if (Processo.CertidoesPF.Any(c => new[] { ESituacaoCertidaoPessoaFisica.ATIVA, ESituacaoCertidaoPessoaFisica.PENDENTE }.Contains(c.SituacaoValorID)))
            {
                AdicionarQuebraDeRegra($"O processo {Processo.Solicitacao.NumeroProtocoloFormatado} já possui certidão gerada!");
                return;
            }

            EstadoValido();
            if (!EhValido) return;

            //TFS 3243
            //ProfissionalSistema.VerificaSePodeEmitirCertidaoSemValidarEstadoValidoDoTitulo();
            ProfissionalSistema.VerificaSePodeEmitirCertidaoSemValidarEstadoValidoDoTituloSemValidarAnuidade();
            if (ProfissionalSistema.EhValido) return;

            AdicionarMensagens(ProfissionalSistema.ObterMensagens());
        }

        private void InformarSituacaoDesatualizadaUsuarioDataAtualizacao(int usuarioID)
        {
            SituacaoValorID = ESituacaoCertidaoPessoaFisica.DESATUALIZADA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }
        private void ConfigurarTitulosParaEmissao()
        {
            if (TipoCertidaoPFValorID == ETipoCertidaoPF.Georreferenciamento)
            {
                Titulo = string.Join(" - ", ProfissionalSistema.TitulosValidos.Where(t => t.PossuiGeorreferenciamento).Select(x => x.DescricaoTitulo));
                Titulos = ProfissionalSistema.TitulosValidos.Where(t => t.PossuiGeorreferenciamento).Select(t => new TituloCertidaoPessoaFisica(t)
                {
                    InstituicaoCampus = t.InstituicaoCursoID.HasValue ? $"{t.InstituicaoCurso.InstituicaoCampus.Instituicao.RazaoSocial} / {t.InstituicaoCurso.InstituicaoCampus.Nome}" : null
                }).ToList();
            }
            else
            {
                Titulo = string.Join(" - ", ProfissionalSistema.TitulosValidos.Select(x => x.DescricaoTitulo));
                Titulos = ProfissionalSistema.TitulosValidos.Select(t => new TituloCertidaoPessoaFisica(t)).ToList();
            }
        }
        private void ConfigurarCatsParaEmissao()
        {
            foreach (var certidaoAcervoTecnico in Cats)
            {
                certidaoAcervoTecnico.EstadoValido();
                if (certidaoAcervoTecnico.EhValido) continue;

                AdicionarQuebrasDeRegra(certidaoAcervoTecnico.ObterMensagens());
            }
        }
        private void ConfigurarCursosParaEmissao()
        {
            Cursos = ProfissionalSistema.CursosAtivos.Select(curso => new CertidaoPessoaFisicaAnotacaoCurso(curso)).ToList();
        }

        public void AdicionarDocumenosDoAtestado(List<int> documentosIDs)
        {
            foreach (var documento in Processo.ProcessoAdministrativo.Documentos.Where(d => documentosIDs.Any(_ => _ == d.ProcessoAdmDocumentoID)))
                DocumentosAtestado.Add(documento);
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

    }
}