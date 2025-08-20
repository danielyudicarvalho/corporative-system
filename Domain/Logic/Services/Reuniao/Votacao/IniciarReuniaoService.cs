namespace Domain.Logic.Services.Reuniao.Votacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using Entities.Administracao;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Reuniao.Pauta;
    using Entities.Reuniao.Votacao;
    using System.Collections.Generic;
    using System.Linq;

    public partial class ReuniaoService
    {
        public Reuniao IniciarReuniao(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            Reuniao reuniao;
            var pauta = ObterPautaPorID(reuniaoPautaID);
            if (!pauta.EhValido)
            {
                reuniao = new Reuniao();
                reuniao.AdicionarQuebrasDeRegra(pauta.ObterMensagens());
                return reuniao;
            }

            if (_repository.ExisteReuniaoNaoCanceladaNaoEncerrada(pauta.Agenda.FinalidadeValorID, pauta.Agenda.AreaID))
            {
                reuniao = new Reuniao();
                reuniao.AdicionarQuebraDeRegra($"Existe uma reunião {pauta.Agenda.ObterFinalidadeEArea()} que não foi cancelada ou encerrada, logo uma outra reunião para a mesma finalidade não pode ser iniciada!");
                return reuniao;
            }


            switch (pauta.Agenda.FinalidadeValorID)
            {
                case EFinalidadeReuniao.Câmara_especializada:
                    IniciarCamaraEspecializada(pauta, usuarioLogado);
                    break;
                case EFinalidadeReuniao.Comissão:
                    IniciarComissao(pauta, usuarioLogado);
                    break;
                case EFinalidadeReuniao.Plenária:
                    IniciarPlenaria(pauta, usuarioLogado);
                    break;
                case EFinalidadeReuniao.Diretoria:
                    IniciarDiretoria(pauta, usuarioLogado);
                    break;
                case EFinalidadeReuniao.Gerentes:
                case EFinalidadeReuniao.Administrativa:
                case EFinalidadeReuniao.Presidência:
                    pauta.AdicionarQuebraDeRegra($"A finalidade {pauta.Agenda.FinalidadeValorID.Descricao()} não está configurada para iniciar a reunião!");
                    break;
            }

            if (!pauta.EhValido)
            {
                reuniao = new Reuniao();
                reuniao.AdicionarQuebrasDeRegra(pauta.ObterMensagens());
                return reuniao;
            }

            if (_repository.Inserir(pauta.ReuniaoValida))
                pauta.ReuniaoValida.AdicionarMensagemDeSucesso("Reunião iniciada com sucesso!");
            else
                pauta.ReuniaoValida.AdicionarQuebraDeRegra("Não foi possível iniciar a reunião!");

            return pauta.ReuniaoValida;
        }

        public ReuniaoPauta ObterPautaPorID(int reuniaoPautaID)
        {
            var pauta = _reuniaoPautaRepository.ObterPorID(reuniaoPautaID);
            if (pauta != null) return pauta;

            pauta = new ReuniaoPauta();
            pauta.AdicionarQuebraDeRegra("Não foi possível localizar a pauta!");
            return pauta;
        }

        private void IniciarPlenaria(ReuniaoPauta pauta, UsuarioLogado usuarioLogado)
        {
            var plenario = _areaRepository.ObterPorID((int)EArea.PLENÁRIO);
            if (plenario == null)
            {
                pauta.AdicionarQuebraDeRegra("Não foi possível obter a área do plenário!");
                return;
            }

            var conselheiros = plenario.PessoasAreasAtivas.Where(pessoaArea => pessoaArea.Pessoa is ProfissionalSistema profissional && profissional.Conselheiros.Any(c => ESituacaoProfissionalSistemaConselheiro.ATIVO == c.SituacaoValorID && !c.ProfissionalSistemaConselheiroEfetivoID.HasValue && c.CalendarioRenovacaoTerco.MandatoEstaVigente())).Select(pessoaArea => ((ProfissionalSistema)pessoaArea.Pessoa).Conselheiros.Last(c => c.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO && !c.ProfissionalSistemaConselheiroEfetivoID.HasValue && c.CalendarioRenovacaoTerco.MandatoEstaVigente())).ToList();
            conselheiros.AddRange(_conselheiroRepository.ObterSuplentesDosLicenciados(EArea.PLENÁRIO.ToInt32()));

            var presidenteOuVicePresidente = _profissionalSistemaRepository.ObterPresidenteOuVicePresidenteEmExercicio();
            if (presidenteOuVicePresidente == null)
            {

                pauta.AdicionarQuebraDeRegra("Não foi possível obter o presidente ou vice-presidente em exercício!");
                return;
            }

            pauta.IniciarReuniaoPlenaria(usuarioLogado.UsuarioID, presidenteOuVicePresidente, conselheiros);
        }

        private void IniciarCamaraEspecializada(ReuniaoPauta pauta, UsuarioLogado usuarioLogado)
        {
            var conselheiros = pauta.Agenda.Area.Conselheiros.Where(c => c.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO && !c.ProfissionalSistemaConselheiroEfetivoID.HasValue && c.CalendarioRenovacaoTerco.MandatoEstaVigente()).ToList();

            conselheiros.AddRange(pauta.Agenda.Area.Conselheiros.Where(c => ESituacaoProfissionalSistemaConselheiro.ATIVO == c.SituacaoValorID && c.CalendarioRenovacaoTerco.MandatoEstaVigente() && c.ProfissionalSistemaConselheiroEfetivoID.HasValue && c.ConselheiroEfetivo.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO).ToList());

            pauta.IniciarReuniaoCamaraEspecializada(usuarioLogado.UsuarioID, conselheiros);
        }

        private void IniciarComissao(ReuniaoPauta pauta, UsuarioLogado usuarioLogado)
        {
            var integrantes = pauta.Agenda.Area.EstruturasBasicasAtivas.LastOrDefault(estrutura => estrutura.Calendario.EstaVigente())?.PessoasAreasAtivasParaParticiparDaReuniao?.ToList() ?? new List<PessoaArea>();
            if (!integrantes.Any())
            {

                pauta.AdicionarQuebraDeRegra($"A estrutura básica da {pauta.Agenda.Area.DescricaoComSigla} não possui integrantes ativos!");
                return;
            }

            pauta.IniciarReuniaoComissao(usuarioLogado.UsuarioID, integrantes);
        }

        private void IniciarDiretoria(ReuniaoPauta pauta, UsuarioLogado usuarioLogado)
        {
            var diretoria = _areaRepository.ObterPorID((int)EArea.DIRETORIA);
            if (diretoria == null)
            {
                pauta.AdicionarQuebraDeRegra("Não foi possível obter a área da diretoria!");
                return;
            }

            var presidenteOuVicePresidente = _profissionalSistemaRepository.ObterPresidenteOuVicePresidenteEmExercicio();
            if (presidenteOuVicePresidente == null)
            {
                pauta.AdicionarQuebraDeRegra("Não foi possível obter o presidente ou vice-presidente em exercício!");
                return;
            }

            var integrantes = diretoria.EstruturasBasicasAtivas.LastOrDefault(estrutura => estrutura.Calendario.EstaVigente())?.PessoasAreasAtivasParaParticiparDaReuniao?.ToList() ?? new List<PessoaArea>();
            if (!integrantes.Any())
            {
                pauta.AdicionarQuebraDeRegra("A estrutura básica da diretoria não possui integrantes ativos!");
                return;
            }

            pauta.IniciarReuniaoDiretoria(usuarioLogado.UsuarioID, presidenteOuVicePresidente, integrantes);
        }
    }
}