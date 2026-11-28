# FECAP • Programação Orientada a Objetos (C# e JavaScript)
## Atividades e Mini-Projeto PBL da Plataforma de Apoio ao Estudo

Repositório contendo todas as atividades resolvidas do curso de POO da FECAP, abrangendo da Aula 2 até a Aula 9, com ênfase especial na **Oficina Prática PBL e Mini-Projeto Integrador (Aula 9)** integrado a um **Backend REST em C# e MySQL**.

---

## 📁 Estrutura do Repositório

```text
├── backend/
│   └── Backend/
│       ├── BackendEstudoAPI.exe       # Executável pré-compilado da API REST (C#)
│       ├── banco_estudo.sql           # Script de criação do banco de dados MySQL
│       ├── iniciar_backend.bat        # Script para inicialização rápida do backend
│       ├── mysql_config.txt           # Configuração da connection string do MySQL
│       └── Source/                    # Código-fonte da Minimal API (Program.cs, .csproj)
│
├── frontend/
│   ├── index.html                     # Plataforma FECAP com os 108 exercícios resolvidos
│   ├── index_resolvido.html           # Cópia de segurança com o gabarito oficial injetado
│   └── plataforma_estudo.html         # Aplicação web interativa da Aula 9 (Missões 1 a 10)
│
├── pbl_solucao_csharp.cs              # Código unificado em C# das 10 missões (classes, herança, polimorfismo)
├── pbl_solucao_javascript.js          # Código unificado em JavaScript (ES6) com suíte de testes
├── atividades_completas_fecap.zip     # Pacote compactado com o projeto completo
└── README.md
```

---

## 🎯 Conceitos de POO Aplicados (Aula 9 - PBL)

1. **Abstração & Classes**: Modelagem da classe `Disciplina` com atributos privados, construtor com validação de carga horária e método `ExibirResumo()`.
2. **Encapsulamento**: Classe `MetaEstudo` blindada contra sabotagens, validações defensivas em `RegistrarAvanco(minutos)` e recálculo percentual.
3. **Herança & Classes Abstratas**: Classe abstrata `Usuario` com senha protegida, herdada por `Administrador`, `Responsavel` e `Discente`.
4. **Polimorfismo Dinâmico**: Classe abstrata `SessaoEstudo` com sobrescrita de métodos em `SessaoPomodoro`, `SessaoExercicios` e `SessaoLeitura`.
5. **Polimorfismo Estático (Sobrecarga)**: Sobrecarga em `Discente.RegistrarEstudo(...)` em três assinaturas diferentes.
6. **Interfaces**: Implementação de `INotificador` (`NotificadorEmail`, `NotificadorWhatsApp`) e `IExportavelJson`.
7. **Associação & Agregação**: Vínculo entre `Responsavel` e `Discente`, e agrupamento de `Disciplina`s dentro de `TrilhaEstudo`.
8. **Composição & Dependência**: Ciclo de vida estrito em `PlanoEstudo` com `ItemCronograma`, e injeção por dependência em `ServicoAlertaResponsavel`.
9. **Interface Gráfica (GUI)**: Aplicação web em `plataforma_estudo.html` com desacoplamento total entre tela e regras de domínio.
10. **Integração com Backend**: Comunicação REST via `fetch` e `HttpClient` enviando dados para `http://localhost:5080/api/sessoes`.

---

## 🚀 Como Executar

### 1. Iniciar o Backend C#
1. Abra a pasta `backend/Backend`.
2. Dê um duplo-clique em `iniciar_backend.bat` (ou execute `BackendEstudoAPI.exe`).
3. O servidor subirá em `http://localhost:5080`. Se o MySQL local não estiver ativo, ele automaticamente entrará em modo **Fallback Local JSON**, funcionando sem interrupções.

### 2. Abrir o Frontend Interativo
1. Abra o arquivo `frontend/plataforma_estudo.html` em qualquer navegador.
2. Registre sessões de estudo (Pomodoro, Exercícios ou Leitura) e veja os pontos de experiência (XP), o avanço da meta semanal e a gravação em tempo real no backend.

### 3. Consultar as Atividades da Disciplina
1. Abra o arquivo `frontend/index.html`.
2. Todas as 108 atividades práticas das Aulas 2 a 9 e Revisão já estarão pré-preenchidas com os códigos e respostas completos.
