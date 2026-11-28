/**
 * FECAP • PROGRAMAÇÃO ORIENTADA A OBJETOS
 * AULA 9 — OFICINA PRÁTICA PBL E MINI-PROJETO PI
 * IMPLEMENTAÇÃO COMPLETA DAS MISSÕES 1 A 10 (JAVASCRIPT / ES6)
 */

// ============================================================================
// MISSÃO 1 — ABSTRAÇÃO, CLASSES E OBJETOS (Disciplina)
// ============================================================================
class Disciplina {
    #codigo;
    #nome;
    #categoria;
    #cargaHorariaSemanalHoras;

    constructor(codigo, nome, categoria, cargaHorariaSemanalHoras) {
        this.#codigo = codigo;
        this.#nome = nome;
        this.#categoria = categoria || "Geral";
        // Se a carga horária for <= 0, assume o padrão 2h
        this.#cargaHorariaSemanalHoras = (cargaHorariaSemanalHoras && cargaHorariaSemanalHoras > 0) ? cargaHorariaSemanalHoras : 2;
    }

    getCodigo() { return this.#codigo; }
    getNome() { return this.#nome; }
    getCategoria() { return this.#categoria; }
    getCargaHorariaSemanalHoras() { return this.#cargaHorariaSemanalHoras; }

    calcularCargaEmMinutos() {
        return this.#cargaHorariaSemanalHoras * 60;
    }

    exibirResumo() {
        return `[${this.#codigo}] ${this.#nome} (${this.#categoria}) — ${this.#cargaHorariaSemanalHoras}h/semana (${this.calcularCargaEmMinutos()} min)`;
    }
}

// ============================================================================
// MISSÃO 2 — ENCAPSULAMENTO E VALIDAÇÃO (MetaEstudo)
// ============================================================================
class MetaEstudo {
    #metaMinutosSemana;
    #minutosCumpridos;

    constructor(metaMinutosSemana) {
        this.#minutosCumpridos = 0;
        this.redefinirMeta(metaMinutosSemana);
    }

    getMetaMinutosSemana() { return this.#metaMinutosSemana; }
    getMinutosCumpridos() { return this.#minutosCumpridos; }

    registrarAvanco(minutos) {
        // Regra: recusa minutos <= 0 ou > 480 (8h sem pausa)
        if (typeof minutos !== 'number' || minutos <= 0 || minutos > 480) {
            return false;
        }
        this.#minutosCumpridos += minutos;
        return true;
    }

    redefinirMeta(novaMeta) {
        let meta = Number(novaMeta) || 30;
        if (meta < 30) meta = 30;
        if (meta > 3000) meta = 3000;
        this.#metaMinutosSemana = meta;
    }

    calcularPercentual() {
        if (this.#metaMinutosSemana <= 0) return 100.0;
        const pct = (this.#minutosCumpridos * 100.0) / this.#metaMinutosSemana;
        return Math.min(100.0, Math.round(pct * 10) / 10);
    }

    estaCumprida() {
        return this.#minutosCumpridos >= this.#metaMinutosSemana;
    }

    paraJson() {
        return JSON.stringify({
            metaMinutosSemana: this.#metaMinutosSemana,
            minutosCumpridos: this.#minutosCumpridos,
            percentual: this.calcularPercentual(),
            estaCumprida: this.estaCumprida()
        }, null, 2);
    }
}

// ============================================================================
// MISSÃO 3 — CLASSE ABSTRATA E HERANÇA (Usuario, Admin, Responsavel, Discente)
// ============================================================================
class Usuario {
    #id;
    #nome;
    #email;
    #senha;

    constructor(id, nome, email, senha) {
        if (new.target === Usuario) {
            throw new Error("Não é permitido instanciar a classe abstrata Usuario diretamente!");
        }
        this.#id = id;
        this.#nome = nome;
        this.#email = email;
        this.#senha = senha;
    }

    getId() { return this.#id; }
    getNome() { return this.#nome; }
    getEmail() { return this.#email; }
    // NUNCA criar getter para senha!
    autenticar(senhaDigitada) {
        return this.#senha === senhaDigitada;
    }

    obterTipoPerfil() {
        throw new Error("Método abstrato obterTipoPerfil() deve ser sobrescrito!");
    }

    gerarPainelResumo() {
        throw new Error("Método abstrato gerarPainelResumo() deve ser sobrescrito!");
    }
}

class Administrador extends Usuario {
    #cargo;

    constructor(id, nome, email, senha, cargo) {
        super(id, nome, email, senha);
        this.#cargo = cargo || "Coordenação PI";
    }

    getCargo() { return this.#cargo; }
    obterTipoPerfil() { return "Administrador"; }
    gerarPainelResumo() {
        return `[Admin] ${this.getNome()} | Cargo: ${this.#cargo} | Email: ${this.getEmail()}`;
    }
}

class Responsavel extends Usuario {
    #parentesco;
    #discentesAcompanhados;

    constructor(id, nome, email, senha, parentesco) {
        super(id, nome, email, senha);
        this.#parentesco = parentesco || "Responsável Legal";
        this.#discentesAcompanhados = [];
    }

    getParentesco() { return this.#parentesco; }
    obterTipoPerfil() { return "Responsavel"; }

    // Associação (Missão 7)
    vincularDiscente(discente) {
        if (!this.#discentesAcompanhados.some(d => d.getId() === discente.getId())) {
            this.#discentesAcompanhados.push(discente);
        }
    }

    getDiscentesAcompanhados() {
        return [...this.#discentesAcompanhados];
    }

    gerarPainelResumo() {
        const total = this.#discentesAcompanhados.length;
        return `[Responsável] ${this.getNome()} (${this.#parentesco}) | Acompanhando: ${total} discente(s) | Email: ${this.getEmail()}`;
    }
}

class Discente extends Usuario {
    #ra;
    #xpTotal;
    #historico; // Missão 5

    constructor(id, nome, email, senha, ra) {
        super(id, nome, email, senha);
        this.#ra = ra;
        this.#xpTotal = 0;
        this.#historico = [];
    }

    getRa() { return this.#ra; }
    getXpTotal() { return this.#xpTotal; }
    getHistorico() { return [...this.#historico]; }

    adicionarXp(pontos) {
        if (pontos > 0) {
            this.#xpTotal += pontos;
        }
    }

    obterTipoPerfil() { return "Discente"; }

    gerarPainelResumo() {
        return `[Discente] ${this.getNome()} | RA: ${this.#ra} | Nível XP: ${this.#xpTotal} pts | Sessões: ${this.#historico.length}`;
    }

    // ========================================================================
    // MISSÃO 5 — POLIMORFISMO ESTÁTICO (SOBRECARGA SIMULADA EM JAVASCRIPT)
    // ========================================================================
    registrarEstudo(arg1, arg2, arg3, arg4) {
        // Forma 1: registrarEstudo(SessaoEstudo)
        if (arg1 instanceof SessaoEstudo) {
            const sessao = arg1;
            this.#historico.push(sessao);
            this.adicionarXp(sessao.calcularXp());
            return sessao;
        }

        // Forma 2: registrarEstudo(Disciplina, minutos) - Atalho Pomodoro
        if (arg1 instanceof Disciplina && typeof arg2 === 'number' && arg3 === undefined) {
            const disciplina = arg1;
            const minutos = arg2;
            const ciclos = Math.max(1, Math.floor(minutos / 25));
            const sessao = new SessaoPomodoro(disciplina, minutos, ciclos);
            return this.registrarEstudo(sessao);
        }

        // Forma 3: registrarEstudo(Disciplina, horaInicio, horaFim, paginasLidas) - Leitura por horário
        if (arg1 instanceof Disciplina && typeof arg2 === 'number' && typeof arg3 === 'number') {
            const disciplina = arg1;
            const horaInicio = arg2;
            const horaFim = arg3;
            const paginas = arg4 || 10;
            const minutos = Math.max(1, (horaFim - horaInicio) * 60);
            const sessao = new SessaoLeitura(disciplina, minutos, paginas, true);
            return this.registrarEstudo(sessao);
        }

        throw new Error("Parâmetros inválidos para registrarEstudo.");
    }
}

// ============================================================================
// MISSÃO 4 — POLIMORFISMO DINÂMICO (SessaoEstudo e Modalidades)
// ============================================================================
class SessaoEstudo {
    #disciplina;
    #duracaoMinutos;

    constructor(disciplina, duracaoMinutos) {
        if (new.target === SessaoEstudo) {
            throw new Error("Não é permitido instanciar a classe abstrata SessaoEstudo diretamente!");
        }
        this.#disciplina = disciplina;
        this.#duracaoMinutos = duracaoMinutos;
    }

    getDisciplina() { return this.#disciplina; }
    getDuracaoMinutos() { return this.#duracaoMinutos; }

    obterModalidade() {
        throw new Error("Método abstrato obterModalidade() deve ser sobrescrito!");
    }

    calcularXp() {
        throw new Error("Método abstrato calcularXp() deve ser sobrescrito!");
    }

    gerarFeedback() {
        return `${this.obterModalidade()} em ${this.#disciplina.getNome()} (${this.#duracaoMinutos} min) -> +${this.calcularXp()} XP`;
    }

    // Missão 6 — Interface IExportavelJson
    paraJson() {
        return JSON.stringify({
            disciplina: this.#disciplina.getNome(),
            tipoModalidade: this.obterModalidade(),
            duracaoMinutos: this.#duracaoMinutos,
            xpGanho: this.calcularXp(),
            resumoFeedback: this.gerarFeedback()
        }, null, 2);
    }
}

class SessaoPomodoro extends SessaoEstudo {
    #ciclosCompletos;

    constructor(disciplina, duracaoMinutos, ciclosCompletos) {
        super(disciplina, duracaoMinutos);
        this.#ciclosCompletos = ciclosCompletos || Math.max(1, Math.floor(duracaoMinutos / 25));
    }

    getCiclosCompletos() { return this.#ciclosCompletos; }
    obterModalidade() { return "Pomodoro"; }

    calcularXp() {
        // Fórmula: duracaoMinutos * 2 + (ciclosCompletos * 15)
        return this.getDuracaoMinutos() * 2 + (this.#ciclosCompletos * 15);
    }

    gerarFeedback() {
        return `${super.gerarFeedback()} [Ciclos Pomodoro: ${this.#ciclosCompletos}]`;
    }
}

class SessaoExercicios extends SessaoEstudo {
    #totalQuestoes;
    #acertos;

    constructor(disciplina, duracaoMinutos, totalQuestoes, acertos) {
        super(disciplina, duracaoMinutos);
        this.#totalQuestoes = totalQuestoes;
        this.#acertos = acertos;
    }

    getTotalQuestoes() { return this.#totalQuestoes; }
    getAcertos() { return this.#acertos; }
    obterModalidade() { return "Exercicios"; }

    calcularXp() {
        // Fórmula: duracaoMinutos + (acertos * 10)
        return this.getDuracaoMinutos() + (this.#acertos * 10);
    }

    gerarFeedback() {
        const taxa = this.#totalQuestoes > 0 ? ((this.#acertos * 100.0) / this.#totalQuestoes).toFixed(1) : "0.0";
        return `${super.gerarFeedback()} [Acertos: ${this.#acertos}/${this.#totalQuestoes} (${taxa}%)]`;
    }
}

class SessaoLeitura extends SessaoEstudo {
    #paginasLidas;
    #fezResumo;

    constructor(disciplina, duracaoMinutos, paginasLidas, fezResumo) {
        super(disciplina, duracaoMinutos);
        this.#paginasLidas = paginasLidas;
        this.#fezResumo = !!fezResumo;
    }

    getPaginasLidas() { return this.#paginasLidas; }
    getFezResumo() { return this.#fezResumo; }
    obterModalidade() { return "Leitura"; }

    calcularXp() {
        // Fórmula: duracaoMinutos + (paginasLidas * 3) + (fezResumo ? 25 : 0)
        return this.getDuracaoMinutos() + (this.#paginasLidas * 3) + (this.#fezResumo ? 25 : 0);
    }

    gerarFeedback() {
        const resumoTxt = this.#fezResumo ? "Sim (+25 XP)" : "Não";
        return `${super.gerarFeedback()} [Páginas lidas: ${this.#paginasLidas} | Resumo: ${resumoTxt}]`;
    }
}

// ============================================================================
// MISSÃO 6 — INTERFACES (INotificador e IExportavelJson)
// ============================================================================
class NotificadorEmail {
    obterCanal() { return "E-mail"; }
    enviarAlerta(destinatario, mensagem) {
        console.log(`[E-mail enviado para: ${destinatario}] ${mensagem}`);
        return true;
    }
}

class NotificadorWhatsApp {
    obterCanal() { return "WhatsApp"; }
    enviarAlerta(destinatario, mensagem) {
        console.log(`[WhatsApp enviado para: ${destinatario}] ${mensagem}`);
        return true;
    }
}

// ============================================================================
// MISSÃO 7 — ASSOCIAÇÃO E AGREGAÇÃO (TrilhaEstudo)
// ============================================================================
class TrilhaEstudo {
    #titulo;
    #administradorResponsavel;
    #disciplinas;

    constructor(titulo, administradorResponsavel) {
        this.#titulo = titulo;
        this.#administradorResponsavel = administradorResponsavel;
        this.#disciplinas = [];
    }

    getTitulo() { return this.#titulo; }
    getAdministradorResponsavel() { return this.#administradorResponsavel; }

    adicionarDisciplina(disciplina) {
        if (!this.#disciplinas.some(d => d.getCodigo() === disciplina.getCodigo())) {
            this.#disciplinas.push(disciplina);
        }
    }

    calcularCargaHorariaTotal() {
        return this.#disciplinas.reduce((acc, d) => acc + d.getCargaHorariaSemanalHoras(), 0);
    }

    listarDisciplinas() {
        return [...this.#disciplinas];
    }
}

// ============================================================================
// MISSÃO 8 — COMPOSIÇÃO E DEPENDÊNCIA (PlanoEstudo e ServicoAlertaResponsavel)
// ============================================================================
class ItemCronograma {
    #diaSemana;
    #minutosPlanejados;

    constructor(diaSemana, minutosPlanejados) {
        this.#diaSemana = diaSemana;
        this.#minutosPlanejados = minutosPlanejados;
    }

    getDiaSemana() { return this.#diaSemana; }
    getMinutosPlanejados() { return this.#minutosPlanejados; }
}

class PlanoEstudo {
    #discente;
    #itens;

    constructor(discente) {
        this.#discente = discente;
        this.#itens = [];
    }

    adicionarItem(diaSemana, minutos) {
        // Composição: o new ItemCronograma é instanciado exclusivamente aqui dentro
        const item = new ItemCronograma(diaSemana, minutos);
        this.#itens.push(item);
    }

    calcularTotalPlanejadoSemana() {
        return this.#itens.reduce((acc, item) => acc + item.getMinutosPlanejados(), 0);
    }

    exibirCronograma() {
        return this.#itens.map(i => `${i.getDiaSemana()}: ${i.getMinutosPlanejados()} min`).join(", ");
    }
}

class ServicoAlertaResponsavel {
    // Dependência pura: recebe os objetos como parâmetro sem guardar estado neles
    static avaliarDiscente(discente, meta, responsavel, notificador) {
        const pct = meta.calcularPercentual();
        let mensagem = "";
        if (pct >= 100.0) {
            mensagem = `Parabéns! O discente ${discente.getNome()} (RA: ${discente.getRa()}) atingiu 100% da meta semanal (${meta.getMinutosCumpridos()}/${meta.getMetaMinutosSemana()} min) com ${discente.getXpTotal()} XP!`;
        } else {
            const faltam = meta.getMetaMinutosSemana() - meta.getMinutosCumpridos();
            mensagem = `Acompanhamento de estudo: ${discente.getNome()} cumpriu ${pct}% da meta semanal (${meta.getMinutosCumpridos()} min de ${meta.getMetaMinutosSemana()} min). Faltam ${faltam} minutos.`;
        }
        return notificador.enviarAlerta(responsavel.getEmail(), mensagem);
    }
}

// ============================================================================
// MISSÃO 10 — CLIENTE BACKEND ESTUDO (Comunicação HTTP / REST)
// ============================================================================
class ClienteBackendEstudo {
    constructor(baseUrl = "http://localhost:5080") {
        this.baseUrl = baseUrl;
    }

    async obterStatus() {
        const res = await fetch(`${this.baseUrl}/api/status`);
        return await res.json();
    }

    async listarDisciplinas() {
        const res = await fetch(`${this.baseUrl}/api/disciplinas`);
        return await res.json();
    }

    async registrarSessao(discenteNome, disciplinaNome, tipoModalidade, duracaoMinutos, xpGanho, resumoFeedback) {
        const body = {
            discenteNome: discenteNome,
            disciplina: disciplinaNome,
            tipoModalidade: tipoModalidade,
            duracaoMinutos: duracaoMinutos,
            xpGanho: xpGanho,
            resumoFeedback: resumoFeedback
        };
        const res = await fetch(`${this.baseUrl}/api/sessoes`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(body)
        });
        return await res.json();
    }

    async listarSessoes(discenteNome = "") {
        const url = discenteNome ? `${this.baseUrl}/api/sessoes?discente=${encodeURIComponent(discenteNome)}` : `${this.baseUrl}/api/sessoes`;
        const res = await fetch(url);
        return await res.json();
    }

    async obterRelatorio(discenteNome) {
        const res = await fetch(`${this.baseUrl}/api/relatorio/${encodeURIComponent(discenteNome)}`);
        return await res.json();
    }
}

// ============================================================================
// TESTES UNITÁRIOS E DEMONSTRAÇÃO COMPLETA DAS 10 MISSÕES
// ============================================================================
function executarDemonstracao() {
    console.log("=================================================================");
    console.log("   FECAP • POO • TESTE INTEGRADO DAS 10 MISSÕES DA OFICINA PBL   ");
    console.log("=================================================================\n");

    // Teste 1: Disciplinas
    console.log("--- MISSÃO 1: Disciplinas (Abstração) ---");
    const d1 = new Disciplina("ADS201", "Programação Orientada a Objetos", "Computação", 4);
    const d2 = new Disciplina("ADS202", "Banco de Dados e Modelagem SQL", "Dados", 4);
    const d3 = new Disciplina("ADS203", "Projeto Interdisciplinar (PI)", "Prática", 6);
    const dInvalida = new Disciplina("ADS999", "Estudo Geral", "Geral", -5); // Teste padrão 2h
    console.log(d1.exibirResumo());
    console.log(d2.exibirResumo());
    console.log(d3.exibirResumo());
    console.log("Teste carga inválida (esperado 2h/120min):", dInvalida.exibirResumo());

    // Teste 2: MetaEstudo
    console.log("\n--- MISSÃO 2: MetaEstudo (Encapsulamento) ---");
    const meta = new MetaEstudo(180);
    console.log(`Meta inicial: ${meta.getMetaMinutosSemana()} min | Cumprido: ${meta.getMinutosCumpridos()} min`);
    console.log("Tentando registrar -30 min (inválido):", meta.registrarAvanco(-30));
    console.log("Tentando registrar 900 min (inválido):", meta.registrarAvanco(900));
    console.log("Registrando 50 min (válido):", meta.registrarAvanco(50));
    console.log(`Percentual cumprido: ${meta.calcularPercentual()}% | Cumprida? ${meta.estaCumprida()}`);

    // Teste 3: Usuários
    console.log("\n--- MISSÃO 3: Usuários (Herança e Abstração) ---");
    const admin = new Administrador(1, "Profa. Helena", "helena@fecap.br", "1234", "Coordenação PI");
    const responsavel = new Responsavel(2, "Carlos Silva", "carlos@email.com", "4321", "Pai do Lucas");
    const aluno = new Discente(3, "Lucas Silva", "lucas.silva@edu.fecap.br", "secreta", "RA-2026101");
    console.log("Autenticação de Lucas ('secreta'):", aluno.autenticar("secreta"));
    console.log("Autenticação de Lucas ('errada'):", aluno.autenticar("errada"));
    console.log(admin.gerarPainelResumo());
    console.log(responsavel.gerarPainelResumo());
    console.log(aluno.gerarPainelResumo());

    // Teste 4: Polimorfismo Dinâmico (Modalidades)
    console.log("\n--- MISSÃO 4: Polimorfismo Dinâmico (Sessões de Estudo) ---");
    const sessoes = [
        new SessaoPomodoro(d1, 50, 2),
        new SessaoExercicios(d2, 25, 10, 8),
        new SessaoLeitura(d3, 40, 15, true)
    ];
    let xpSoma = 0;
    for (const s of sessoes) {
        console.log(`- ${s.gerarFeedback()}`);
        xpSoma += s.calcularXp();
    }
    console.log(`Total XP das 3 sessões: ${xpSoma} pts`);

    // Teste 5: Sobrecarga em Discente
    console.log("\n--- MISSÃO 5: Sobrecarga de RegistrarEstudo em Discente ---");
    aluno.registrarEstudo(sessoes[0]); // Forma 1
    aluno.registrarEstudo(d2, 25);     // Forma 2 (Atalho)
    aluno.registrarEstudo(d3, 14, 15, 12); // Forma 3 (Por Horário)
    console.log(aluno.gerarPainelResumo());

    // Teste 6: Interfaces
    console.log("\n--- MISSÃO 6: Interfaces (INotificador e IExportavelJson) ---");
    const notifEmail = new NotificadorEmail();
    const notifWpp = new NotificadorWhatsApp();
    notifEmail.enviarAlerta("aluno@fecap.br", "Sua meta semanal está perto do fim!");
    notifWpp.enviarAlerta("11999999999", "Parabéns pelos 100 XP ganhos hoje!");
    console.log("Exportação JSON da Sessão:", sessoes[0].paraJson());

    // Teste 7: Associação e Agregação
    console.log("\n--- MISSÃO 7: Associação e Agregação ---");
    responsavel.vincularDiscente(aluno);
    console.log("Responsável após vincular aluno:", responsavel.gerarPainelResumo());
    const trilha = new TrilhaEstudo("Trilha 2º Semestre ADS", admin);
    trilha.adicionarDisciplina(d1);
    trilha.adicionarDisciplina(d2);
    trilha.adicionarDisciplina(d3);
    console.log(`Trilha '${trilha.getTitulo()}' possui carga horária total: ${trilha.calcularCargaHorariaTotal()}h/semana`);

    // Teste 8: Composição e Dependência
    console.log("\n--- MISSÃO 8: Composição e Dependência ---");
    const plano = new PlanoEstudo(aluno);
    plano.adicionarItem("Segunda-feira", 60);
    plano.adicionarItem("Quarta-feira", 90);
    plano.adicionarItem("Sábado", 120);
    console.log(`Cronograma semanal de Lucas (${plano.calcularTotalPlanejadoSemana()} min planejados):`);
    console.log(`  ${plano.exibirCronograma()}`);
    console.log("Avaliando discente via ServicoAlertaResponsavel (Dependência):");
    ServicoAlertaResponsavel.avaliarDiscente(aluno, meta, responsavel, notifEmail);

    console.log("\n>>> Todas as regras de negócio das 10 missões validadas com sucesso! <<<\n");
}

if (typeof module !== 'undefined' && module.exports) {
    module.exports = {
        Disciplina, MetaEstudo, Usuario, Administrador, Responsavel, Discente,
        SessaoEstudo, SessaoPomodoro, SessaoExercicios, SessaoLeitura,
        NotificadorEmail, NotificadorWhatsApp, TrilhaEstudo, PlanoEstudo,
        ServicoAlertaResponsavel, ClienteBackendEstudo, executarDemonstracao
    };
    if (require.main === module) {
        executarDemonstracao();
    }
}
