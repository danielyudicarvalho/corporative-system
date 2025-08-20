namespace Domain.Logic.Entities.Processo.Administrativo
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Processo.Administrativo;
    using Documento;
    using System;
    using System.Linq;
    public class ProcessoAdmControleAssinatura : BaseEntity
    {
        public ProcessoAdmControleAssinatura() { }

        public ProcessoAdmControleAssinatura(ETipoAssinaturaDocumento tipoAssinatura, int processoAdmDocumentoID)
        {
            ProcessoAdmDocumentoID = processoAdmDocumentoID;
            TipoAssinaturaValorID = tipoAssinatura;
        }

        public ProcessoAdmControleAssinatura(int usuarioID, int usuarioDeveAssinarID, ETipoAssinaturaDocumento tipoAssinatura, int areaCadastroID)
        {
            UsuarioDeveAssinarID = usuarioDeveAssinarID;
            TipoAssinaturaValorID = tipoAssinatura;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacao.ATIVO;
            AreaCadastroID = areaCadastroID;
        }

        public int ProcessoAdmControleAssinaturaID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int UsuarioDeveAssinarID { get; set; }
        public int AreaCadastroID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public int? CargoID { get; set; }
        public string CargoDescricao { get; set; }
        public string AssinadorNome { get; set; }
        public string InformacaoAssinatura { get; set; }
        public ETipoAssinaturaDocumento TipoAssinaturaValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public bool Assinou => SituacaoValorID == ESituacao.ATIVO && DataAssinatura.HasValue;

        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual Area AreaCadastro { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual Usuario UsuarioAssinador { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public ProcessoAdmControleAssinatura Clone()
        {
            return new ProcessoAdmControleAssinatura
            {
                UsuarioDeveAssinarID = UsuarioDeveAssinarID,
                UsuarioAssinador = UsuarioAssinador,
                AreaCadastroID = AreaCadastroID,
                SituacaoValorID = SituacaoValorID,
                DataAssinatura = DataAssinatura,
                CargoID = CargoID,
                CargoDescricao = CargoDescricao,
                AssinadorNome = AssinadorNome,
                TipoAssinaturaValorID = TipoAssinaturaValorID,
                DataCadastro = DataCadastro,
                UsuarioCadastroID = UsuarioCadastroID,
                UsuarioAtualizacaoID = UsuarioAtualizacaoID,
                UsuarioCadastro = UsuarioCadastro,
                DataAtualizacao = DataAtualizacao,
                InformacaoAssinatura = InformacaoAssinatura
            };
        }

        public void Assinar(Usuario usuario, Cargo cargo, int grupoAcessoID)
        {
            if (!ValidarAssinatura(usuario, cargo, grupoAcessoID)) return;

            DataAssinatura = DateTime.Now;
            AssinadorNome = usuario.Nome;
            CargoID = cargo?.CargoID;
            CargoDescricao = cargo?.Nome;
        }

        public void Cancelar(int usuarioID, int areaAtualProcessoID)
        {
            if (!ValidarCancelamento(areaAtualProcessoID)) return;

            SituacaoValorID = ESituacao.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        public void AtribuirInformacaoParaAssinatura(string texto, int usuarioID, int areaAtualProcessoID)
        {
            if (!ValidarAtribuicaoInformacaoAssinatura(areaAtualProcessoID, texto)) return;

            InformacaoAssinatura = texto;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        public bool ValidarSolicitacaoDeAssinatura(ProcessoAdmDocumento documento)
        {
            if (documento == null)
                AdicionarQuebraDeRegra("Informe o documento!");

            EstadoValido();

            if (!EhValido) return false;

            if (!documento.PodeConverterEmPdf())
                AdicionarQuebraDeRegra($"Não é permitido solicitar assinatura por {TipoAssinaturaValorID.Descricao().ToLower()} para documentos diferentes de PDF, imagem, texto ou gerados dentro do processo administrativo!");

            if (documento.AssinaturaJaSolicitada(this))
                AdicionarQuebraDeRegra($"O usuário: {documento.AssinaturasAtivas.First(x => x.UsuarioDeveAssinarID == UsuarioDeveAssinarID).UsuarioAssinador?.Nome } já foi informado para este documento Id: {documento.ProcessoAdmDocumentoID}!");

            if (documento.AssinaturasAtivas.Any(x => x.TipoAssinaturaValorID != TipoAssinaturaValorID))
                AdicionarQuebraDeRegra($"Já existe solicitação de assinatura com tipo diferente de {TipoAssinaturaValorID.Descricao()} para este documento Id: {documento.ProcessoAdmDocumentoID}!");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (UsuarioDeveAssinarID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário que necessita assinar o documento!");

            if (TipoAssinaturaValorID == 0)
                AdicionarQuebraDeRegra("Informe o tipo de assinatura!");

            if (AreaCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe a Área de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            return EhValido;
        }

        private bool ValidarAtribuicaoInformacaoAssinatura(int areaAtualProcessoID, string texto)
        {
            if (string.IsNullOrEmpty(texto))
                AdicionarQuebraDeRegra("Informe o texto com a informação para assinatura!");

            if (!string.IsNullOrEmpty(texto) && texto.Equals(InformacaoAssinatura))
                AdicionarQuebraDeRegra($"O texto ({texto}) já foi informado para assinatura!");

            if (AreaCadastroID != areaAtualProcessoID)
                AdicionarQuebraDeRegra($"Somente usuários da área {AreaCadastro.Descricao} podem atribuir texto para esta solicitação!");

            if (SituacaoValorID == ESituacao.CANCELADO)
                AdicionarQuebraDeRegra("Esta solicitação já foi cancelada!");

            return EhValido;
        }
        private bool ValidarCancelamento(int areaAtualProcessoID)
        {
            if (AreaCadastroID != areaAtualProcessoID)
                AdicionarQuebraDeRegra($"Somente usuários da área {AreaCadastro.Descricao} podem cancelar esta solicitação!");

            if (SituacaoValorID == ESituacao.CANCELADO)
                AdicionarQuebraDeRegra("Esta solicitação já foi cancelada!");

            if (DataAssinatura.HasValue)
                AdicionarQuebraDeRegra("Esta solicitação já foi assinada, portanto não pode ser cancelada!");

            return EhValido;
        }
        private bool ValidarAssinatura(Usuario usuario, Cargo cargo, int grupoAcessoID)
        {
            if (UsuarioDeveAssinarID != usuario.UsuarioID)
                AdicionarQuebraDeRegra($"Usuário: {usuario.Nome} não está autorizado a assinar o documento {Documento.Titulo} !");

            if (string.IsNullOrEmpty(usuario.Nome))
                AdicionarQuebraDeRegra("O nome do usuário assinador não foi informado!");

            if (SituacaoValorID != ESituacao.ATIVO)
                AdicionarQuebraDeRegra("A solicitação de assinatura não está ativa!");

            if (grupoAcessoID != (int)EGrupoAcesso.CREA) return EhValido;

            if (usuario.PessoaFisica.EstaLotadoNoCrea() && (cargo == null || cargo.CargoID == 0))
                AdicionarQuebraDeRegra(
                    $"Para assinatura é necessário informar o cargo pelo quela {usuario.Nome} está assinando!");

            if (cargo != null && !usuario.PessoaFisica.PossuiCargoAtivo(cargo.CargoID))
                AdicionarQuebraDeRegra("O usuáro não possui o cargo informado!");

            return EhValido;
        }
    }
}