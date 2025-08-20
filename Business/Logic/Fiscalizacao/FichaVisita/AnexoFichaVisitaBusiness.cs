namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AnexoFichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly AnexoBusiness _anexoBusiness;
        private readonly FichaVisitaBusiness _fichaVisitaBusiness;

        public List<Anexo> Anexos { get; set; }

        public AnexoFichaVisitaBusiness()
        {
            Anexos = new List<Anexo>();
            _anexoBusiness = new AnexoBusiness();
            _fichaVisitaBusiness = new FichaVisitaBusiness();
        }

        public void InformarAnexo(string nomeArquivo, byte[] arquivo)
        {
            Anexos.Add(new Anexo { NomeArquivo = nomeArquivo, Arquivo = arquivo });
        }

        public void AdicionarAnexo(string nomeBanco)
        {
            if (!_fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID)) return;

            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe a ficha de visita!");
                return;
            }

            if (!Anexos.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um anexo!");
                return;
            }

            foreach (var anexo in Anexos)
            {
                if (!_anexoBusiness.Existe(Entidade.FichaVisitaID, nomeBanco, anexo.NomeArquivo)) continue;

                AdicionarQuebraDeRegra($"Os anexos não foram salvos pois o arquivo {anexo.NomeArquivo} já foi cadastrado!");
                return;
            }

            _anexoBusiness.UsuarioLogado = UsuarioLogado;
            _anexoBusiness.Inserir(Anexos, nomeBanco, typeof(FichaVisita).FullName, Entidade.FichaVisitaID);
            if (!_anexoBusiness.EhValido) AdicionarQuebrasDeRegra(_anexoBusiness.ObterMensagens());

            CarregarAnexos();
        }

        public void RemoverAnexo(Guid id)
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe a ficha de visita!");
                return;
            }

            if (id == Guid.Empty)
            {
                AdicionarQuebraDeRegra("Informe o anexo!");
                return;
            }

            _anexoBusiness.UsuarioLogado = UsuarioLogado;
            _anexoBusiness.Entidade = new Anexo { ArquivoID = id };
            _anexoBusiness.Cancelar();
            EhValido = _anexoBusiness.EhValido;

            if (_anexoBusiness.Entidade != null)
            {
                if (EhValido)
                    AdicionarMensagemDeSucesso($"O anexo {_anexoBusiness.Entidade.NomeArquivo} foi adicionado com sucesso!");
                else
                    AdicionarQuebraDeRegra($"Não foi possível adicionar o anexo {_anexoBusiness.Entidade.NomeArquivo}!");
            }
            else
                AdicionarMensagens(_anexoBusiness.ObterMensagens());

            CarregarAnexos();
        }

        public void CarregarAnexos()
        {
            Entidade.Anexos.AddRange(_anexoBusiness.ObterAnexosSemArquivo(Entidade.FichaVisitaID, typeof(FichaVisita).FullName).ToList());
        }

        public bool PodeEditar(int id)
        {
            EhValido = _fichaVisitaBusiness.PodeEditar(id);
            Entidade = _fichaVisitaBusiness.Entidade;
            AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
            return EhValido;
        }

        public void ObterFichaPorNumeroFichaVisitaMobile(string numeroFichaVisitaMobile)
        {
            Entidade = _fichaVisitaBusiness.ObterFichaPorNumeroFichaVisitaMobile(numeroFichaVisitaMobile);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}