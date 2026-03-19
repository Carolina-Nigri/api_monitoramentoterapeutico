# 📘 Documentação Base - Monitoramento Terapêutico API

**Atualizada em:** 19/03/2026
**Última alteração no código:** 19/10/2025 (commit)
**Último merge:** 11/03/2026 (PR 13)

---

## 📑 Índice

1. [Visão Geral do Sistema](#1-visão-geral-do-sistema)
2. [Arquitetura em 4 Camadas](#2-arquitetura-em-4-camadas)
3. [Estrutura de Banco de Dados](#3-estrutura-de-banco-de-dados)
4. [Padrões e Convenções](#4-padrões-e-convenções)
5. [Autenticação e Autorização](#5-autenticação-e-autorização)
6. [Fluxo de Dados de Métricas dos Jogos](#6-fluxo-de-dados-de-métricas-dos-jogos)
7. [Modelos de Domínio Principais](#7-modelos-de-domínio-principais)
8. [Endpoints da API](#8-endpoints-da-api)
9. [Configuração e Injeção de Dependências](#9-configuração-e-injeção-de-dependências)

---

## 1. Visão Geral do Sistema

### O que é a Aplicação?

A **Monitoramento Terapêutico API** é um backend que gerencia dados de pacientes em terapia, permitindo o rastreamento de habilidades terapêuticas, metas de intervenção e métricas de desempenho coletadas de **clientes externos (jogos interativos)**.

### Principais Funcionalidades

- **Gestão de Pacientes**: Registro e administração de dados dos pacientes
- **Rastreamento de Habilidades**: Categorização e avaliação de habilidades terapêuticas
- **Metas Terapêuticas**: Definição de objetivos e acompanhamento de progresso
- **Coleta de Métricas**: Recebimento e armazenamento de desempenho de jogos interativos
- **Análise de Desempenho**: Processamento de dados para gerar dashboards e relatórios
- **Gestão de Usuários**: Controle de acessos por tipos de usuários (Terapeutas, Administradores, etc.)

### Tecnologias Utilizadas

| Componente | Tecnologia |
|-----------|-----------|
| Linguagem | C# (.NET 7+) |
| Arquitetura | Clean Architecture (4 camadas) |
| Banco de Dados | Azure Table Storage (NoSQL) |
| Autenticação | JWT (JSON Web Tokens) |
| Serialização | System.Text.Json |
| Injeção de Dependências | Autofac |
| Mapeamento de Objetos | AutoMapper |
| Logging | Application Insights (Azure) |

---

## 2. Arquitetura em 4 Camadas

A aplicação segue o padrão de **Clean Architecture** com divisão clara de responsabilidades:

### 2.1 Estrutura de Camadas

```
┌─────────────────────────────────────────────┐
│     CAMADA 1: API (MonitoramentoTerapeutico)│
│  Controllers, Endpoints, Configuração HTTP  │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│  CAMADA 2: APPLICATION (*.Application)      │
│  AppServices, DTOs, Mapeamento de Dados    │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│  CAMADA 3: DOMAIN (*.Domain)                │
│  Modelos, Serviços, Lógica de Negócio      │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│  CAMADA 4: INFRA (*.Infra.DataPersistence) │
│  Repositórios, Azure Table Storage, DB     │
└─────────────────────────────────────────────┘
```

### 2.2 Descrição Detalhada de Cada Camada

#### **Camada 1: API (MonitoramentoTerapeutico)**

Responsável por receber requisições HTTP e retornar respostas.

**Componentes:**
- **Controllers/** - Endpoints REST (ex: `MetricasDesempenhoController`)
- **Program.cs** - Configuração da aplicação e inicialização do servidor
- **Startup.cs** - Registro de serviços, middleware, autenticação
- **ApplicationSettings.cs** - Leitura de configurações do Azure Key Vault
- **IocModule.cs** - Configuração de injeção de dependências com Autofac

**Responsabilidades:**
- Validar requisições HTTP
- Invocar a camada de aplicação
- Retornar respostas apropriadas (200, 400, 500, etc.)
- Aplicar políticas de segurança e autenticação

**Exemplo:**
```csharp
[Authorize(Policy = Policies.ClienteApiPolicy)]
[HttpPost("metricas/criar")]
public async Task<IActionResult> CriarMetricaDesempenho([FromBody] MetricaDesempenhoDto metrica)
{
    var resultado = await _service.CriarMetricaDesempenho(metrica);
    return Ok(resultado);
}
```

---

#### **Camada 2: Application (MonitoramentoTerapeutico.Application)**

Orquestra a lógica entre a API e o domínio. É o "intermediário" que converte requisições em operações de negócio.

**Componentes:**
- **AppServices/** - Serviços de aplicação (ex: `MetricasDesempenhoAppService`)
- **DTOs/** - Data Transfer Objects (ex: `MetricaDesempenhoDto`)
- **Interfaces/** - Contatos de aplicação
- **ApplicationProfile.cs** - Mapeamentos AutoMapper DTO ↔ Model

**Responsabilidades:**
- Mapear DTOs para Modelos de domínio
- Invocar serviços de negócio
- Converter resultados em DTOs para retorno

**Exemplo de Fluxo:**
```
POST /api/metricas/criar { dados JSON }
    ↓
MetricasDesempenhoController
    ↓
MetricasDesempenhoAppService.CriarMetricaDesempenho(dto)
    ↓
AutoMapper: MetricaDesempenhoDto → MetricaDesempenho (Domain)
    ↓
MetricasDesempenhoService (Domain)
```

---

#### **Camada 3: Domain (MonitoramentoTerapeutico.Domain)**

O **coração da aplicação**. Contém toda a lógica de negócio e regras de validação.

**Componentes:**
- **Models/** - Classes de domínio (ex: `MetricaDesempenho`, `Paciente`)
- **Services/** - Lógica de negócio (ex: `MetricasDesempenhoService`)
- **Interfaces/** - Contratos (ex: `IMetricasDesempenhoService`)

**Responsabilidades:**
- Validar regras de negócio
- Executar operações complexas
- Garantir integridade dos dados

**Exemplo de Validação:**
```csharp
public async Task<string> CriarMetricaDesempenho(MetricaDesempenho metrica)
{
    if (metrica.Acertos > metrica.Oportunidades)
        return "Erro - Acertos não podem ser maiores que oportunidades";
    
    // Delegar ao repositório
    return await _repository.CriarMetricaDesempenhoAsync(metrica) 
        ? null 
        : "Erro ao criar métrica";
}
```

---

#### **Camada 4: Infra - Data Persistence (*.Infra.DataPersistence)**

Responsável por **acesso aos dados** e comunicação com o banco de dados.

**Componentes:**
- **AzureTableStorage/** - Implementação de repositórios para Azure
- **TableEntities/** - Entidades de banco de dados (ex: `MetricaDesempenhoEntity`)
- **Converters/** - Conversão entre TableEntity ↔ Model de Domínio
- **AzureTableDatabase.cs** - Abstração de banco de dados

**Responsabilidades:**
- Comunicar com Azure Table Storage
- Converter dados entre formatos (Entity ↔ Model)
- Gerenciar transações e consistência
- Logar exceções

**Exemplo:**
```csharp
public async Task<bool> CriarMetricaDesempenhoAsync(MetricaDesempenho metrica)
{
    var entity = _metricaConverter.Convert(metrica); // Model → Entity
    await _database.InserirEntidadeAsync("MetricaDesempenho", entity);
    return true;
}
```

---

## 3. Estrutura de Banco de Dados

A aplicação usa **Azure Table Storage**, um serviço NoSQL baseado em chave-valor.

### 3.1 Conceitos Fundamentais

| Conceito | Descrição |
|----------|-----------|
| **Table** | Equivalente a uma "tabela" no SQL. Ex: `MetricaDesempenhoEntity` |
| **PartitionKey** | Chave de partição (agrupamento). Otimiza query por intervalo |
| **RowKey** | Chave de linha (ID único dentro da partição) |
| **Entity** | Linha/registro com propriedades dinâmicas |

**Nota:** PartitionKey + RowKey = Chave composta única

### 3.2 Tabelas Principais

#### **MetricaDesempenhoEntity**

Armazena métricas de desempenho coletadas dos jogos.

```
PartitionKey: Id (ID único da métrica)
RowKey:       PacienteId (ID do paciente)

Propriedades:
├── JogoId              string  - ID do jogo que gerou a métrica
├── CategoriaHabilidade string  - Categoria da habilidade avaliada
├── Acertos             int     - Quantidade de acertos
├── Oportunidades       int     - Total de oportunidades
├── DataRegistro        DateTime- Data/hora da métrica
├── DuracaoSessao       int     - Duração em segundos
└── NivelDificuldade    int     - Nível de dificuldade (1-5)
```

**Exemplo de Registro:**
```json
{
  "PartitionKey": "550e8400-e29b-41d4-a716-446655440000",
  "RowKey": "550e8400-e29b-41d4-a716-446655440001",
  "JogoId": "jogo-memoria-01",
  "CategoriaHabilidade": "Memória",
  "Acertos": 8,
  "Oportunidades": 10,
  "DataRegistro": "2026-03-19T14:30:00Z",
  "DuracaoSessao": 300,
  "NivelDificuldade": 3
}
```

---

#### **PacienteEntity**

Armazena informações dos pacientes em terapia.

```
Propriedades:
├── Id                   string   - Identificador único
├── TerapeutaId         string   - ID do terapeuta responsável
├── Nome                string   - Nome completo
├── DataNascimento      string   - Data de nascimento
├── Diagnostico         string   - Diagnóstico/condição
├── Observacoes         string   - Observações clínicas
├── NomeUsuario         string   - Username para acesso ao jogo
├── SenhaJogo           string   - Senha (hash) para jogo
├── DataCadastro        DateTime - Data de criação
└── Ativo               bool     - Status ativo/inativo
```

---

#### **UsuarioEntity**

Armazena usuários do sistema (Terapeutas, Administradores, etc.).

```
Propriedades:
├── Id                      string   - Identificador único
├── OrganizacaoId          string   - ID da organização
├── Nome                    string   - Nome completo
├── NomeUsuario             string   - Username
├── Email                   string   - Email
├── Tipo                    string   - ADMIN, TERAPEUTA, ASSISTENTE, CUIDADOR
├── Senha                   string   - Senha (hash)
├── DataCriacao             DateTime - Data de criação
├── Ativo                   bool     - Status
└── TerapeutaResponsavelId string   - ID do supervisor (se assistente)
```

---

#### **MetaTerapeuticaEntity**

Armazena metas/objetivos terapêuticos para cada paciente.

```
Propriedades:
├── Id                  string   - Identificador da meta
├── PacienteId         string   - ID do paciente
├── Categoria          string   - Categoria da meta (ex: "Comunicação")
├── HabilidadeId       string   - ID da habilidade associada
├── Descricao          string   - Descrição da meta
├── DataInicio         DateTime - Data de início
├── DataConclusao      DateTime?- Data de conclusão (null = ativa)
├── Objetivo           int      - Objetivo percentual (ex: 80)
└── Progresso          int?     - Progresso atual (%)
```

---

#### **HabilidadeEntity**

Armazena habilidades terapêuticas que podem ser avaliadas.

```
Propriedades:
├── Id          string - Identificador único
├── Nome        string - Nome da habilidade (ex: "Seguir instruções")
├── Descricao   string - Descrição detalhada
├── Categoria   string - Categoria (ex: "Comunicação")
└── Nivel       int    - Nível de complexidade (1-5)
```

---

#### **OrganizacaoClienteEntity**

Armazena credenciais de clientes externos (jogos) que enviam métricas.

```
Propriedades:
├── Id                       string   - Identificador único
├── Nome                     string   - Nome da organização/jogo
├── ClientId                 string   - ID público (chave de API)
├── ClientSecret             string   - Senha/token (hash)
├── AdministradorPrincipalId string   - ID do admin responsável
├── Ativo                    bool     - Status
└── DataCriacao              DateTime - Data de criação
```

**Nota:** `ClientId` e `ClientSecret` são usados para autenticação OpenID Connect (jogos se conectando à API).

---

### 3.3 Padrão de PartitionKey e RowKey

| Entidade | PartitionKey | RowKey | Finalidade |
|----------|-------------|--------|-----------|
| MetricaDesempenho | Id (da métrica) | PacienteId | Eficiência: buscar por paciente |
| Paciente | TerapeutaId | Id | Agrupar por terapeuta |
| Usuario | OrganizacaoId | Id | Agrupar por organização |
| MetaTerapeutica | Id | PacienteId | Buscar metas por paciente |
| Habilidade | Categoria | Id | Buscar por categoria |

---

## 4. Padrões e Convenções

### 4.1 Padrão Model → DTO → Entity

Cada entidade segue um fluxo padronizado de transformação:

```
┌─────────────────────────────────────────────────────────┐
│  1. RECEBIMENTO (Frontend/Jogo)                         │
│     POST /api/metricas/criar                            │
│     Payload: { json com snake_case }                    │
└────────────────────┬────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────┐
│  2. CONTROLLER                                           │
│     Valida se JSON é válido                             │
│     Invoca AppService com DTO                           │
└────────────────────┬────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────┐
│  3. APP SERVICE                                         │
│     Mapeia DTO → Model (using AutoMapper)               │
│     Gera ID único (GUID)                                │
│     Invoca Domain Service                               │
└────────────────────┬────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────┐
│  4. DOMAIN SERVICE                                      │
│     Valida regras de negócio                            │
│     Verifica integridade de dados                       │
│     Retorna OK ou erro                                  │
└────────────────────┬────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────┐
│  5. REPOSITORY (Infra)                                  │
│     Mapeia Model → Entity (TwoWayConverter)              │
│     Insere em Azure Table Storage                       │
└────────────────────┬────────────────────────────────────┘
                     ↓
┌─────────────────────────────────────────────────────────┐
│  6. RESPOSTA                                             │
│     Retorna DTO no response (200 OK ou 400 erro)        │
└─────────────────────────────────────────────────────────┘
```

### 4.2 Convenções de Nomenclatura

| Elemento | Padrão | Exemplo |
|----------|--------|---------|
| Nome de Classes | PascalCase | `MetricaDesempenho`, `HabilidadesAppService` |
| Nomes de Propriedades (C#) | PascalCase | `PacienteId`, `DataRegistro` |
| Nomes de Propriedades (JSON) | snake_case | `paciente_id`, `data_registro` |
| Nome de Tabelas | Entity com sufixo "Entity" | `MetricaDesempenhoEntity` |
| Nome de Interfaces | Prefixo I | `IMetricasDesempenhoService` |
| Nome de Repositórios | Sufixo TableStorage | `MetricasDesempenhoTableStorage` |
| Nome de DTOs | Sufixo Dto | `MetricaDesempenhoDto` |

### 4.3 Conversão JSON com JsonPropertyName

A API usa `System.Text.Json` com ajuste de casos. DTOs mapeiam automaticamente:

```csharp
public class MetricaDesempenhoDto
{
    [JsonPropertyName("paciente_id")]
    public string PacienteId { get; set; }
    
    [JsonPropertyName("jogo_id")]
    public string JogoId { get; set; }
}
```

**Recebimento:**
```json
POST /api/metricas/criar
{
  "paciente_id": "123",
  "jogo_id": "jogo-01"
}
```

**Resposta:**
```json
{
  "paciente_id": "123",
  "jogo_id": "jogo-01"
}
```

### 4.4 AutoMapper ReverseMap

Mapeamentos bidirecionais:

```csharp
// Em ApplicationProfile.cs
CreateMap<MetricaDesempenho, MetricaDesempenhoDto>().ReverseMap();
// Permite: DTO → Model E Model → DTO automaticamente
```

---

## 5. Autenticação e Autorização

### 5.1 Dois Tipos de Autenticação

| Tipo | Quem | Como | Uso |
|------|------|------|-----|
| **Usuário Site** | Terapeutas, Administradores | Username + Senha → JWT | Acessar dashboard web |
| **Cliente API** | Jogos (aplicações externas) | ClientId + ClientSecret → JWT | Enviar métricas |

### 5.2 Fluxo de Autenticação de Usuário

```
1. Usuário entra login/senha
   POST /api/auth/login
   { "nomeUsuario": "terapeuta01", "senha": "hash123" }

2. Controller chama AuthAppService
   ↓
3. AuthService valida credenciais
   - Busca usuário no banco
   - Compara senha (hash)
   ↓
4. Se válido, gera JWT token
   - Inclui claims: nome, tipo, organização
   - Token expira em X minutos
   
5. Retorna token ao frontend
   Response: { "token": "eyJhbGc..." }

6. Frontend armazena token (localStorage)

7. Todas as requisições incluem:
   Authorization: Bearer eyJhbGc...
```

### 5.3 Fluxo de Autenticação de Cliente Externo (Jogo)

```
1. Jogo se autentica (background, sem usuário)
   POST /api/auth/autenticar-cliente
   { "clientId": "jogo-memoria-01", "clientSecret": "abc123hash" }

2. AuthService busca OrganizacaoCliente no banco
   - Valida ClientId existe
   - Compara ClientSecret
   ↓
3. Se válido, gera JWT token
   - Inclui claim: group = "CLIENTE"
   - Token expira em X minutos

4. Jogo recebe token

5. Jogo envia métricas com token:
   POST /api/metricas/criar
   Authorization: Bearer eyJhbGc...
   { "paciente_id": "123", ... }
```

### 5.4 Políticas de Autorização

Definidas em `Startup.cs`, controlam acesso aos endpoints:

```csharp
services.AddAuthorizationBuilder()
    .AddPolicy("usuario-site-policy", policy =>
        policy.RequireClaim("group", "USUARIO"))
    
    .AddPolicy("cliente-api-policy", policy =>
        policy.RequireClaim("group", "CLIENTE"))
    
    .AddPolicy("terapeuta-policy", policy =>
        policy.RequireClaim("group", "USUARIO")
               .RequireClaim(ClaimTypes.Role, "TERAPEUTA", "ADMIN"))
```

**Aplicação nos Controllers:**

```csharp
[Authorize(Policy = Policies.ClienteApiPolicy)]
[HttpPost("criar")]
public async Task<IActionResult> CriarMetricaDesempenho(...)
{
    // Apenas clientes (jogos) podem chamar
}

[Authorize(Policy = Policies.TerapeutaPolicy)]
[HttpGet("relatorio")]
public async Task<IActionResult> GerarRelatorio(...)
{
    // Apenas terapeutas e admins podem chamar
}
```

### 5.5 Claims e Roles

**JWT Token Decodificado (Exemplo):**

```json
{
  "sub": "550e8400-e29b-41d4-a716-446655440000",
  "group": "USUARIO",
  "role": "TERAPEUTA",
  "nome": "Dra. Maria",
  "organizacao_id": "org-123",
  "exp": 1710946800,
  "iat": 1710860400
}
```

| Claim | Significado |
|-------|-----------|
| `sub` | Subject - ID do usuário |
| `group` | Tipo de acesso: USUARIO (site) ou CLIENTE (API) |
| `role` | Papel: ADMIN, TERAPEUTA, ASSISTENTE, CUIDADOR |
| `exp` | Expiration - Timestamp de expiração |

---

## 6. Fluxo de Dados de Métricas dos Jogos

Este é o **fluxo mais importante** para entender como os dados dos jogos são coletados e processados.

### 6.1 Visão Geral do Fluxo

```
┌──────────────────────┐
│  JOGO INTERATIVO     │  Paciente jogando
│ (Cliente Externo)    │  Coletando dados
└──────────┬───────────┘
           │
           │ 1. Jogo autentica-se
           │ POST /api/auth/autenticar-cliente
           │ { clientId, clientSecret }
           ↓
┌──────────────────────────────────────┐
│ BACKEND - CAMADA API                 │
│ Verifica credenciais do jogo         │
└──────────┬───────────────────────────┘
           │
           │ 2. Retorna JWT token
           │ { token: "eyJhbGc..." }
           ↓
┌──────────────────────────────────────┐
│ JOGO - Com token válido              │
│ Aguarda fim da sessão do paciente    │
└──────────┬───────────────────────────┘
           │
           │ 3. Envia métricas da sessão
           │ POST /api/metricas/criar
           │ Authorization: Bearer ...
           │ Body: { paciente_id, jogo_id, 
           │         acertos, oportunidades, ... }
           ↓
┌──────────────────────────────────────┐
│ BACKEND - CAMADA API                 │
│ MetricasDesempenhoController.criar() │
└──────────┬───────────────────────────┘
           │ 4. Valida autorização (ClienteApiPolicy)
           │ 5. Valida JSON da métrica
           ↓
┌──────────────────────────────────────┐
│ CAMADA APPLICATION                   │
│ MetricasDesempenhoAppService         │
│ - Mapeia DTO → Model                 │
│ - Gera GUID único                    │
│ - Invoca domain service              │
└──────────┬───────────────────────────┘
           │
           ↓
┌──────────────────────────────────────┐
│ CAMADA DOMAIN                        │
│ MetricasDesempenhoService            │
│ - Valida: pacienteId não vazio       │
│ - Valida: acertos ≤ oportunidades    │
│ - Valida: duracao > 0                │
│ - Valida: nível dificuldade válido   │
└──────────┬───────────────────────────┘
           │
           ↓
┌──────────────────────────────────────┐
│ CAMADA INFRA                         │
│ MetricasDesempenhoTableStorage       │
│ - Converte Model → Entity            │
│ - Insere em Azure Table Storage      │
└──────────┬───────────────────────────┘
           │
           ↓
┌──────────────────────────────────────┐
│ AZURE TABLE STORAGE                  │
│ Métrica armazenada com sucesso       │
└──────────┬───────────────────────────┘
           │
           │ Resposta: 200 OK
           │ { DTO da métrica criada }
           ↓
┌──────────────────────────────────────┐
│ JOGO                                 │
│ Recebe confirmação e segue sua vida  │
└──────────────────────────────────────┘
```

### 6.2 Detalhes de Cada Etapa

#### **Etapa 1: Autenticação do Jogo**

```http
POST https://api.monitoramentoterapeutico.com/api/auth/autenticar-cliente
Content-Type: application/json

{
  "clientId": "jogo-memoria-01",
  "clientSecret": "hash_da_senha_criptografada"
}
```

**O que Acontece no Backend:**
1. Controller `AuthController.AutenticarCliente()` recebe requisição
2. Chama `AuthAppService.AutenticarCliente()`
3. AuthService busca no banco: 
   ```csharp
   var org = await _organizacaoClienteService
       .BuscarOrganizacaoPorClientId("jogo-memoria-01");
   ```
4. Valida se `ClientSecret` matches
5. Se OK, gera JWT com `group: "CLIENTE"`

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

---

#### **Etapa 2-3: Envio de Métricas**

```http
POST https://api.monitoramentoterapeutico.com/api/metricas/criar
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "paciente_id": "550e8400-e29b-41d4-a716-446655440001",
  "jogo_id": "jogo-memoria-01",
  "categoria_habilidade": "Memória de Trabalho",
  "acertos": 8,
  "oportunidades": 10,
  "data_registro": "2026-03-19T14:30:00Z",
  "duracao_sessao": 300,
  "nivel_dificuldade": 3
}
```

**Campo por Campo:**

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-----------|-----------|
| `paciente_id` | string (UUID) | ✅ | ID do paciente que jogou |
| `jogo_id` | string | ✅ | ID único do jogo |
| `categoria_habilidade` | string | ✅ | Qual habilidade foi avaliada |
| `acertos` | int | ✅ | Quantas questões acertou |
| `oportunidades` | int | ✅ | Total de questões |
| `data_registro` | datetime | ✅ | Quando terminou a sessão |
| `duracao_sessao` | int | ✅ | Duração em segundos |
| `nivel_dificuldade` | int (1-5) | ✅ | Nível do desafio |

---

#### **Etapa 4-5: Processamento no Backend**

**MetricasDesempenhoController:**
```csharp
[Authorize(Policy = Policies.ClienteApiPolicy)]  // ← Verifica se é cliente
[HttpPost("criar")]
public async Task<IActionResult> CriarMetricaDesempenho(
    [FromBody] MetricaDesempenhoDto metrica)
{
    if (metrica == null)
        return BadRequest("Métrica obrigatória");
    
    try
    {
        // Invoca aplicação
        var resultado = await _metricasDesempenhoAppService
            .CriarMetricaDesempenho(metrica);
        
        if (string.IsNullOrEmpty(resultado))
            return Ok(metrica);  // ✅ Sucesso
        else
            return BadRequest(resultado);  // ❌ Erro de negócio
    }
    catch (Exception ex)
    {
        return BadRequest(ex.Message);  // ❌ Erro à exceção
    }
}
```

**MetricasDesempenhoAppService:**
```csharp
public async Task<string> CriarMetricaDesempenho(MetricaDesempenhoDto metricaDto)
{
    // Mapea DTO → Model de domínio
    var metrica = _mapper.Map<MetricaDesempenho>(metricaDto);
    
    // Gera ID único se não tiver
    metrica.Id = Guid.NewGuid().ToString();
    
    // Delega ao domain service
    return await _service.CriarMetricaDesempenho(metrica);
}
```

**MetricasDesempenhoService (Domain):**
```csharp
public async Task<string> CriarMetricaDesempenho(MetricaDesempenho metrica)
{
    // Validações de regra de negócio
    if (string.IsNullOrWhiteSpace(metrica.PacienteId))
        return "Erro - PacienteId obrigatório";
    
    if (metrica.Acertos > metrica.Oportunidades)
        return "Erro - Acertos não podem > oportunidades";
    
    if (metrica.DuracaoSessao < 0)
        return "Erro - Duração não pode ser negativa";
    
    // ✅ Validações OK, insere no banco
    return await _repository.CriarMetricaDesempenhoAsync(metrica) 
        ? null 
        : "Erro ao criar métrica";
}
```

**MetricasDesempenhoTableStorage (Repository):**
```csharp
public async Task<bool> CriarMetricaDesempenhoAsync(
    MetricaDesempenho metrica)
{
    try
    {
        // Converte Model → Entity (estrutura de BD)
        var entity = _metricaConverter.Convert(metrica);
        
        // Insere em Azure Table Storage
        await _database.InserirEntidadeAsync(
            nameof(MetricaDesempenhoEntity), 
            entity);
        
        return true;  // ✅ Sucesso
    }
    catch (Exception ex)
    {
        // Log para diagnosticar
        _logger.RegistrarException(ex, new Dictionary<string, string>
        {
            { "Método", "CriarMetricaDesempenhoAsync" },
            { "Métrica", JsonSerializer.Serialize(metrica) }
        });
        throw;  // Propaga erro
    }
}
```

---

#### **Etapa 6: Armazenamento no Banco**

A métrica é inserida como nova linha em `MetricaDesempenhoEntity`:

```json
{
  "PartitionKey": "550e8400-uuid-da-metrica",
  "RowKey": "550e8400-id-do-paciente",
  "JogoId": "jogo-memoria-01",
  "CategoriaHabilidade": "Memória de Trabalho",
  "Acertos": 8,
  "Oportunidades": 10,
  "DataRegistro": "2026-03-19T14:30:00.0000000Z",
  "DuracaoSessao": 300,
  "NivelDificuldade": 3,
  "Timestamp": "2026-03-19T15:45:22.1234567Z",
  "ETag": "W/\"datetime'2026-03-19T15:45:22.1234567Z'\""
}
```

---

### 6.3 Como as Métricas são Exibidas no Frontend

Uma vez armazenadas, as métricas podem ser consultadas:

#### **1. Listar Métricas de um Paciente**

```http
GET https://api.monitoramentoterapeutico.com/api/metricas/listar?pacienteId=550e8400-id-do-paciente
Authorization: Bearer eyJhbGc... (token de terapeuta)
```

**Fluxo:**
1. Controller valida `pacienteId`
2. AppService invoca domain service
3. Domain service valida (terapeuta pode ver paciente?)
4. Repository busca todas as métricas:
   ```csharp
   // Query: "RowKey == pacienteId"
   var metricas = await _database.BuscarTodasEntidadesAsync<MetricaDesempenhoEntity>(
       nameof(MetricaDesempenhoEntity),
       m => m.RowKey == pacienteId
   );
   ```
5. Mapeia Entities → DTOs
6. Retorna ao frontend

**Resposta:**
```json
[
  {
    "id": "550e8400-uuid-1",
    "paciente_id": "550e8400-id-do-paciente",
    "jogo_id": "jogo-memoria-01",
    "categoria_habilidade": "Memória",
    "acertos": 8,
    "oportunidades": 10,
    "data_registro": "2026-03-19T14:30:00Z",
    "duracao_sessao": 300,
    "nivel_dificuldade": 3
  },
  {
    "id": "550e8400-uuid-2",
    "paciente_id": "550e8400-id-do-paciente",
    "jogo_id": "jogo-memoria-01",
    "categoria_habilidade": "Memória",
    "acertos": 9,
    "oportunidades": 10,
    "data_registro": "2026-03-19T15:00:00Z",
    "duracao_sessao": 280,
    "nivel_dificuldade": 4
  }
]
```

#### **2. Frontend Processa e Exibe**

O frontend (React/TypeScript) recebe as métricas e:
- Cria gráficos de evolução (acertos ao longo do tempo)
- Calcula percentuais (8/10 = 80%)
- Agrupa por categoria/dificuldade
- Exibe em dashboard do terapeuta

---

## 7. Modelos de Domínio Principais

### 7.1 MetricaDesempenho

```csharp
public class MetricaDesempenho
{
    public string Id { get; set; }                 // UUID único
    public string PacienteId { get; set; }         // FK → Paciente
    public string JogoId { get; set; }             // ID do jogo origem
    public string CategoriaHabilidade { get; set; }// Ex: "Memória"
    public int Acertos { get; set; }               // Quantidade acertos
    public int Oportunidades { get; set; }         // Total tentativas
    public DateTime DataRegistro { get; set; }     // Timestamp
    public int DuracaoSessao { get; set; }         // Segundos
    public int NivelDificuldade { get; set; }      // 1-5
}
```

---

### 7.2 Paciente

```csharp
public class Paciente
{
    public string Id { get; set; }                 // UUID
    public string TerapeutaId { get; set; }        // FK → Usuario terapeuta
    public string Nome { get; set; }               // Nome completo
    public string DataNascimento { get; set; }     // Data em string
    public string Diagnostico { get; set; }        // Diagnóstico clínico
    public string Observacoes { get; set; }        // Notas adicionais
    public string NomeUsuario { get; set; }        // Username para jogo
    public string SenhaJogo { get; set; }           // Hash da senha
    public DateTime DataCadastro { get; set; }     // Criação
    public bool Ativo { get; set; }                // Status
}
```

---

### 7.3 Usuario

```csharp
public class Usuario
{
    public string Id { get; set; }                      // UUID
    public string OrganizacaoId { get; set; }          // FK → Org
    public string Nome { get; set; }                    // Nome
    public string NomeUsuario { get; set; }             // Username site
    public string Email { get; set; }                   // Email
    public string Tipo { get; set; }                    // ADMIN, TERAPEUTA, etc
    public string Senha { get; set; }                   // Hash
    public DateTime DataCriacao { get; set; }           // Criação
    public bool Ativo { get; set; }                     // Status
    public string TerapeutaResponsavelId { get; set; }  // FK (se assistente)
}
```

---

### 7.4 MetaTerapeutica

```csharp
public class MetaTerapeutica
{
    public string Id { get; set; }             // UUID
    public string PacienteId { get; set; }     // FK → Paciente
    public string Categoria { get; set; }      // Ex: "Comunicação"
    public string HabilidadeId { get; set; }   // FK → Habilidade
    public string Descricao { get; set; }      // Descrição
    public DateTime DataInicio { get; set; }   // Início
    public DateTime? DataConclusao { get; set; }// Conclusão (nullable)
    public int Objetivo { get; set; }          // Objetivo %
    public int? Progresso { get; set; }        // Progresso atual %
}
```

---

### 7.5 Habilidade

```csharp
public class Habilidade
{
    public string Id { get; set; }         // UUID
    public string Nome { get; set; }       // "Seguir instruções"
    public string Descricao { get; set; }  // Detalhes
    public string Categoria { get; set; }  // "Comunicação"
    public int Nivel { get; set; }         // 1-5
}
```

---

### 7.6 OrganizacaoCliente

```csharp
public class OrganizacaoCliente
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nome { get; set; }                    // Ex: "Jogo Memória"
    public string ClientId { get; set; }               // Chave pública
    public string ClientSecret { get; set; }           // Chave privada (hash)
    public string AdministradorPrincipalId { get; set; }// FK → Usuario
    public bool Ativo { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
```

---

## 8. Endpoints da API

### 8.1 Autenticação

| Método | Endpoint | Autenticação | Descrição |
|--------|----------|-------------|-----------|
| POST | `/api/auth/login` | ❌ Nenhuma | Usuário faz login com username/senha |
| POST | `/api/auth/autenticar-cliente` | ❌ Nenhuma | Jogo se autentica com ClientId/Secret |
| PUT | `/api/auth/alterar-senha` | ✅ JWT (Usuário) | Usuário altera sua senha |
| PUT | `/api/auth/alterar-senha-paciente` | ✅ JWT (Paciente) | Paciente altera senha do jogo |

---

### 8.2 Métricas de Desempenho

| Método | Endpoint | Autorização | Descrição |
|--------|----------|------------|-----------|
| POST | `/api/metricas/criar` | Cliente API | Jogo envia nova métrica |
| GET | `/api/metricas/listar` | Usuário Site | Terapeuta lista métricas por paciente |

**Exemplo: Criar Métrica (do Jogo)**
```http
POST /api/metricas/criar
Authorization: Bearer TOKEN_CLIENTE
Content-Type: application/json

{
  "paciente_id": "550e8400-...",
  "jogo_id": "jogo-01",
  "categoria_habilidade": "Memória",
  "acertos": 8,
  "oportunidades": 10,
  "data_registro": "2026-03-19T14:30:00Z",
  "duracao_sessao": 300,
  "nivel_dificuldade": 3
}

Response: 200 OK
{
  "id": "550e8400-...",
  "paciente_id": "550e8400-...",
  ...
}
```

**Exemplo: Listar Métricas (do Terapeuta)**
```http
GET /api/metricas/listar?pacienteId=550e8400-...
Authorization: Bearer TOKEN_TERAPEUTA

Response: 200 OK
[
  { ... métrica 1 ... },
  { ... métrica 2 ... }
]
```

---

### 8.3 Pacientes

| Método | Endpoint | Autorização | Descrição |
|--------|----------|------------|-----------|
| POST | `/api/pacientes/criar` | Terapeuta | Terapeuta cria novo paciente |
| GET | `/api/pacientes/listar` | Terapeuta | Lista seus pacientes |
| GET | `/api/pacientes/{id}` | Terapeuta | Busca dados de um paciente |
| PUT | `/api/pacientes/{id}` | Terapeuta | Atualiza dados do paciente |
| DELETE | `/api/pacientes/{id}` | Terapeuta | Deleta paciente |

---

### 8.4 Metas Terapêuticas

| Método | Endpoint | Autorização | Descrição |
|--------|----------|------------|-----------|
| POST | `/api/metas/criar` | Terapeuta | Cria nova meta para paciente |
| GET | `/api/metas/listar` | Terapeuta | Lista metas do paciente |
| PUT | `/api/metas/{id}` | Terapeuta | Atualiza meta (progresso, conclusão) |

---

### 8.5 Habilidades

| Método | Endpoint | Autorização | Descrição |
|--------|----------|------------|-----------|
| GET | `/api/habilidades/listar` | Público | Lista todas as habilidades |
| GET | `/api/habilidades/{id}` | Público | Detalhes de uma habilidade |

---

## 9. Configuração e Injeção de Dependências

### 9.1 Inicialização da Aplicação (Program.cs)

```csharp
var builder = WebApplication.CreateBuilder(args);

// 1. Lê configurações do Azure Key Vault
var keyVaultName = builder.Configuration["KeyVaultName"];
var keyVaultUri = new Uri($"https://{keyVaultName}.vault.azure.net/");
builder.Configuration.AddAzureKeyVault(keyVaultUri, new DefaultAzureCredential());

// 2. Define Autofac como provedor de IoC
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// 3. Configura serviços (JWT, CORS, Swagger, etc.)
var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);

// 4. Configura container de injeção Autofac
builder.Host.ConfigureContainer<Autofac.ContainerBuilder>(startup.ConfigureContainer);

// 5. Executa aplicação
var app = builder.Build();
startup.Configure(app, app.Environment);
app.Run();
```

---

### 9.2 Registro de Serviços (Startup.cs)

```csharp
public void ConfigureServices(IServiceCollection services)
{
    // Configurações gerais
    services.AddSingleton<IApplicationSettings>(_configuracaoAplicacao);
    services.AddAutoMapper(typeof(ApplicationProfile));
    
    // CORS (permite requisições do frontend)
    services.AddCors(options =>
    {
        options.AddPolicy("AllowReactApp", builder =>
        {
            builder
                .WithOrigins(_configuracaoAplicacao.FrontEndUrl)
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });
    
    // Controllers
    services.AddControllers();
    services.AddEndpointsApiExplorer();
    
    // Swagger (documentação interativa)
    services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo 
        { 
            Title = "Monitoramento Terapêutico API", 
            Version = "v1"
        });
        c.AddSecurityDefinition("Bearer", ...);
    });
    
    // Application Insights (logging centralizado)
    services.AddSingleton<IApplicationLogger, ApplicationInsightsLogger>();
    
    // Autenticação JWT
    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuracaoAplicacao.BackEndUrl,
                ValidAudience = AppConstants.AudienceToken.GenericAudience,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuracaoAplicacao.JwtKey))
            };
        });
    
    // Autorização (políticas)
    services.AddAuthorizationBuilder()
        .AddPolicy(Policies.UsuarioSitePolicy, ...)
        .AddPolicy(Policies.ClienteApiPolicy, ...);
}
```

---

### 9.3 Registro de Dependências (IocModule.cs)

```csharp
public class IocModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // App Services (camada de aplicação)
        builder.RegisterType<MetricasDesempenhoAppService>()
            .As<IMetricasDesempenhoAppService>();
        
        // Domain Services (lógica de negócio)
        builder.RegisterType<MetricasDesempenhoService>()
            .As<IMetricasDesempenhoService>();
        
        // Repositories (acesso a dados)
        builder.RegisterType<MetricasDesempenhoTableStorage>()
            .As<IMetricasDesempenhoRepository>();
        
        // Converters (transformação de dados)
        builder.RegisterType<MetricaDesempenhoConverter>()
            .As<ITwoWayConverter<MetricaDesempenhoEntity, MetricaDesempenho>>();
        
        // Database
        builder.RegisterType<AzureTableDatabase>()
            .As<IAzureTableDatabase>();
    }
}
```

---

### 9.4 Injeção de Dependências em Controllers

```csharp
[ApiController]
[Route("api/metricas")]
public class MetricasDesempenhoController(
    IMetricasDesempenhoAppService metricasService) : ControllerBase
{
    // O Autofac injeta automaticamente
    private readonly IMetricasDesempenhoAppService _metricasService = metricasService;
    
    [HttpPost("criar")]
    public async Task<IActionResult> CriarMetrica([FromBody] MetricaDesempenhoDto dto)
    {
        var resultado = await _metricasService.CriarMetricaDesempenho(dto);
        return Ok(resultado);
    }
}
```

---

### 9.5 Configurações (appsettings.json)

```json
{
  "KeyVaultName": "monitoramentoterapeutico",
  "AppConfiguration": {
    "FrontEndUrl": "https://app.monitoramentoterapeutico.com",
    "BackEndUrl": "https://api.monitoramentoterapeutico.com",
    "AppInsightsConnectionString": "InstrumentationKey=...",
    "AzureTableStorageConnectionString": "DefaultEndpointsProtocol=https;...",
    "JwtKey": "sua-chave-secreta-super-segura-min-32-chars"
  }
}
```

---

## 📝 Resumo Executivo

### Para um Novo Desenvolvedor:

1. **Entenda as 4 Camadas:**
   - API recebe requisições
   - Application orquestra com DTOs
   - Domain valida regras
   - Infra acessa dados

2. **Todo modelo segue o fluxo:**
   - DTO (JSON) → Model (Domain) → Entity (Banco)

3. **Dois tipos de acesso:**
   - Usuários autenticam com username/senha (JWT do site)
   - Clientes autenticam com ClientId/Secret (JWT da API)

4. **Métricas dos jogos vêm assim:**
   - Jogo autentica
   - Jogo envia POST com dados
   - Backend valida, armazena
   - Terapeuta consulta depois

5. **Tudo é armazenado em:**
   - Azure Table Storage (banco NoSQL chave-valor)
   
---

## 📞 Dúvidas Frequentes

**P: Como adiciono um novo endpoint?**
R: Crie um método no Controller, um AppService, Domain Service, e Repository. Siga o padrão DTO → Model → Entity.

**P: Como funciona o banco de dados?**
R: Azure Table Storage é NoSQL chave-valor. PartitionKey agrupa dados, RowKey é o ID único na partição.

**P: Posso usar SQL diretamente?**
R: Não, só Azure Table Storage. Use os métodos em `IAzureTableDatabase` e LINQ-to-Entities.

**P: Como debugo uma métrica não salva?**
R: Verifique: 1) autenticação (policy), 2) validações no Domain Service, 3) exceções no Repository, 4) Application Insights logs.

**P: Onde coloco lógica de negócio?**
R: No `Domain/Service*`. Controllers e AppServices devem ser finos.

---

**Documento Versão 1.0 - Atualizado em 19/03/2026**
