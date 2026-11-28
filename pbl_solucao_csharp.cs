using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlataformaEstudoPBL
{
    // ========================================================================
    // MISSÃO 1 — ABSTRAÇÃO, CLASSES E OBJETOS (Disciplina)
    // ========================================================================
    public class Disciplina
    {
        private string codigo;
        private string nome;
        private string categoria;
        private int cargaHorariaSemanalHoras;

        public Disciplina(string codigo, string nome, string categoria, int cargaHorariaSemanalHoras)
        {
            this.codigo = codigo;
            this.nome = nome;
            this.categoria = string.IsNullOrWhiteSpace(categoria) ? "Geral" : categoria;
            // Se carga horária informada for <= 0, assume o padrão 2h
            this.cargaHorariaSemanalHoras = cargaHorariaSemanalHoras > 0 ? cargaHorariaSemanalHoras : 2;
        }

        public string GetCodigo() => codigo;
        public string GetNome() => nome;
        public string GetCategoria() => categoria;
        public int GetCargaHorariaSemanalHoras() => cargaHorariaSemanalHoras;

        public int CalcularCargaEmMinutos()
        {
            return cargaHorariaSemanalHoras * 60;
        }

        public string ExibirResumo()
        {
            return $"[{codigo}] {nome} ({categoria}) — {cargaHorariaSemanalHoras}h/semana ({CalcularCargaEmMinutos()} min)";
        }
    }

    // ========================================================================
    // MISSÃO 2 — ENCAPSULAMENTO E VALIDAÇÃO (MetaEstudo)
    // ========================================================================
    public class MetaEstudo : IExportavelJson
    {
        private int metaMinutosSemana;
        private int minutosCumpridos;

        public MetaEstudo(int metaMinutosSemana)
        {
            this.minutosCumpridos = 0;
            RedefinirMeta(metaMinutosSemana);
        }

        public int GetMetaMinutosSemana() => metaMinutosSemana;
        public int GetMinutosCumpridos() => minutosCumpridos;

        public bool RegistrarAvanco(int minutos)
        {
            // Validações da regra de negócio: não aceita <= 0 e nem > 480 (8h sem pausa)
            if (minutos <= 0 || minutos > 480)
            {
                return false;
            }
            minutosCumpridos += minutos;
            return true;
        }

        public void RedefinirMeta(int novaMeta)
        {
            if (novaMeta < 30) novaMeta = 30;
            if (novaMeta > 3000) novaMeta = 3000;
            this.metaMinutosSemana = novaMeta;
        }

        public double CalcularPercentual()
        {
            if (metaMinutosSemana <= 0) return 100.0;
            double pct = (minutosCumpridos * 100.0) / metaMinutosSemana;
            return Math.Min(100.0, Math.Round(pct, 1));
        }

        public bool EstaCumprida()
        {
            return minutosCumpridos >= metaMinutosSemana;
        }

        public string ParaJson()
        {
            var dados = new
            {
                metaMinutosSemana = this.metaMinutosSemana,
                minutosCumpridos = this.minutosCumpridos,
                percentual = CalcularPercentual(),
                cumprida = EstaCumprida()
            };
            return JsonSerializer.Serialize(dados, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    // ========================================================================
    // MISSÃO 3 — CLASSE ABSTRATA E HERANÇA (Usuario, Admin, Responsavel, Discente)
    // ========================================================================
    public abstract class Usuario
    {
        private int id;
        private string nome;
        private string email;
        private string senha; // Jamais expor getter para senha!

        protected Usuario(int id, string nome, string email, string senha)
        {
            this.id = id;
            this.nome = nome;
            this.email = email;
            this.senha = senha;
        }

        public int GetId() => id;
        public string GetNome() => nome;
        public string GetEmail() => email;

        public bool Autenticar(string senhaDigitada)
        {
            return this.senha == senhaDigitada;
        }

        public abstract string ObterTipoPerfil();
        public abstract string GerarPainelResumo();
    }

    public class Administrador : Usuario
    {
        private string cargo;

        public Administrador(int id, string nome, string email, string senha, string cargo)
            : base(id, nome, email, senha)
        {
            this.cargo = string.IsNullOrWhiteSpace(cargo) ? "Coordenação PI" : cargo;
        }

        public string GetCargo() => cargo;
        public override string ObterTipoPerfil() => "Administrador";

        public override string GerarPainelResumo()
        {
            return $"[Admin] {GetNome()} | Cargo: {cargo} | Email: {GetEmail()}";
        }
    }

    public class Responsavel : Usuario
    {
        private string parentesco;
        private List<Discente> discentesAcompanhados = new List<Discente>(); // Associação (Missão 7)

        public Responsavel(int id, string nome, string email, string senha, string parentesco)
            : base(id, nome, email, senha)
        {
            this.parentesco = string.IsNullOrWhiteSpace(parentesco) ? "Responsável Legal" : parentesco;
        }

        public string GetParentesco() => parentesco;
        public override string ObterTipoPerfil() => "Responsavel";

        public void VincularDiscente(Discente d)
        {
            if (d != null && !discentesAcompanhados.Any(item => item.GetId() == d.GetId()))
            {
                discentesAcompanhados.Add(d);
            }
        }

        public IReadOnlyList<Discente> ListarDiscentesAcompanhados() => discentesAcompanhados.AsReadOnly();

        public override string GerarPainelResumo()
        {
            return $"[Responsável] {GetNome()} ({parentesco}) | Acompanhando: {discentesAcompanhados.Count} discente(s) | Email: {GetEmail()}";
        }
    }

    public class Discente : Usuario
    {
        private string ra;
        private int xpTotal;
        private List<SessaoEstudo> historico = new List<SessaoEstudo>(); // Missão 5

        public Discente(int id, string nome, string email, string senha, string ra)
            : base(id, nome, email, senha)
        {
            this.ra = ra;
            this.xpTotal = 0;
        }

        public string GetRa() => ra;
        public int GetXpTotal() => xpTotal;
        public IReadOnlyList<SessaoEstudo> GetHistorico() => historico.AsReadOnly();

        public void AdicionarXp(int pontos)
        {
            if (pontos > 0)
            {
                xpTotal += pontos;
            }
        }

        public override string ObterTipoPerfil() => "Discente";

        public override string GerarPainelResumo()
        {
            return $"[Discente] {GetNome()} | RA: {ra} | Nível XP: {xpTotal} pts | Sessões Realizadas: {historico.Count}";
        }

        // ====================================================================
        // MISSÃO 5 — POLIMORFISMO ESTÁTICO (SOBRECARGA REAL EM C#)
        // ====================================================================
        // Forma 1: Recebe a sessão polimórfica já instanciada
        public void RegistrarEstudo(SessaoEstudo sessao)
        {
            if (sessao == null) return;
            historico.Add(sessao);
            AdicionarXp(sessao.CalcularXp());
        }

        // Forma 2 (Atalho Rápido): Cria um Pomodoro padrão com base nos minutos
        public void RegistrarEstudo(Disciplina d, int minutos)
        {
            int ciclos = Math.Max(1, minutos / 25);
            var pomodoro = new SessaoPomodoro(d, minutos, ciclos);
            RegistrarEstudo(pomodoro); // Encaminha para a Forma 1
        }

        // Forma 3 (Por Horário): Calcula os minutos pelo intervalo e cria Leitura
        public void RegistrarEstudo(Disciplina d, int horaInicio, int horaFim, int paginasLidas)
        {
            int minutos = Math.Max(1, (horaFim - horaInicio) * 60);
            var leitura = new SessaoLeitura(d, minutos, paginasLidas, true);
            RegistrarEstudo(leitura); // Encaminha para a Forma 1
        }
    }

    // ========================================================================
    // MISSÃO 4 — POLIMORFISMO DINÂMICO (SessaoEstudo e Modalidades)
    // ========================================================================
    public abstract class SessaoEstudo : IExportavelJson
    {
        private Disciplina disciplina;
        private int duracaoMinutos;

        protected SessaoEstudo(Disciplina disciplina, int duracaoMinutos)
        {
            this.disciplina = disciplina;
            this.duracaoMinutos = duracaoMinutos;
        }

        public Disciplina GetDisciplina() => disciplina;
        public int GetDuracaoMinutos() => duracaoMinutos;

        public abstract string ObterModalidade();
        public abstract int CalcularXp();

        public virtual string GerarFeedback()
        {
            return $"{ObterModalidade()} em {disciplina.GetNome()} ({duracaoMinutos} min) -> +{CalcularXp()} XP";
        }

        // Missão 6 — Interface IExportavelJson
        public string ParaJson()
        {
            var dados = new
            {
                disciplina = disciplina.GetNome(),
                tipoModalidade = ObterModalidade(),
                duracaoMinutos = duracaoMinutos,
                xpGanho = CalcularXp(),
                resumoFeedback = GerarFeedback()
            };
            return JsonSerializer.Serialize(dados, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    public class SessaoPomodoro : SessaoEstudo
    {
        private int ciclosCompletos;

        public SessaoPomodoro(Disciplina disciplina, int duracaoMinutos, int ciclosCompletos)
            : base(disciplina, duracaoMinutos)
        {
            this.ciclosCompletos = ciclosCompletos > 0 ? ciclosCompletos : Math.Max(1, duracaoMinutos / 25);
        }

        public int GetCiclosCompletos() => ciclosCompletos;
        public override string ObterModalidade() => "Pomodoro";

        public override int CalcularXp()
        {
            // Fórmula: duracaoMinutos * 2 + (ciclosCompletos * 15)
            return (GetDuracaoMinutos() * 2) + (ciclosCompletos * 15);
        }

        public override string GerarFeedback()
        {
            return $"{base.GerarFeedback()} [Ciclos Pomodoro: {ciclosCompletos}]";
        }
    }

    public class SessaoExercicios : SessaoEstudo
    {
        private int totalQuestoes;
        private int acertos;

        public SessaoExercicios(Disciplina disciplina, int duracaoMinutos, int totalQuestoes, int acertos)
            : base(disciplina, duracaoMinutos)
        {
            this.totalQuestoes = totalQuestoes;
            this.acertos = acertos;
        }

        public int GetTotalQuestoes() => totalQuestoes;
        public int GetAcertos() => acertos;
        public override string ObterModalidade() => "Exercicios";

        public override int CalcularXp()
        {
            // Fórmula: duracaoMinutos + (acertos * 10)
            return GetDuracaoMinutos() + (acertos * 10);
        }

        public override string GerarFeedback()
        {
            double taxa = totalQuestoes > 0 ? (acertos * 100.0 / totalQuestoes) : 0.0;
            return $"{base.GerarFeedback()} [Acertos: {acertos}/{totalQuestoes} ({taxa:F1}%)]";
        }
    }

    public class SessaoLeitura : SessaoEstudo
    {
        private int paginasLidas;
        private bool fezResumo;

        public SessaoLeitura(Disciplina disciplina, int duracaoMinutos, int paginasLidas, bool fezResumo)
            : base(disciplina, duracaoMinutos)
        {
            this.paginasLidas = paginasLidas;
            this.fezResumo = fezResumo;
        }

        public int GetPaginasLidas() => paginasLidas;
        public bool GetFezResumo() => fezResumo;
        public override string ObterModalidade() => "Leitura";

        public override int CalcularXp()
        {
            // Fórmula: duracaoMinutos + (paginasLidas * 3) + (fezResumo ? 25 : 0)
            return GetDuracaoMinutos() + (paginasLidas * 3) + (fezResumo ? 25 : 0);
        }

        public override string GerarFeedback()
        {
            string resumoTxt = fezResumo ? "Sim (+25 XP)" : "Não";
            return $"{base.GerarFeedback()} [Páginas lidas: {paginasLidas} | Resumo: {resumoTxt}]";
        }
    }

    // ========================================================================
    // MISSÃO 6 — INTERFACES (INotificador e IExportavelJson)
    // ========================================================================
    public interface INotificador
    {
        string ObterCanal();
        bool EnviarAlerta(string destinatario, string mensagem);
    }

    public interface IExportavelJson
    {
        string ParaJson();
    }

    public class NotificadorEmail : INotificador
    {
        public string ObterCanal() => "E-mail";

        public bool EnviarAlerta(string destinatario, string mensagem)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[E-mail enviado para: {destinatario}] {mensagem}");
            Console.ResetColor();
            return true;
        }
    }

    public class NotificadorWhatsApp : INotificador
    {
        public string ObterCanal() => "WhatsApp";

        public bool EnviarAlerta(string destinatario, string mensagem)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[WhatsApp enviado para: {destinatario}] {mensagem}");
            Console.ResetColor();
            return true;
        }
    }

    // ========================================================================
    // MISSÃO 7 — ASSOCIAÇÃO E AGREGAÇÃO (TrilhaEstudo)
    // ========================================================================
    public class TrilhaEstudo
    {
        private string titulo;
        private Administrador administradorResponsavel; // Associação
        private List<Disciplina> disciplinas = new List<Disciplina>(); // Agregação (Disciplina existe fora)

        public TrilhaEstudo(string titulo, Administrador administradorResponsavel)
        {
            this.titulo = titulo;
            this.administradorResponsavel = administradorResponsavel;
        }

        public string GetTitulo() => titulo;
        public Administrador GetAdministradorResponsavel() => administradorResponsavel;

        public void AdicionarDisciplina(Disciplina d)
        {
            if (d != null && !disciplinas.Any(x => x.GetCodigo() == d.GetCodigo()))
            {
                disciplinas.Add(d);
            }
        }

        public int CalcularCargaHorariaTotal()
        {
            return disciplinas.Sum(d => d.GetCargaHorariaSemanalHoras());
        }

        public IReadOnlyList<Disciplina> ListarDisciplinas() => disciplinas.AsReadOnly();
    }

    // ========================================================================
    // MISSÃO 8 — COMPOSIÇÃO E DEPENDÊNCIA (PlanoEstudo e ServicoAlertaResponsavel)
    // ========================================================================
    public class ItemCronograma
    {
        private string diaSemana;
        private int minutosPlanejados;

        public ItemCronograma(string diaSemana, int minutosPlanejados)
        {
            this.diaSemana = diaSemana;
            this.minutosPlanejados = minutosPlanejados;
        }

        public string GetDiaSemana() => diaSemana;
        public int GetMinutosPlanejados() => minutosPlanejados;
    }

    public class PlanoEstudo
    {
        private Discente discente;
        private List<ItemCronograma> itens = new List<ItemCronograma>(); // Composição

        public PlanoEstudo(Discente discente)
        {
            this.discente = discente;
        }

        public void AdicionarItem(string diaSemana, int minutos)
        {
            // O new ItemCronograma acontece exclusivamente aqui dentro (ciclo de vida amarrado)
            var item = new ItemCronograma(diaSemana, minutos);
            itens.Add(item);
        }

        public int CalcularTotalPlanejadoSemana()
        {
            return itens.Sum(i => i.GetMinutosPlanejados());
        }

        public string ExibirCronograma()
        {
            return string.Join(", ", itens.Select(i => $"{i.GetDiaSemana()}: {i.GetMinutosPlanejados()} min"));
        }
    }

    public static class ServicoAlertaResponsavel
    {
        // Dependência pura: apenas usa os objetos passados por parâmetro durante a execução
        public static bool AvaliarDiscente(Discente d, MetaEstudo meta, Responsavel resp, INotificador notificador)
        {
            double pct = meta.CalcularPercentual();
            string mensagem;
            if (pct >= 100.0)
            {
                mensagem = $"Parabéns! O discente {d.GetNome()} (RA: {d.GetRa()}) atingiu 100% da meta semanal ({meta.GetMinutosCumpridos()}/{meta.GetMetaMinutosSemana()} min) com {d.GetXpTotal()} XP!";
            }
            else
            {
                int faltam = meta.GetMetaMinutosSemana() - meta.GetMinutosCumpridos();
                mensagem = $"Acompanhamento de estudo: {d.GetNome()} cumpriu {pct:F1}% da meta semanal ({meta.GetMinutosCumpridos()} min de {meta.GetMetaMinutosSemana()} min). Faltam {faltam} minutos.";
            }

            return notificador.EnviarAlerta(resp.GetEmail(), mensagem);
        }
    }

    // ========================================================================
    // MISSÃO 10 — CLIENTE BACKEND ESTUDO (Comunicação HTTP / HttpClient)
    // ========================================================================
    public class ClienteBackendEstudo
    {
        private readonly string baseUrl;
        private static readonly HttpClient client = new HttpClient();

        public ClienteBackendEstudo(string baseUrl = "http://localhost:5080")
        {
            this.baseUrl = baseUrl;
        }

        public async Task<string> RegistrarSessaoNoBackendAsync(string discenteNome, SessaoEstudo sessao)
        {
            var payload = new
            {
                discenteNome = discenteNome,
                disciplina = sessao.GetDisciplina().GetNome(),
                tipoModalidade = sessao.ObterModalidade(),
                duracaoMinutos = sessao.GetDuracaoMinutos(),
                xpGanho = sessao.CalcularXp(),
                resumoFeedback = sessao.GerarFeedback()
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{baseUrl}/api/sessoes", content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> ObterHistoricoServidorAsync(string discenteNome)
        {
            var url = string.IsNullOrWhiteSpace(discenteNome) 
                ? $"{baseUrl}/api/sessoes" 
                : $"{baseUrl}/api/sessoes?discente={Uri.EscapeDataString(discenteNome)}";

            return await client.GetStringAsync(url);
        }

        public async Task<string> ObterRelatorioServidorAsync(string discenteNome)
        {
            return await client.GetStringAsync($"{baseUrl}/api/relatorio/{Uri.EscapeDataString(discenteNome)}");
        }
    }

    // ========================================================================
    // PROGRAMA PRINCIPAL DE TESTES E DEMONSTRAÇÃO
    // ========================================================================
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=================================================================");
            Console.WriteLine("  FECAP • POO • TESTE DAS 10 MISSÕES DA OFICINA PBL (C#)");
            Console.WriteLine("=================================================================\n");

            // Missão 1: Disciplinas
            Console.WriteLine("--- MISSÃO 1: Disciplinas (Abstração) ---");
            var d1 = new Disciplina("ADS201", "Programação Orientada a Objetos", "Computação", 4);
            var d2 = new Disciplina("ADS202", "Banco de Dados e Modelagem SQL", "Dados", 4);
            var d3 = new Disciplina("ADS203", "Projeto Interdisciplinar (PI)", "Prática", 6);
            var dInvalida = new Disciplina("ADS999", "Estudo Geral", "Geral", -3); // Corrige para 2h
            Console.WriteLine(d1.ExibirResumo());
            Console.WriteLine(d2.ExibirResumo());
            Console.WriteLine(d3.ExibirResumo());
            Console.WriteLine($"Teste carga inválida (esperado 2h/120min): {dInvalida.ExibirResumo()}");

            // Missão 2: MetaEstudo
            Console.WriteLine("\n--- MISSÃO 2: MetaEstudo (Encapsulamento) ---");
            var meta = new MetaEstudo(180);
            Console.WriteLine($"Meta inicial: {meta.GetMetaMinutosSemana()} min | Cumprido: {meta.GetMinutosCumpridos()} min");
            Console.WriteLine($"Tentando registrar -15 min (inválido): {meta.RegistrarAvanco(-15)}");
            Console.WriteLine($"Tentando registrar 600 min (inválido): {meta.RegistrarAvanco(600)}");
            Console.WriteLine($"Registrando 50 min (válido): {meta.RegistrarAvanco(50)}");
            Console.WriteLine($"Percentual cumprido: {meta.CalcularPercentual()}% | Cumprida? {meta.EstaCumprida()}");

            // Missão 3: Perfis de Usuário
            Console.WriteLine("\n--- MISSÃO 3: Usuários (Herança e Abstração) ---");
            var admin = new Administrador(1, "Profa. Helena", "helena@fecap.br", "1234", "Coordenação PI");
            var responsavel = new Responsavel(2, "Carlos Silva", "carlos@email.com", "4321", "Pai do Lucas");
            var aluno = new Discente(3, "Lucas Silva", "lucas.silva@edu.fecap.br", "secreta", "RA-2026101");
            Console.WriteLine($"Autenticação de Lucas ('secreta'): {aluno.Autenticar("secreta")}");
            Console.WriteLine($"Autenticação de Lucas ('errada'): {aluno.Autenticar("errada")}");
            Console.WriteLine(admin.GerarPainelResumo());
            Console.WriteLine(responsavel.GerarPainelResumo());
            Console.WriteLine(aluno.GerarPainelResumo());

            // Missão 4: Polimorfismo Dinâmico
            Console.WriteLine("\n--- MISSÃO 4: Polimorfismo Dinâmico (Sessões de Estudo) ---");
            var sessoes = new List<SessaoEstudo>
            {
                new SessaoPomodoro(d1, 50, 2),
                new SessaoExercicios(d2, 25, 10, 8),
                new SessaoLeitura(d3, 40, 15, true)
            };
            int xpSoma = 0;
            foreach (var s in sessoes)
            {
                Console.WriteLine($"- {s.GerarFeedback()}");
                xpSoma += s.CalcularXp();
            }
            Console.WriteLine($"Total XP calculado polimorficamente: {xpSoma} pts");

            // Missão 5: Polimorfismo Estático (Sobrecarga)
            Console.WriteLine("\n--- MISSÃO 5: Sobrecarga de RegistrarEstudo em Discente ---");
            aluno.RegistrarEstudo(sessoes[0]);          // Forma 1
            aluno.RegistrarEstudo(d2, 25);              // Forma 2 (Atalho Pomodoro)
            aluno.RegistrarEstudo(d3, 14, 15, 12);      // Forma 3 (Por Horário)
            Console.WriteLine(aluno.GerarPainelResumo());

            // Missão 6: Interfaces
            Console.WriteLine("\n--- MISSÃO 6: Interfaces (INotificador e IExportavelJson) ---");
            INotificador notifEmail = new NotificadorEmail();
            INotificador notifWpp = new NotificadorWhatsApp();
            notifEmail.EnviarAlerta(aluno.GetEmail(), "Lembrete: sua meta semanal está ativa!");
            notifWpp.EnviarAlerta("11999999999", "Parabéns pelos estudos de hoje!");
            Console.WriteLine("JSON da Sessão:");
            Console.WriteLine(sessoes[0].ParaJson());

            // Missão 7: Associação e Agregação
            Console.WriteLine("\n--- MISSÃO 7: Associação e Agregação ---");
            responsavel.VincularDiscente(aluno);
            Console.WriteLine(responsavel.GerarPainelResumo());
            var trilha = new TrilhaEstudo("Trilha 2º Semestre ADS", admin);
            trilha.AdicionarDisciplina(d1);
            trilha.AdicionarDisciplina(d2);
            trilha.AdicionarDisciplina(d3);
            Console.WriteLine($"Trilha '{trilha.GetTitulo()}' possui carga horária total: {trilha.CalcularCargaHorariaTotal()}h/semana");

            // Missão 8: Composição e Dependência
            Console.WriteLine("\n--- MISSÃO 8: Composição e Dependência ---");
            var plano = new PlanoEstudo(aluno);
            plano.AdicionarItem("Segunda-feira", 60);
            plano.AdicionarItem("Quarta-feira", 90);
            plano.AdicionarItem("Sábado", 120);
            Console.WriteLine($"Cronograma semanal ({plano.CalcularTotalPlanejadoSemana()} min): {plano.ExibirCronograma()}");
            Console.WriteLine("Avaliando discente via ServicoAlertaResponsavel (Dependência):");
            ServicoAlertaResponsavel.AvaliarDiscente(aluno, meta, responsavel, notifEmail);

            Console.WriteLine("\n>>> Todas as regras de negócio das 10 missões em C# concluídas com sucesso! <<<\n");
        }
    }
}
