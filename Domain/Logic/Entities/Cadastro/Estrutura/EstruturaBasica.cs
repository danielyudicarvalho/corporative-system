namespace Domain.Logic.Entities.Cadastro.Estrutura
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Calendario;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using PF;
    using PF.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Administracao;
    using static System.DateTime;
    public class EstruturaBasica : BaseEntity
    {
        public EstruturaBasica() { }

        public EstruturaBasica(Area area, Calendario calendario, int usuarioID)
        {
            AreaID = area?.AreaID ?? 0;
            Area = area;
            CalendarioID = calendario?.CalendarioID ?? 0;
            Calendario = calendario;
            SituacaoValorID = ESituacaoEstruturaBasica.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int EstruturaBasicaID { get; set; }
        public int AreaID { get; set; }
        public int CalendarioID { get; set; }
        public ESituacaoEstruturaBasica SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Area Area { get; set; }
        public virtual Calendario Calendario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<EstruturaBasicaPessoa> Integrantes { get; set; } = new List<EstruturaBasicaPessoa>();

        public IEnumerable<EstruturaBasicaPessoa> IntegrantesComSituacao (ESituacaoEstruturaBasicaPessoa situacao) =>
            Integrantes.Where(x => x.SituacaoValorID == situacao);

        public IEnumerable<PessoaArea> PessoasAreasAtivas => IntegrantesComSituacao(ESituacaoEstruturaBasicaPessoa.ATIVO).Where(x=> x.PessoaArea.DataFinal == null).Select(a => a.PessoaArea);
        public IEnumerable<PessoaArea> PessoasAreasAtivasParaParticiparDaReuniao => PessoasAreasAtivas.Where(a => a.Cargo.PertenceEstruturaBasica && new[] { ETipoBeneficiario.Conselheiro, ETipoBeneficiario.Presidente }.Contains(a.Cargo.TipoBeneficiarioDiariaValorID));

        public IEnumerable<PessoaArea> ObterPessoasAreasAtivos()
        {
            return  IntegrantesComSituacao(ESituacaoEstruturaBasicaPessoa.ATIVO).Select(x=>x.PessoaArea) ;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoEstruturaBasica situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A estrutura básica não está {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSePessoaJaIntegraAEstrutura(PessoaFisica pessoaFisica)
        {
            if (ObterPessoasAreasAtivos().Any(x => x.PessoaID == pessoaFisica.PessoaID))
                AdicionarQuebraDeRegra($"O {pessoaFisica.Nome} já faz parte da estrura {Area?.Descricao}!");
        }

        internal void AdicionarIntegrante(PessoaFisica pessoaFisica, int cargoID, string numeroDecisao, int usuarioID)
        {
            VerificaSePodeAdicionarIntegrante(pessoaFisica, cargoID);

            if (!EhValido) return;

            pessoaFisica.AdicionarNaArea(AreaID, cargoID, Calendario.DataInicio, Calendario.DataFim, usuarioID);

            if (pessoaFisica.EhValido)
                AdicionarPessoa(numeroDecisao, pessoaFisica.PessoasAreas.Last(), usuarioID);
            else
                AdicionarQuebrasDeRegra(pessoaFisica.ObterMensagens());

            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }



        internal void AdicionarIntegranteSuplente(PessoaFisica pessoaFisica, int estruturaBasicaPessoaID, string numeroDecisao, int usuarioID)
        {

            var integranteEfetifo = Integrantes.FirstOrDefault(x => x.EstruturaBasicaPessoaID == estruturaBasicaPessoaID);
            if (integranteEfetifo == null)
            {
                AdicionarQuebraDeRegra("Integrante efetino não encontrado!");
                return;
            }

            integranteEfetifo.VerificaSePodeInformarSuplente();

            if (!integranteEfetifo.EhValido)
            {
                AdicionarQuebrasDeRegra(integranteEfetifo.ObterMensagens());
                return;
            }

            var cargoID = integranteEfetifo.ObterCargoIdDoSuplente();


            VerificaSePodeAdicionarIntegrante(pessoaFisica, cargoID);

            if (!EhValido) return;

            pessoaFisica.AdicionarNaArea(AreaID, cargoID, Calendario.DataInicio, Calendario.DataFim, usuarioID);

            if (pessoaFisica.EhValido)
                AdicionarPessoa(numeroDecisao, pessoaFisica.PessoasAreas.Last(), usuarioID,integranteEfetifo.EstruturaBasicaPessoaID);
            else
                AdicionarQuebrasDeRegra(pessoaFisica.ObterMensagens());

            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }



        private void AdicionarPessoa(string numeroDecisao, PessoaArea pessoaArea, int usuarioID, int? estruturaBasicaPessoaEfetivaID = null)
        {
            var pessoa = new EstruturaBasicaPessoa(numeroDecisao, pessoaArea, usuarioID, estruturaBasicaPessoaEfetivaID);

            if (pessoa.EstadoValido())
                Integrantes.Add(pessoa);
            else
                AdicionarQuebrasDeRegra(pessoa.ObterMensagens());
        }

        internal void FinalizarIntegrante(int pessoaAreaID, int usuarioID)
        {
            var integrante = Integrantes.LastOrDefault(x => x.PessoaAreaID == pessoaAreaID);
            if (integrante == null)
            {
                AdicionarQuebraDeRegra("Pessoa área não encontrada!");
                return;
            }

            integrante.Finalizar(usuarioID);
            if (integrante.EhValido)
            {
                InformarUsuarioDataAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(integrante.ObterMensagens());
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoEstruturaBasica.ATIVO);
            if (!EhValido) return;

            foreach (var pessoa in Integrantes.Where(x=>x.SituacaoValorID == ESituacaoEstruturaBasicaPessoa.ATIVO))
            {
                pessoa.Finalizar(usuarioID);
                if (pessoa.EhValido) continue;

                AdicionarQuebrasDeRegra(pessoa.ObterMensagens());
            }
            if (!EhValido) return;

            SituacaoValorID = ESituacaoEstruturaBasica.CANCELADA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            ValidarArea();
            ValidarCalendario();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        private void ValidarArea()
        {
            if (AreaID <= 0 || Area == null)
            {
                AdicionarQuebraDeRegra("Informe a Área!");
                return;
            }

            Area.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
            Area.VerificaSePossuiCargoAtivoDaEstruturaBasica();
            if (Area.EhValido) return;

            AdicionarQuebrasDeRegra(Area.ObterMensagens());
        }
        private void ValidarCalendario()
        {
            if (CalendarioID <= 0 || Calendario == null)
            {
                AdicionarQuebraDeRegra("Informe o Calendário!");
                return;
            }

            Calendario.VerificaSeEstaComASituacao(ESituacaoCalendario.ATIVO);
            Calendario.VerificaSeEstaVigente();
            Calendario.VerificaSeEhDoTipo(new[] { ETipoCalendario.Permanente, ETipoCalendario.Provisório });
            if (Calendario.EhValido) return;

            AdicionarQuebrasDeRegra(Calendario.ObterMensagens());
        }
        private void VerificaSePodeAdicionarIntegrante(PessoaFisica pessoaFisica, int cargoID)
        {
            VerificaSeEstaComSituacao(ESituacaoEstruturaBasica.ATIVO);
            if (pessoaFisica == null)
            {
                AdicionarQuebraDeRegra("Informe o profissional!");
                return;
            }

            Area.VerificaSePossuiCargoAtivoDaEstruturaBasica(cargoID);
            Area.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
            if (!Area.EhValido)
            {
                AdicionarQuebrasDeRegra(Area.ObterMensagens());
                return;
            }

            VerificaSePessoaJaIntegraAEstrutura(pessoaFisica);
            VerificaSePessoaPodeOcuparCargo(pessoaFisica, cargoID);
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void VerificaSePessoaPodeOcuparCargo(PessoaFisica pessoaFisica, int cargoID)
        {
            var cargo = Area.ObterAreaCargosAtivos().FirstOrDefault(x => x.CargoID == cargoID && x.CargoPaiID == null)?.Cargo;
            if (cargo == null)
            {
                AdicionarQuebraDeRegra($"O Cargo informado não foi encontrado vinculado a {Area.DescricaoComSigla}!");
                return;
            }

            if (IntegrantesComSituacao(ESituacaoEstruturaBasicaPessoa.ATIVO).Count(c=>c.EhEfetivo && c.PessoaArea?.CargoID == cargoID) == Area.ObtemQuantidadeMaximaDePessoasEfetivasPorCargo(cargoID))
            {
                AdicionarQuebraDeRegra($"A quantidade máxima de {Area.ObtemQuantidadeMaximaDePessoasEfetivasPorCargo(cargoID)} pessoa(s) para o cargo {cargo.Nome} na {Area.DescricaoComSigla} já excedeu!");
                return;
            }

            pessoaFisica.VerificaSeEhColaborador();
            if (!pessoaFisica.EhValido)
            {
                AdicionarQuebrasDeRegra(pessoaFisica.ObterMensagens());
                return;
            }

            if (!(pessoaFisica is ProfissionalSistema) && (cargo.RequerRegistroCREA || cargo.TipoBeneficiarioDiariaValorID == ETipoBeneficiario.Conselheiro))
            {
                AdicionarQuebraDeRegra($"Para ocupar o cargo {cargo.Nome} é necessário possuir registro no sistema CONFEA/CREA!");
                return;
            }

            if (cargo.TipoBeneficiarioDiariaValorID != ETipoBeneficiario.Conselheiro || !(pessoaFisica is ProfissionalSistema profissional)) return;


            profissional.VerificaSeEhConselheiroEpodeIntegrarEstruturaBasica();
            if (!profissional.EhValido)
            {
                AdicionarQuebrasDeRegra(pessoaFisica.ObterMensagens());
                return;
            }

            if (cargoID == ECargo.REPRESENTANTE_DAS_DEMAIS_CATEGORIAS.ToInt16() && AreaID ==
                profissional.ConselheirosComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)?.LastOrDefault()?.AreaID)
                AdicionarQuebraDeRegra($"O {ECargo.REPRESENTANTE_DAS_DEMAIS_CATEGORIAS.Descricao()} não pode ser um conselheiro da {Area?.DescricaoComSigla}!");


        }
    }
}