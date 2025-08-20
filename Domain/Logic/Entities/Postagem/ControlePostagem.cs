namespace Domain.Logic.Entities.Postagem
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using Cadastro.Correios;
    using Cadastro.Postagem;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using Fiscalizacao.Auto;
    using Processo.Administrativo.Documento;
    using Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ControlePostagem : BaseEntity
    {
        public ControlePostagem() { }

        public ControlePostagem(string numeroAR, bool maoPropria, Endereco endereco, int processoAdmPostagemID, int usuarioID)
        {
            NumeroAR = numeroAR;
            MaoPropria = maoPropria;
            ProcessoAdmPostagemID = processoAdmPostagemID;
            AtribuirUsuarioEDataCadastroAR(Now, usuarioID);

            if (endereco == null) return;

            Cep = endereco.Cep;
            Complemento = endereco.Complemento;
            Numero = endereco.Numero;
            Bairro = endereco.Bairro;
            Logradouro = endereco.Logradouro;
            MunicipioID = endereco.MunicipioID;
            CaixaPostal = endereco.CaixaPostal;
        }

        public int ControlePostagemID { get; set; }
        public string NumeroAR { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public int? ProcessoAdmDocumentoDevolucaoARRecebidoID { get; set; }
        public DateTime DataCadastroAR { get; set; }
        public int UsuarioCadastroARID { get; set; }
        public DateTime? DataPostagem { get; set; }
        public int? UsuarioPostagemID { get; set; }
        public DateTime? DataRecebimento { get; set; }
        public int? UsuarioRecebimentoID { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public int? UsuarioDevolucaoID { get; set; }
        public int? RelatorioPostagemID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public string Complemento { get; set; }
        public bool MaoPropria { get; set; }
        public string Nome { get; set; }
        public string CaixaPostal { get; set; }

        public virtual RelatorioPostagem RelatorioPostagem { get; set; }
        public virtual ProcessoAdmPostagem ProcessoAdmPostagem { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumentoDevolucaoARRecebido { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual Municipio Municipio { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioPostagem { get; set; }
        public virtual Usuario UsuarioRecebimento { get; set; }
        public virtual Usuario UsuarioDevolucao { get; set; }

        public virtual ICollection<MotivoDevolucaoAR> MotivosDevolucaoAR { get; set; } = new List<MotivoDevolucaoAR>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        public string EnderecoCompleto => string.IsNullOrEmpty(CaixaPostal) ? $"{Logradouro} N° {Numero} - {Bairro}, {Municipio?.Nome} - {Municipio?.UnidadeFederativa?.UF}, {Cep.FormatarCep()}" : $"Caixa Postal: {CaixaPostal}, {Municipio?.Nome} - {Municipio?.UnidadeFederativa?.UF}, {Cep.FormatarCep()}";
        public string NumeroARComMascara => $"{NumeroAR.Substring(0, 2)} {NumeroAR.Substring(2, 8)} {NumeroAR.Substring(10, 1)} {NumeroAR.Substring(11, 2)}";
        public bool FoiRecebido => UsuarioRecebimentoID.HasValue;
        public bool FoiDevolvido => UsuarioDevolucaoID.HasValue;
        public bool EhCaixaPostal => !string.IsNullOrEmpty(CaixaPostal);

        internal void AtribuirRelatorioEDataPostagem(RelatorioPostagem relatorio, DateTime dataPostagem, int usuarioID)
        {
            VerificaSePodeInformarPostagem();
            ValidarDataDaPostagemInformada(dataPostagem);
            if (!EhValido) return;

            DataPostagem = dataPostagem;
            UsuarioPostagemID = usuarioID;
            RelatorioPostagem = relatorio;
        }

        internal void AdicionarMotivoDevolucao(MotivoDevolucaoAR motivo)
        {
            if (!ValidaSePodeAdicionarMotivoDevolucaoAR(motivo)) return;

            MotivosDevolucaoAR.Add(motivo);
        }

        internal void ReceberAROuSuaDevolucao(ReceberAR receberAr, int usuarioID)
        {
            VerificaSePodeReceberAROuSuaDevolucao();
            if (!EhValido) return;

            if (receberAr.RecebeuAR)
            {
                DataRecebimento = receberAr.DataRecebimento;
                UsuarioRecebimentoID = usuarioID;
                ValidarRecebimento();
            }
            else
            {
                DataDevolucao = receberAr.DataDevolucao;
                UsuarioDevolucaoID = usuarioID;
                ValidarDevolucao();
            }
        }

        public void VerificaSePodeReceberAROuSuaDevolucao()
        {
            if (FoiRecebido || FoiDevolvido)
                AdicionarQuebraDeRegra($"AR ({NumeroARComMascara}) já foi recebido!");

            if (!DataPostagem.HasValue)
                AdicionarQuebraDeRegra("O AR não possui data da postagem!");
        }

        internal void AtribuirUsuarioEDataCadastroAR(DateTime dataCadastroAR, int usuarioID)
        {
            DataCadastroAR = dataCadastroAR;
            UsuarioCadastroARID = usuarioID;
        }

        internal void AtribuirNome(string nome)
        {
            Nome = nome;
        }

        public override bool EstadoValido()
        {
            ValidarNumeroAR();
            ValidarEndereco();

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Nome não informado!");

            if (UsuarioCadastroARID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro do AR não informado!");

            if (DataCadastroAR == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro do AR não informado!");

            return EhValido;
        }

        public bool ValidarEndereco()
        {
            if (string.IsNullOrEmpty(Cep))
                AdicionarQuebraDeRegra("Informe o CEP!");

            else if (Cep.Length != 8)
                AdicionarQuebraDeRegra("CEP deve conter 8 dígitos!");

            if (MunicipioID == 0)
                AdicionarQuebraDeRegra("Informe o Município!");

            if (EhCaixaPostal)
            {
                if (!string.IsNullOrEmpty(Logradouro))
                    AdicionarQuebraDeRegra("O Logradouro não pode ser informado quando o endereço for de caixa postal!");

                if (!string.IsNullOrEmpty(Numero))
                    AdicionarQuebraDeRegra("O Número não pode ser informado quando o endereço for de caixa postal!");

                if (!string.IsNullOrEmpty(Bairro))
                    AdicionarQuebraDeRegra("O Bairro não pode ser informado quando o endereço for de caixa postal!");

                if (!string.IsNullOrEmpty(Complemento))
                    AdicionarQuebraDeRegra("O Complemento não pode ser informado quando o endereço for de caixa postal!");

                return EhValido;
            }

            if (string.IsNullOrEmpty(Logradouro))
                AdicionarQuebraDeRegra("Informe o Logradouro!");

            if (string.IsNullOrEmpty(Numero))
                AdicionarQuebraDeRegra("Informe o Número!");
            else if (Numero.Length > 20)
                AdicionarQuebraDeRegra("O número deve ter no máximo 20 caracteres!");

            if (string.IsNullOrEmpty(Bairro))
                AdicionarQuebraDeRegra("Informe o Bairro!");

            return EhValido;
        }

        public bool ValidarNumeroAR()
        {
            if (string.IsNullOrEmpty(NumeroAR))
            {
                AdicionarQuebraDeRegra("Informe o Número AR!");
                return false;
            }

            if (NumeroAR.Length != 13)
            {
                AdicionarQuebraDeRegra("Número AR deve possuir 13 caracteres!");
                return false;
            }

            ValidarFormatacaoNumeroAR();
            return EhValido;
        }

        internal void AtribuirProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            ProcessoAdmDocumento = processoAdmDocumento;
            ProcessoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
        }

        internal void AtribuirProcessoAdmDocumentoDevolucaoARRecebido(ProcessoAdmDocumento processoAdmDocumento)
        {
            ProcessoAdmDocumentoDevolucaoARRecebido = processoAdmDocumento;
            ProcessoAdmDocumentoDevolucaoARRecebidoID = processoAdmDocumento.ProcessoAdmDocumentoID;
        }

        public void InformarDevolucaoARRecebido(ReceberAR devolucaoRecebimentoAR, MotivoDevolucaoAR motivo, int usuarioID)
        {
            DataDevolucao = devolucaoRecebimentoAR.DataDevolucao;
            UsuarioDevolucaoID = usuarioID;
            Anexos = new List<Anexo> { devolucaoRecebimentoAR.Anexo };
            MotivosDevolucaoAR.Add(motivo);

            ValidarDevolucaoARRecebido();
        }

        internal string ObterTituloParaAnexarDocumento()
        {
            var titulo = $"AR - {NumeroARComMascara}";

            if (DataRecebimento.HasValue && DataDevolucao.HasValue)
                titulo = $"{titulo} - Devolução após recebimento";

            return titulo;
        }


        internal void VerificaSePodeUtilizarOMesmoNumeroDeAR(ControlePostagem ultimoControlePostagemUtilizado)
        {
            if (!Logradouro.Equals(ultimoControlePostagemUtilizado.Logradouro)
               || !Numero.EhIgual(ultimoControlePostagemUtilizado.Numero)
               || !Bairro.EhIgual(ultimoControlePostagemUtilizado.Bairro)
               || !Cep.EhIgual(ultimoControlePostagemUtilizado.Cep)
               || MunicipioID != ultimoControlePostagemUtilizado.MunicipioID
               || !CaixaPostal.EhIgual(ultimoControlePostagemUtilizado.CaixaPostal))
                AdicionarQuebraDeRegra($"O endereço atual {EnderecoCompleto} não é igual ao endereço do AR que já foi informado {ultimoControlePostagemUtilizado.EnderecoCompleto}!");

            if (MaoPropria != ultimoControlePostagemUtilizado.MaoPropria)
                AdicionarQuebraDeRegra($"A postagem atual o campo mão própria é igual a: {MaoPropria.SimNao()}, já a postagem informada anteriormente é a mão própria  é: {ultimoControlePostagemUtilizado.MaoPropria.SimNao()} ");

            if (Nome.EhIgual(ultimoControlePostagemUtilizado.Nome))
                AdicionarQuebraDeRegra($"O nome do distrinatário na postagem atual é: {Nome} já na postagem informada anteriormente é: {ultimoControlePostagemUtilizado.Nome}!");

            ultimoControlePostagemUtilizado.VerificaSePodeInformarPostagem();

            if(ultimoControlePostagemUtilizado.EhValido) return;

            AdicionarQuebrasDeRegra(ultimoControlePostagemUtilizado.ObterMensagens());
        }

        private void VerificaSePodeInformarPostagem()
        {
            ValidarNumeroAR();

            if (DataPostagem.HasValue)
                AdicionarQuebraDeRegra("Data da postagem já foi informada!");

            if (UsuarioPostagemID.HasValue)
                AdicionarQuebraDeRegra("Usuário de postagem já foi informado!");

            if (RelatorioPostagemID.HasValue)
                AdicionarQuebraDeRegra("Controle de postagem já foi vinculado a um relatório!");
        }
        private bool ValidaSePodeAdicionarMotivoDevolucaoAR(MotivoDevolucaoAR motivo)
        {
            VerificaSePodeReceberAROuSuaDevolucao();

            if (motivo == null)
                AdicionarQuebraDeRegra("Motivo de devolução dos correios não encontrado!");
            else if (MotivosDevolucaoAR.Any(x => x.MotivoDevolucaoARID == motivo.MotivoDevolucaoARID))
                AdicionarQuebraDeRegra($"O motivo {motivo.Descricao} já foi adicionado!");

            return EhValido;
        }
        private void ValidarFormatacaoNumeroAR()
        {
            var duasPrimeirasLetras = NumeroAR.Substring(0, 2);
            var duasUltimasLetras = NumeroAR.Substring(11, 2);
            var parteNumerica = NumeroAR.Substring(2, 9);

            if (!duasPrimeirasLetras.All(char.IsLetter) || !parteNumerica.All(char.IsNumber) || !duasUltimasLetras.All(char.IsLetter))
                AdicionarQuebraDeRegra("Número AR inválido!");
        }
        private void ValidarDevolucao()
        {
            ValidarDevolucaoOuDevolucaoARRecebido();
            if (!EhValido) return;

            if (DataDevolucao < DataPostagem)
                AdicionarQuebraDeRegra("Data da devolução não pode ser menor que a data da postagem!");

            if (MotivosDevolucaoAR == null || !MotivosDevolucaoAR.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um motivo!");
                return;
            }

            if (PossuiMotivoQueDeveSerUnico() && MotivosDevolucaoAR.Count > 1)
                AdicionarQuebraDeRegra($"Não é permitido informar mais de um motivo quando o motivo da devolução for ({EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios.Descricao()})!");
        }
        private void ValidarDevolucaoARRecebido()
        {
            ValidarDevolucaoOuDevolucaoARRecebido();
            if (!EhValido) return;

            if (DataDevolucao < DataRecebimento)
                AdicionarQuebraDeRegra("Data da devolução não pode ser menor que a data do recebimento do AR!");

            if (!Anexos.Any() || Anexos.Any(a => a == null || a.Arquivo.Length == 0))
                AdicionarQuebraDeRegra("Obrigatório informar o anexo!");

            if (MotivosDevolucaoAR.First().MotivoDevolucaoARID != (int)EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR)
                AdicionarQuebraDeRegra($"Não é permitido informar motivo diferente de ({EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR.Descricao()})!");
        }
        private void ValidarDevolucaoOuDevolucaoARRecebido()
        {
            if (!MotivosDevolucaoAR.Any() || MotivosDevolucaoAR.Any(m => m == null))
                AdicionarQuebraDeRegra("Informe ao menos um motivo!");

            if (!DataDevolucao.HasValue)
            {
                AdicionarQuebraDeRegra("Informe a data de devolução!");
                return;
            }

            if (DataDevolucao > Today)
                AdicionarQuebraDeRegra("Data de devolução não pode ser uma data futura!");
        }
        private void ValidarRecebimento()
        {
            if (!DataRecebimento.HasValue)
                AdicionarQuebraDeRegra("Informe a Data de Recebimento!");
            else
            {
                if (DataRecebimento > Today)
                    AdicionarQuebraDeRegra("Data de Recebimento não pode ser uma data futura!");

                if (DataRecebimento < DataPostagem)
                    AdicionarQuebraDeRegra("Data de Recebimento não pode ser menor que a Data da Postagem!");
            }
        }
        private void ValidarDataDaPostagemInformada(DateTime dataPostagem)
        {
            if (dataPostagem == MinValue)
                AdicionarQuebraDeRegra("Informe a Data da Postagem!");
            else if (dataPostagem > Today)
                AdicionarQuebraDeRegra("Data da postagem  não pode ser uma data futura!");
        }
        private bool PossuiMotivoQueDeveSerUnico()
        {
            return MotivosDevolucaoAR.Any() && MotivosDevolucaoAR.Any(m => m.MotivoDevolucaoARID == (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios);
        }
    }
}