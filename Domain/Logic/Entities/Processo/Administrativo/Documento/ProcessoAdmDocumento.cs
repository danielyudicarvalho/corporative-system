namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using AutoInfracao.Julgamento;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using Postagem;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class ProcessoAdmDocumento : BaseEntity
    {
        public ProcessoAdmDocumento() { }

        public ProcessoAdmDocumento(int processoAdministrativoID, string titulo, string texto)
        {
            Titulo = titulo;
            Texto = texto;
            ProcessoAdministrativoID = processoAdministrativoID;
        }

        public ProcessoAdmDocumento(int processoAdministrativoID, string titulo, int documentoID, Anexo anexo)
        {
            ProcessoAdministrativoID = processoAdministrativoID;
            Titulo = titulo;
            DocumentoID = documentoID;
            Anexo = anexo;
        }

        public ProcessoAdmDocumento(int processoAdministrativoID, string titulo, int documentoID, int sumarioAnexoID)
        {
            ProcessoAdministrativoID = processoAdministrativoID;
            Titulo = titulo;
            DocumentoID = documentoID;
            SumarioAnexoID = sumarioAnexoID;
        }

        public ProcessoAdmDocumento(string titulo, DateTime dataCadastro, Documento documento, Anexo anexo, int areCadastroID, int usuarioID)
        {
            Documento = documento;
            DocumentoID = documento.DocumentoID;
            Anexo = anexo;
            Titulo = titulo;
            AreaCadastroID = areCadastroID;
            ConfigurarUsuarioSituacaoDataCadastro(dataCadastro, usuarioID);
        }

        public ProcessoAdmDocumento(string titulo, DateTime dataCadastro, Documento documento, SumarioAnexo sumario, int areCadastroID, int usuarioID)
        {
            Documento = documento;
            DocumentoID = documento.DocumentoID;
            Titulo = titulo;
            AreaCadastroID = areCadastroID;
            ConfigurarUsuarioSituacaoDataCadastro(dataCadastro, usuarioID);
            SumarioAnexo = sumario;
            ConfigurarSumarioAnexoID(sumario.SumarioAnexoID);
        }

        public ProcessoAdmDocumento(string titulo, string texto, int areCadastroID, int usuarioID)
        {
            Titulo = titulo;
            Texto = texto;
            AreaCadastroID = areCadastroID;
            UsuarioCadastroID = usuarioID;
            ConfigurarUsuarioSituacaoDataCadastro(Now, usuarioID);
        }

        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? DocumentoID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public int AreaCadastroID { get; set; }
        public string CodigoVerificador { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }
        public ESituacaoProcessoAdmDocumento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataVisto { get; set; }
        public int? UsuarioAssinadorID { get; set; }
        public DateTime? DataOperacaoAssinatura { get; set; }
        public int? ProcessoAdministrativoOrigemID { get; set; }
        public int? ProcessoAdmDocumentoOrigemID { get; set; }
        public int? ProcessoAdmVolumeID { get; set; }

        public DateTime? DataFinalizacao { get; set; }
        public int? UsuarioFinalizacaoID { get; set; }

        public Anexo Anexo { get; set; }
        public virtual ProcessoAdministrativo Processo { get; set; }
        public virtual ProcessoAdministrativo ProcessoOrigem { get; set; }
        public virtual ProcessoAdmDocumento DocumentoOrigem { get; set; }
        public virtual Documento Documento { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public virtual ProcessoAdmVolume Volume { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Area AreaCadastro { get; set; }
        public virtual Usuario UsuarioFinalizacao { get; set; }

        public virtual ICollection<ProcessoAdmDocumentoMetadado> Metadados { get; set; } = new List<ProcessoAdmDocumentoMetadado>();
        public virtual ICollection<ProcessoAdmControleAssinatura> Assinaturas { get; set; } = new List<ProcessoAdmControleAssinatura>();
        public virtual ICollection<ProcessoAdmDocumentoVersaoArquivo> VersaoArquivos { get; set; } = new List<ProcessoAdmDocumentoVersaoArquivo>();
        public virtual ICollection<ProcessoAdmLogGeracaoPdfDocumento> LogsGeracaoPdf { get; set; } = new List<ProcessoAdmLogGeracaoPdfDocumento>();
        public virtual ICollection<ProcessoAdmDocumentoCiencia> Ciencias { get; set; } = new List<ProcessoAdmDocumentoCiencia>();
        public virtual ICollection<ProcessoAIJulgamentoOficio> OficiosProcessoAI { get; set; } = new List<ProcessoAIJulgamentoOficio>();
        public virtual ICollection<ProcessoAIJulgamento> DecisoesInstanciasProcessoAI { get; set; } = new List<ProcessoAIJulgamento>();
        public virtual ICollection<ProcessoAdmPostagem> PostagensProcessoAdm { get; set; } = new List<ProcessoAdmPostagem>();
        public virtual ICollection<ProcessoAdmDocumento> DocumentosClonados { get; set; } = new List<ProcessoAdmDocumento>();
        public virtual ICollection<ProcessoAdmHistoricoDocumento> HistoricoDocumentos { get; set; } = new List<ProcessoAdmHistoricoDocumento>();
        public virtual ICollection<ProcessoAdmHistoricoDocumento> HistoricoDocumentosAnexados { get; set; } = new List<ProcessoAdmHistoricoDocumento>();
        public virtual ICollection<ProcessoAIJulgamentoInstrucaoTecnica> InstrucoesTecnicasProcessoAI { get; set; } = new List<ProcessoAIJulgamentoInstrucaoTecnica>();

        public IEnumerable<ProcessoAdmControleAssinatura> AssinaturasAtivas => Assinaturas.Where(x => x.SituacaoValorID == ESituacao.ATIVO);
        public IEnumerable<ProcessoAdmControleAssinatura> AssinaturasAtivasAssinadas => AssinaturasAtivas.Where(x => x.DataAssinatura.HasValue);
        public IEnumerable<ProcessoAdmControleAssinatura> AssinaturasAtivasNaoAssinadas => AssinaturasAtivas.Where(x => !x.DataAssinatura.HasValue);
        public IEnumerable<ProcessoAdmDocumentoCiencia> CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia situacao) => Ciencias.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<ProcessoAdmDocumentoCiencia> CienciasAtivasVistadas => CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Where(x => x.DataVisto.HasValue);        

        public bool EhAnexo => string.IsNullOrEmpty(Texto) && ((Documento?.EhAutomatico ?? false) || Metadados.Any());
        public bool PodeSerAlteradoOuFinalizado => SituacaoValorID == ESituacaoProcessoAdmDocumento.PENDENTE;


        public bool PodeConverterEmPdf()
        {
            return !EhAnexo || SumarioAnexo.PodeConverterEmPdf();
        }

        public bool PossuiSolicitacaoAssinaturaAtiva()
        {
            return AssinaturasAtivas.Any();
        }

        public bool PossuiSolicitacaoCienciaAtiva()
        {
            return CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Any();
        }

        public string ObterIdentificacaoParaVisualizacao()
        {
            return !ProcessoAdministrativoOrigemID.HasValue ? $"{Titulo} (Id: {ProcessoAdmDocumentoID})" : $"{Titulo} (Id: {ProcessoAdmDocumentoID} - Id original: {ObterProcessoAdmDocumentoOrigemID().ToString()})";
        }

        public int? ObterProcessoAdmDocumentoOrigemID()
        {
            return ProcessoOrigem?.ObterPorCodigoVerificador(CodigoVerificador)?.ProcessoAdmDocumentoID;
        }
        public bool FoiAssinadoPorTodosUsuarios()
        {
            return AssinaturasAtivas.Any() && AssinaturasAtivas.All(t => t.Assinou);
        }

        internal void AdicionarControleAssinatura(ProcessoAdmControleAssinatura controleAssinatura)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);

            if (controleAssinatura.ValidarSolicitacaoDeAssinatura(this))
            {
                Assinaturas.Add(controleAssinatura);
                DataAssinatura = null;
                return;
            }

            AdicionarQuebrasDeRegra(controleAssinatura.ObterMensagens());
        }

        internal void CancelarControleAssinatura(int processoAdmControleAssinaturaID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            VerificaSeExisteSolicitacaoAssinaturaAtiva(processoAdmControleAssinaturaID);
            if (!EhValido) return;

            var controleAssinatura = Assinaturas.First(x => x.ProcessoAdmControleAssinaturaID == processoAdmControleAssinaturaID);
            controleAssinatura.Cancelar(usuarioID, Processo.AreaAtualID);
            if (controleAssinatura.EhValido) return;

            AdicionarQuebrasDeRegra(controleAssinatura.ObterMensagens());
        }

        internal void AtribuirInformacaoParaAssinatura(ProcessoAdmControleAssinatura processoAdmControleAssinatura, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            VerificaSeExisteSolicitacaoAssinaturaAtiva(processoAdmControleAssinatura.ProcessoAdmControleAssinaturaID);
            if (!EhValido) return;

            var controleAssinatura = Assinaturas.First(x => x.ProcessoAdmControleAssinaturaID == processoAdmControleAssinatura.ProcessoAdmControleAssinaturaID);
            controleAssinatura.AtribuirInformacaoParaAssinatura(processoAdmControleAssinatura.InformacaoAssinatura, usuarioID, Processo.AreaAtualID);
            if (controleAssinatura.EhValido) return;

            AdicionarQuebrasDeRegra(controleAssinatura.ObterMensagens());
        }

        internal void Assinar(int processoAdmControleAssinaturaID, Usuario usuario, Cargo cargo, int grupoAcessoID)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            VerificaSeExisteSolicitacaoAssinaturaAtiva(processoAdmControleAssinaturaID);
            if (!EhValido) return;

            var controleAssinatura = Assinaturas.First(x => x.ProcessoAdmControleAssinaturaID == processoAdmControleAssinaturaID);
            controleAssinatura.Assinar(usuario, cargo, grupoAcessoID);
            if (controleAssinatura.EhValido)
            {
                ConcluirAssinatura(controleAssinatura);
                return;
            }

            AdicionarQuebrasDeRegra(controleAssinatura.ObterMensagens());
        }

        internal void BloquearParaAssinatura(int usuarioID)
        {
            if (!ValidarBloqueioParaAssinatura(usuarioID)) return;

            UsuarioAssinadorID = usuarioID;
            DataOperacaoAssinatura = Now;
        }

        internal void DesbloquearAssinatura()
        {
            UsuarioAssinadorID = null;
            DataOperacaoAssinatura = null;
        }

        internal void InformarSumarioAnexoDaAssinatura(int processoAdmControleAssinaturaID, int sumarioAnexoID)
        {
            VerificaSeExisteSolicitacaoAssinaturaAtiva(processoAdmControleAssinaturaID);

            if (SumarioAnexoID == sumarioAnexoID) AdicionarQuebraDeRegra("O sumário anexo já foi informado!");

            if (!EhValido) return;

            SumarioAnexoID = sumarioAnexoID;
            VersaoArquivos.Add(new ProcessoAdmDocumentoVersaoArquivo(sumarioAnexoID, processoAdmControleAssinaturaID));
        }

        internal void AdicionarMetadado(ProcessoAdmDocumentoMetadado metadado)
        {
            if (metadado.ValidarNovoMetadado(this))
            {
                Metadados.Add(metadado);
                return;
            }

            AdicionarQuebrasDeRegra(metadado.ObterMensagens());
        }

        internal void AtribuirSumarioAnexoID()
        {
            if (!ValidarAtribuicaoSumarioAnexoID()) return;

            ConfigurarSumarioAnexoID(Anexo.SumarioAnexo.SumarioAnexoID);
        }
        public void Excluir(UsuarioLogado usuario)
        {
            if (!ValidarExclusao()) return;

           Excluir(usuario.UsuarioID);
        }

        internal void Excluir(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoProcessoAdmDocumento.EXCLUÍDO) return;

            DataAtualizacao = Now;
            SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void ConfiguraCadastroAnexo()
        {
            Anexo.NomeTabela = typeof(ProcessoAdmDocumento).FullName;
            Anexo.ChavePrimariaTabela = ProcessoAdmDocumentoID;
        }

        internal bool ValidarNovoDocumentoAnexo()
        {
            EstadoValido();

            if (DocumentoID == null || Documento == null)
            {
                AdicionarQuebraDeRegra("Documento não informado!");
                return false;
            }
            if (Anexo == null && SumarioAnexo == null)
                AdicionarQuebraDeRegra("Anexo não informado!");

            if (!TodosMetadadosForamInformados())
                AdicionarQuebraDeRegra("Não foram informados todos os metadados do documento!");

            if(!Documento.EhAutomatico && !Documento.MetadadosObrigatorios.Any())
                AdicionarQuebraDeRegra($"O Documento {Documento.Descricao} não possui metadados obrigatórios. Por favor entre em contato com o Departamento de Tecnologia de Informação do CREA.");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Titulo))
                AdicionarQuebraDeRegra("Informe o título!");

            if (AreaCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe a área de cadastro");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            return EhValido;
        }

        internal void ValidarNovoDocumento()
        {
            EstadoValido();

            if (string.IsNullOrEmpty(Texto)) AdicionarQuebraDeRegra("Informe o Texto!");
        }

        internal void ValidarAlterarDocumento()
        {
            if (string.IsNullOrEmpty(Titulo))
                AdicionarQuebraDeRegra("Informe o título!");

            if (string.IsNullOrEmpty(Texto))
                AdicionarQuebraDeRegra("Informe o Texto!");
        }

        internal bool MetadadoJaCadastrado(ProcessoAdmDocumentoMetadado metadado)
        {
            return Metadados.Any(x => x.MetadadoID == metadado.MetadadoID);
        }

        internal bool AssinaturaJaSolicitada(ProcessoAdmControleAssinatura assinatura)
        {
            return AssinaturasAtivas.Any(x => x.UsuarioDeveAssinarID == assinatura.UsuarioDeveAssinarID);
        }

        internal bool TodosMetadadosForamInformados()
        {
            if (!Documento.MetadadosObrigatorios.Any()) return true;

            return Documento.MetadadosObrigatorios.All(obrigatorio => Metadados.Any(x => x.MetadadoID == obrigatorio.MetadadoID));
        }

        private bool ValidarAtribuicaoSumarioAnexoID()
        {
            if (SumarioAnexoID.HasValue)
                AdicionarQuebraDeRegra("O campo sumário anexo já foi informado!");

            if (Anexo?.SumarioAnexo == null)
                AdicionarQuebraDeRegra("O sumário anexo não foi carregado!");

            return EhValido;
        }

        internal void Alterar(ProcessoAdmDocumento documento, int usuarioID)
        {
            VerificaSeDocumentoPodeSerAlteradoOuFinalizado();
            if (!EhValido) return;

            Texto = documento.Texto;
            Titulo = documento.Titulo;
            AdicionarUsuarioDataAtualizacao(usuarioID);
        }


        internal void AlterarAnexandoDocumento(ProcessoAdmDocumento documento, int usuarioID)
        {
            VerificaSeDocumentoPodeSerAlteradoOuFinalizado();
            if (!EhValido) return;

            Titulo = documento.Titulo;
            Texto = null;
            Documento = documento.Documento;
            DocumentoID = documento.DocumentoID;
            SumarioAnexo = documento.Anexo?.SumarioAnexo;
            ConfigurarSumarioAnexoID(documento.Anexo?.SumarioAnexo?.SumarioAnexoID ?? 0);

            AdicionarUsuarioDataAtualizacao(usuarioID);
        }


        internal void Finalizar(int usuarioID)
        {
            if (!PodeSerAlteradoOuFinalizado)
            {
                AdicionarQuebraDeRegra("O documento não pode ser finalizado!");
                return;
            }

            SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            GerarCodigoVerificador();
            
            DataFinalizacao = Now;
            UsuarioFinalizacaoID = usuarioID;

            AdicionarUsuarioDataAtualizacao(usuarioID);

        }

        internal void VerificaSeDocumentoPodeSerConvertidoEmPdf()
        {
            if (!PodeConverterEmPdf()) AdicionarQuebraDeRegra($"{Titulo} ({ProcessoAdmDocumentoID}) não pode ser convertido em pdf!");
        }


        internal void VerificaSeDocumentoPodeSerAlteradoOuFinalizado()
        {
            if (!PodeSerAlteradoOuFinalizado) AdicionarQuebraDeRegra("O documento não pode ser alterado!");
        }

        public void VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O documento não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeExisteSolicitacaoAssinaturaAtiva(int processoAdmControleAssinaturaID)
        {
            if (AssinaturasAtivas.Any(x => x.ProcessoAdmControleAssinaturaID == processoAdmControleAssinaturaID)) return;

            AdicionarQuebraDeRegra("Solicitação de assinatura não encontrada!");
        }

        internal void VerificaSeCienciaPodeSerSolicitada(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            if (!EhValido) return;

            Processo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!Processo.EhValido)
            {
                AdicionarQuebrasDeRegra(Processo.ObterMensagens());
                return;
            }

            Processo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (Processo.EhValido) return;

            AdicionarQuebrasDeRegra(Processo.ObterMensagens());
        }

        internal void CancelarSolicitacaoDeCienciaEAssinatura(int usuarioID, UsuarioLogado usuarioLogado) 
        {
            if (AssinaturasAtivasNaoAssinadas.Any(a => a.UsuarioDeveAssinarID == usuarioID))
            {
                var controleAssinaturaID = AssinaturasAtivasNaoAssinadas.FirstOrDefault(a => a.UsuarioDeveAssinarID == usuarioID)?.ProcessoAdmControleAssinaturaID;
                CancelarControleAssinatura(controleAssinaturaID.Value, usuarioLogado.UsuarioID);               
            }

            if (CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Any(c => c.UsuarioNotificadoID == usuarioID && !c.DataVisto.HasValue))
            {
                var controleCiencia = CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).First(c => c.UsuarioNotificadoID == usuarioID);
                controleCiencia.Excluir(usuarioLogado);
                if (controleCiencia.EhValido) return;

                AdicionarQuebrasDeRegra(controleCiencia.ObterMensagens());
            }
        }


        internal void AdicionarSolicitacaoCiencia(ProcessoAdmDocumentoCiencia processoAdmDocumentoCiencia)
        {
            processoAdmDocumentoCiencia.ValidarSolicitacaoCiencia(this);
            if (processoAdmDocumentoCiencia.EhValido)
            {
                Ciencias.Add(processoAdmDocumentoCiencia);
                return;
            }

            AdicionarQuebrasDeRegra(processoAdmDocumentoCiencia.ObterMensagens());
        }

        internal void AtribuirDataVistoCiencia()
        {
            if (CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Any() && CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).All(c => c.DataVisto.HasValue))
                DataVisto = CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).OrderBy(c => c.DataVisto).Last().DataVisto;
            else
                DataVisto = null;
        }

        internal ProcessoAdmDocumento Clone()
        {
            var clone = new ProcessoAdmDocumento
            {
                DocumentoID = DocumentoID,
                SumarioAnexoID = SumarioAnexoID,
                SumarioAnexo = SumarioAnexo,
                Titulo = Titulo,
                Texto = Texto,
                AreaCadastroID = AreaCadastroID,
                CodigoVerificador = CodigoVerificador,
                DataAssinatura = DataAssinatura,
                TipoAssinaturaValorID = TipoAssinaturaValorID,
                SituacaoValorID = SituacaoValorID,
                UsuarioCadastroID = UsuarioCadastroID,
                DataCadastro = Now,
                UsuarioAtualizacaoID = UsuarioAtualizacaoID,
                DataAtualizacao = DataAtualizacao,
                DataVisto = DataVisto,
                UsuarioAssinadorID = UsuarioAssinadorID,
                DataOperacaoAssinatura = DataOperacaoAssinatura,
                ProcessoAdministrativoOrigemID = ProcessoAdministrativoID,
                ProcessoAdmDocumentoOrigemID =  ProcessoAdmDocumentoID,
                Metadados = new List<ProcessoAdmDocumentoMetadado>(),
                Assinaturas = new List<ProcessoAdmControleAssinatura>(),
                VersaoArquivos = new List<ProcessoAdmDocumentoVersaoArquivo>(),
                Ciencias = new List<ProcessoAdmDocumentoCiencia>()
            };

            Metadados.ToList().ForEach(metadado => clone.Metadados.Add(metadado.Clone()));
            VersaoArquivos.ToList().ForEach(versao => clone.VersaoArquivos.Add(versao.Clone()));
            AssinaturasAtivas.ToList().ForEach(assinatura => clone.Assinaturas.Add(assinatura.Clone()));
            CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).ToList().ForEach(ciencia => clone.Ciencias.Add(ciencia.Clone()));

            return clone;
        }

        internal void VerificaSeDocumentoFoiAssinado()
        {
            if (FoiAssinadoPorTodosUsuarios()) return;

            AdicionarQuebraDeRegra($"O documento {Titulo} não foi assinado!");
        }

        internal void VerificaSePodeSerVisualizado(UsuarioLogado usuarioLogado)
        {
            if (Processo != null && (Processo.NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || Processo.NivelAcessosAtivos.Any(na => na.UsuarioID == usuarioLogado.UsuarioID))) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não tem permissão para visualizar o documento {Titulo}!");
        }

        private bool ValidarExclusao()
        {
            if (SituacaoValorID == ESituacaoProcessoAdmDocumento.EXCLUÍDO)
            {
                AdicionarMensagem("O documento já foi excluído!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            if (AreaCadastroID != Processo.AreaAtualID)
                AdicionarQuebraDeRegra($"Atualmente o processo administrativo encontra-se na área {Processo.AreaAtual?.Descricao}, para excluir o documento {Titulo} deve-se tramitar para área {AreaCadastro?.Descricao} para que um usuário da mesma efetue a operação!");

            return EhValido;
        }
        private bool ValidarBloqueioParaAssinatura(int usuarioID)
        {
            if (AssinaturasAtivas.All(x => x.UsuarioDeveAssinarID != usuarioID))
                AdicionarQuebraDeRegra("Não existe solicitação para usuário assinar este documento!");

            if (UsuarioAssinadorID.HasValue && UsuarioAssinadorID != usuarioID)
                AdicionarQuebraDeRegra($"Tente efetuar a assinatura deste documento ({Titulo}) mais tarde, pois o mesmo está sendo assinado por outro usuário neste instante!");

            return EhValido;
        }
        private void ConcluirAssinatura(ProcessoAdmControleAssinatura controleAssinatura)
        {
            if (!FoiAssinadoPorTodosUsuarios()) return;

            DataAssinatura = controleAssinatura.DataAssinatura;
            TipoAssinaturaValorID = controleAssinatura.TipoAssinaturaValorID;
        }
        private void ConfigurarUsuarioSituacaoDataCadastro(DateTime dataCadastro, int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = dataCadastro == MinValue ? Now : dataCadastro;
            SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO;
            GerarCodigoVerificador();
        }
        private void ConfigurarSumarioAnexoID(int sumarioAnexoID)
        {
            if (SumarioAnexoID.HasValue) return;

            SumarioAnexoID = sumarioAnexoID;
            VersaoArquivos.Add(new ProcessoAdmDocumentoVersaoArquivo(SumarioAnexoID.Value));
        }

        private void AdicionarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void GerarCodigoVerificador()
        {
            if (!string.IsNullOrEmpty(CodigoVerificador)) return;

            CodigoVerificador = ShortGuid.NewGuid();
        }
    }
}