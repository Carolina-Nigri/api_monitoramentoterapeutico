# 📚 Documentação da Arquitetura - Sistema de Monitoramento Terapêutico (Base)

**Data do PR de referência:** 11/03/2026
**Documentação atualizada em:** 18/03/2026
**Escopo:** Arquitetura, estrutura e padrões do backend (base)  

---

## 📖 Índice

1. [Visão Geral do Sistema](#visão-geral-do-sistema)
2. [Arquitetura em Camadas](#arquitetura-em-camadas)
3. [Entidades Principais do Sistema](#entidades-principais-do-sistema)
4. [Padrões de Desenvolvimento](#padrões-de-desenvolvimento)
5. [Fluxo de Requisição (Request-Response)](#fluxo-de-requisição)
6. [Banco de Dados](#banco-de-dados)
7. [Autenticação e Autorização](#autenticação-e-autorização)
8. [Estrutura de Projetos .NET](#estrutura-de-projetos-net)

---

## Visão Geral do Sistema

O **Sistema de Monitoramento Terapêutico** é uma aplicação ASP.NET Core 9 desenvolvida para gerenciar e acompanhar sessões terapêuticas, habilidades de pacientes e métricas de desempenho.

### Características Principais
- **Gestão de Pacientes:** Criar, atualizar, excluir e listar pacientes associados a terapeutas
- **Sessões Interativas:** Registrar e rastrear sessões de intervenção terapêutica
- **Avaliação de Habilidades:** Registrar o progresso de habilidades específicas durante sessões
- **Metas Terapêuticas:** Definir metas de desempenho para pacientes
- **Métricas de Desempenho:** Acompanhar métricas customizáveis de progresso
- **Gestão de Usuários:** Controlar terapeutas, assistentes, cuidadores e pacientes
- **Multi-tenancy Leve:** Suporte a múltiplas organizações cliente

### Stack Tecnológico
- **Framework:** ASP.NET Core 9
- **Banco de Dados:** Azure Table Storage (NoSQL)
- **ORM/Mapping:** AutoMapper
- **Injeção de Dependência:** Autofac
- **Autenticação:** JWT Bearer Token
- **Logging:** Azure Application Insights
- **Documentação API:** Swagger (OpenAPI)
- **Serialização:** System.Text.Json

---

## Arquitetura em Camadas

O projeto segue o padrão **Clean Architecture** com 4 camadas principais, organizado em 5 projetos .NET:

```
┌─────────────────────────────────────────┐
│  Camada de Apresentação (API)           │
│  MonitoramentoTerapeutico/              │
│  - Controllers                          │
│  - Autenticação JWT                     │
│  - Endpoints REST                       │
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│  Camada de Aplicação                    │
│  MonitoramentoTerapeutico.Application/  │
│  - AppServices                          │
│  - DTOs (Data Transfer Objects)         │
│  - AutoMapper Profiles                  │
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│  Camada de Domínio (Lógica de Negócio) │
│  MonitoramentoTerapeutico.Domain/       │
│  - Services (Regras de Negócio)         │
│  - Modelos de Domínio                   │
│  - Interfaces de Repositórios           │
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│  Camada de Infraestrutura (Persistência)│
│  MonitoramentoTerapeutico.Infra.        │
│  DataPersistence/                       │
│  - Repositórios (TableStorage)          │
│  - Table Entities                       │
│  - Conversores Bidireccionais           │
└─────────────────────────────────────────┘
        │
        └──────────────────────┐
                               │
┌──────────────────────────────▼─────────┐
│  Camada de Infraestrutura (Utilitários)│
│  MonitoramentoTerapeutico.Shared/      │
│  - Constantes e Enums                  │
│  - Interfaces de Logger                │
│  - Utilidades (Hash, Formatação)       │
└─────────────────────────────────────────┘
```

### Detalhes de Cada Camada

#### **1. Camada de Apresentação (Controllers)**
- **Responsabilidade:** Receber requisições HTTP, chamar AppServices, retornar respostas
- **Localização:** `MonitoramentoTerapeutico/Controllers/`
- **Exemplo:** `PacientesController` → Endpoints CRUD para pacientes
- **Autenticação:** Todos os endpoints requerem JWT Bearer Token (exceto `/api/auth/login`)
- **Autorização:** Baseada em Policies (JWT Claims)

#### **2. Camada de Aplicação (AppServices)**
- **Responsabilidade:** Orquestrar lógica de negócio, converter DTOs para Modelos de Domínio
- **Localização:** `MonitoramentoTerapeutico.Application/`
- **Fluxo:** DTO (entrada) → Modelo de Domínio → Domain Service → DTO (saída)
- **Exemplo:** `PacientesAppService` → Valida DTO, chama PacientesService
- **Convenção:** Uma AppService por entidade principal

#### **3. Camada de Domínio (Services)**
- **Responsabilidade:** Implementar lógica de negócio, validar regras, chamar repositórios
- **Localização:** `MonitoramentoTerapeutico.Domain/`
- **Estrutura:** 
  - `Services/` → Implementação de serviços de negócio
  - `Models/` → Modelos de domínio (classes com dados + métodos de negócio)
  - `Interfaces/` → Contratos (IServices, IRepositories)
- **Exemplo:** `PacientesService` → Lógica de criar/atualizar/deletar paciente

#### **4. Camada de Infraestrutura (Persistência)**
- **Responsabilidade:** Acesso a dados, mapeamento entre Modelos e Tabelas
- **Localização:** `MonitoramentoTerapeutico.Infra.DataPersistence/`
- **Componentes:**
  - **TableEntities:** Reproduzem estrutura das tabelas Azure Table Storage
  - **Repositories:** Implementam operações CRUD contra Azure Table Storage
  - **Converters:** Convertem bidireccionalmente entre TableEntity ↔ Modelo de Domínio
  - **AzureTableFactory e AzureTableDatabase:** Gerenciam conexão com Azure

#### **5. Camada Compartilhada (Utilities)**
- **Responsabilidade:** Utilitários reutilizáveis, constantes, logging
- **Localização:** `MonitoramentoTerapeutico.Shared/`
- **Conteúdo:**
  - `AppConstants.cs` → Políticas JWT, tipos de usuário, audiência
  - `ApplicationInsightsLogger.cs` → Logger centralizado
  - `Utilities/` → HashUtils, DateUtils, etc.

---

## Entidades Principais do Sistema

### 1. **Usuário (Usuario)**

Representa qualquer usuário do sistema (terapeuta, cuidador, paciente, administrador).

**Campos Principais:**
- `id` (GUID) - Identificador único
- `nome` - Nome completo do usuário
- `email` - Email único do usuário
- `tipoUsuario` - Enum: Administrador, Terapeuta, Assistente, Cuidador, Paciente
- `organizacaoId` - FK referenciando OrganizacaoCliente (multi-tenancy)
- `dataCriacao` - Data de cadastro
- `ativo` - Flag de ativação

**Padrão de Armazenamento:**
- **PartitionKey:** "Usuario" (estática)
- **RowKey:** userId

**Controllers:** `UsuariosController` - Endpoints CRUD

---

### 2. **Organização Cliente (OrganizacaoCliente)**

Representa uma organização/empresa que utiliza o sistema (e.g., clínica de fonoaudiologia).

**Campos Principais:**
- `id` (GUID) - Identificador único
- `nome` - Nome da organização
- `clientSecret` - Chave de autenticação da organização
- `dataCriacao` - Data de cadastro

**Padrão de Armazenamento:**
- **PartitionKey:** "OrganizacaoCliente" (estática)
- **RowKey:** organizacaoId

**Relacionamentos:** 
- Usuários pertencem a uma organização
- Pacientes pertencem a uma organização (via FK em OrganizacaoClienteId)

---

### 3. **Paciente (Paciente)**

Representa um paciente/cliente recebendo intervenção terapêutica.

**Campos Principais:**
- `id` (GUID) - Identificador único
- `terapeutaId` - FK referenciando Usuário (terapeuta responsável)
- `nome` - Nome do paciente
- `dataNascimento` - Data de nascimento (formato string)
- `diagnostico` - Diagnóstico ou descrição
- `observacoes` - Observações adicionais
- `nomeUsuario` - Username para login no jogo
- `senhaJogo` - Senha hasheada para jogo
- `dataCadastro` - Data de cadastro
- `ativo` - Flag de ativação

**Padrão de Armazenamento:**
- **PartitionKey:** "Paciente" (estática)
- **RowKey:** pacienteId

**Relacionamentos:**
- Cuidadores (tabela CuidadorPaciente - muitos-para-muitos)
- Sessões Interativas (muitos)
- Metas Terapêuticas (muitos)

**Controllers:** `PacientesController`

---

### 4. **Sessão Interativa (SessaoInterativa)**

Representa uma sessão de avaliação/intervenção terapêutica com paciente.

**Campos Principais:**
- `id` (GUID) - Identificador único
- `pacienteId` - FK referenciando Paciente
- `usuarioId` - FK referenciando Usuário (terapeuta que conduziu)
- `dataHora` - Data e hora da sessão
- `habilidades` - Lista de HabilidadeAvaliada (avaliações feitas nesta sessão)

**Padrão de Armazenamento:**
- **PartitionKey:** "SessaoInterativa" (estática)
- **RowKey:** sessaoId

**Relacionamentos:**
- 1 Paciente para N Sessões
- 1 Usuário para N Sessões
- N Habilidades Avaliadas para 1 Sessão (PartitionKey em HabilidadeAvaliada)

**Controllers:** `SessaoInterativaController`

**Importância:** Centro do sistema - toda avaliação de progresso é feita dentro de uma sessão.

---

### 5. **Habilidades (Habilidade)**

Representa uma habilidade específica que pode ser avaliada em sessões.

**Campos Principais:**
- `id` - Identificador único (string, não GUID - ex: "ESDM-N1-001")
- `nome` - Nome da habilidade (ex: "Seguir instruções simples")
- `descricao` - Descrição detalhada (opcional)
- `categoriaId` - FK opcional para agrupamento (em futuras versões)

**Padrão de Armazenamento:**
- **PartitionKey:** "Habilidade" (estática)
- **RowKey:** habilidadeId

**Exemplo de Habilidades ESDM:**
- "Utiliza comunicação verbal"
- "Participa de atividades recíprocas"
- "Imita movimentos"

**Controllers:** `HabilidadesController`

---

### 6. **Habilidade Avaliada (HabilidadeAvaliada)**

Representa a avaliação de uma habilidade específica durante uma sessão.

**Campos Principais:**
- `id` (GUID) - Identificador único
- `habilidadeId` - FK referenciando Habilidade
- `pacienteId` - FK referenciando Paciente
- `sessaoId` - FK referenciando SessaoInterativa
- `nivelAtingido` - Enum: Não Iniciada, Em Progresso, Alcançada, Excepcional
- `observacoes` - Notas/observações sobre a avaliação
- `dataAvaliacao` - Data da avaliação

**Padrão de Armazenamento:**
- **PartitionKey:** "HabilidadeAvaliada" (estática)
- **RowKey:** habilidadeAvaliadaId

**Relacionamentos:** 
- Faz parte de uma SessaoInterativa
- Referencia uma Habilidade
- Referencia um Paciente

**Importância:** Registra progresso real do paciente em cada habilidade.

---

### 7. **Meta Terapêutica (MetaTerapeutica)**

Define uma meta de progresso/objetivo para um paciente em uma habilidade.

**Campos Principais:**
- `id` (GUID) - Identificador único
- `pacienteId` - FK referenciando Paciente
- `habilidadeId` - FK referenciando Habilidade
- `descricao` - Descrição da meta
- `dataInicio` - Quando a meta começou
- `dataConclusao` - Quando a meta foi concluída (nullable)
- `objetivo` - Meta numérica a alcançar (ex: 80% de sucesso)
- `progresso` - Progresso atual (nullable)

**Padrão de Armazenamento:**
- **PartitionKey:** "MetaTerapeutica" (estática)
- **RowKey:** metaTerapeuticaId

**Controllers:** `MetasTerapeuticasController`

---

### 8. **Métrica de Desempenho (MetricaDesempenho)**

Registra métricas customizáveis de desempenho associadas a avaliações.

**Campos Principais:**
- `id` (GUID) - Identificador único
- `habilidadeAvaliadaId` - FK referenciando HabilidadeAvaliada
- `chave` - Nome/tipo da métrica (ex: "Tempo Resposta", "Tentativas")
- `valor` - Valor numérico da métrica
- `unidade` - Unidade de medida (ex: "segundos", "vezes")

**Padrão de Armazenamento:**
- **PartitionKey:** "MetricaDesempenho" (estática)
- **RowKey:** metricaDesempenhoId

**Relacionamentos:** Vinculada a HabilidadeAvaliada

**Controllers:** `MetricasDesempenhoController`

---

### 9. **Cuidador-Paciente (CuidadorPaciente)**

Tabela de junção para relacionamento muitos-para-muitos entre cuidadores e pacientes.

**Campos Principais:**
- `id` (GUID)
- `pacienteId` - FK referenciando Paciente
- `cuidadorId` - FK referenciando Usuário (cuidador)

**Padrão de Armazenamento:**
- **PartitionKey:** pacienteId
- **RowKey:** cuidadorPacienteId

**Propósito:** Permitir que múltiplos cuidadores acompanhem um paciente.

---

## Padrões de Desenvolvimento

### Padrão de Conversão: Model ↔ Entity ↔ DTO

Cada entidade segue um fluxo padronizado de transformações:

```
Classes de Negócio          Classe de Persistência       Classes de API
┌──────────────────┐        ┌──────────────────┐        ┌──────────────────┐
│ Modelo de Domínio│ ←---→  │ TableEntity      │ ←---→  │ DTO              │
│ (Exemplo:        │        │ (Exemplo:        │        │ (Exemplo:        │
│ Paciente.cs)     │        │ PacienteEntity)  │        │ PacienteDto)     │
└──────────────────┘        └──────────────────┘        └──────────────────┘
      ↑                           ↑                           ↑
      │                           │                           │
      └─────────────────┬─────────┘                           │
              Converter │                                      │
              Bidi.     │                           AutoMapper Mapping
              ↓         │                                      ↓
    └───────────────────┘
```

**Exemplo Completo: Fluxo de Criar Paciente**

1. **JSON da Requisição → DTO**
   ```json
   POST /api/pacientes/criar
   {
     "nome": "João Silva",
     "data_nascimento": "2015-06-10",
     "diagnostico": "Autismo Leve"
   }
   ```

2. **DTO → Modelo de Domínio** (AutoMapper)
   ```csharp
   PacienteDto → Paciente (Model)
   // ApplicationProfile.cs define o mapeamento
   ```

3. **Modelo de Domínio → Lógica de Negócio** (Domain Service)
   ```csharp
   PacientesAppService.CriarPaciente(dto)
   → PacientesService.CriarPaciente(model)
   → Validações de negócio, segurança
   ```

4. **Modelo de Domínio → TableEntity** (Converter Bidi)
   ```csharp
   Paciente (Model) → PacienteEntity
   // PacienteEntityConverter faz a conversão
   ```

5. **TableEntity → Azure Table Storage**
   ```csharp
   PartitionKey = "Paciente"
   RowKey = pacienteId (GUID)
   // Armazenado como documento NoSQL
   ```

6. **Resposta: Model → DTO → JSON**
   ```json
   {
     "id": "550e8400-e29b-41d4-a716-446655440000",
     "nome": "João Silva",
     "data_nascimento": "2015-06-10",
     "data_cadastro": "2026-03-18T10:30:00Z"
   }
   ```

### Padrão de PartitionKey e RowKey

Azure Table Storage requer dois identificadores únicos por registro:

| Entidade | PartitionKey | RowKey | Propósito |
|----------|-------------|--------|-----------|
| Usuario | "Usuario" | userId | Otimização de query por tipo |
| Paciente | "Paciente" | pacienteId | Todos na mesma partição |
| SessaoInterativa | "SessaoInterativa" | sessaoId | Todas as sessões agrupadas |
| HabilidadeAvaliada | sessaoId | habilidadeAvaliadaId | ✅ Otimizado! Agrupa por sessão |
| MetaTerapeutica | "MetaTerapeutica" | metaTerapeuticaId | Simples para queries gerais |
| CuidadorPaciente | pacienteId | cuidadorPacienteId | ✅ Otimizado! Agrupa por paciente |

**Dica:** Usar PartitionKey estrategicamente para agrupar dados que são frequentemente consultados juntos.

### Injeção de Dependência (Autofac)

Todas as dependências são registradas em `IocModule.cs`:

```csharp
// Exemplo
builder.RegisterType<PacientesAppService>().As<IPacientesAppService>();
builder.RegisterType<PacientesService>().As<IPacientesService>();
builder.RegisterType<PacientesTableStorage>().As<IPacientesRepository>();
builder.RegisterType<PacienteEntityConverter>().As<ITwoWayConverter<PacienteEntity, Paciente>>();
```

**Vantagem:** Inversão de controle permite fácil troca de implementações (ex: trocar repositório).

### Autenticação com JWT

O sistema usa JWT Bearer Tokens para autenticação e autorização:

**Fluxo:**
1. Login: `POST /api/auth/login` → Retorna JWT token
2. Token inclui Claims com tipo de usuário e organização
3. Controllers usam `[Authorize(Policy = "PolicyName")]` para validar

**Policies Definidas:**
- `UsuarioSitePolicy` - Usuários do site
- `ClienteApiPolicy` - Clientes da API
- `AdministradorPolicy` - Apenas administradores
- `TerapeutaPolicy` - Terapeutas + Administradores
- `ProfissionalTerapeuticoPolicy` - Assistentes, Terapeutas, Administradores

---

## Fluxo de Requisição

### Exemplo: GET /api/pacientes/{id}

```
1. HTTP Request entra no servidor
   GET /api/pacientes/550e8400-e29b-41d4-a716-446655440000
   Authorization: Bearer eyJhbGciOiJIUzI1NiIs...

2. ASP.NET Core Pipeline
   ↓ (autenticação JWT valida token)
   ↓ (routing direciona para PacientesController)

3. PacientesController.ObterPacientePorId(id)
   - Valida se o ID é válido
   - Chama IPacientesAppService

4. PacientesAppService.ObterPacientePorId(id)
   - Converte id string → chamada de serviço
   - Chama IPacientesService

5. PacientesService.ObterPacientePorId(id)
   - Valida regras de negócio
   - Chama IPacientesRepository

6. PacientesTableStorage.ObterPacientePorIdAsync(id)
   - Query Azure Table Storage
   - RetornaPacienteEntity

7. PacienteEntityConverter.Convert(entity)
   - Converte PacienteEntity → Paciente (Model)

8. AutoMapper (volta)
   - Converte Paciente → PacienteDto

9. HTTP Response
   {
     "id": "550e8400-e29b-41d4-a716-446655440000",
     "nome": "João Silva",
     "data_nascimento": "2015-06-10",
     "diagnostico": "Autismo Leve",
     "data_cadastro": "2026-03-18T10:30:00Z",
     "ativo": true
   }
```

### Exemplo: POST /api/pacientes/criar

```
1. HTTP Request
   POST /api/pacientes/criar
   Content-Type: application/json
   Authorization: Bearer eyJ...
   {
     "nome": "Maria Santos",
     "terapeuta_id": "550e8400-e29b-41d4-a716-446655440001",
     "data_nascimento": "2016-01-15",
     "diagnostico": "TDAH"
   }

2. Binding & Validação
   - System.Text.Json deserializa JSON → PacienteDto
   - [FromBody] valida modelo

3. PacientesController.CriarPaciente(dto)
   - Valida se dto não é nulo
   - Se validação falha: return BadRequest
   - Se sucesso: chama appService

4. PacientesAppService.CriarPaciente(dto)
   - AutoMapper: dto → Paciente (Model)
   - Gera Id (GUID)
   - Gera DataCadastro = DateTime.UtcNow
   - Ativo = true
   - Gera SenhaJogo hasheada

5. PacientesService.CriarPaciente(model)
   - Validações de negócio
   - Verifica se Terapeuta existe
   - Chama Repository

6. PacientesTableStorage.CriarPacienteAsync(model)
   - PacienteEntityConverter: Paciente (Model) → PacienteEntity
   - AzureTableDatabase.InserirEntidadeAsync()
   - Conecta Azure Table Storage e insere

7. Resposta
   - HTTP 200 OK
   - JSON com PacienteDto criada
```

---

## Banco de Dados

### Azure Table Storage

O sistema utiliza **Azure Table Storage** (não SQL tradicional), um serviço NoSQL escalável da Microsoft.

**Características:**
- Armazenamento em chave-valor (PartitionKey + RowKey)
- Sem schema rígido
- Escalável horizontalmente
- Baixo custo

**Estrutura de Dados:**

```
Tabela: SomeTable (ex: Paciente)
┌─────────────┬──────────┬─────────────────────────────┐
│PartitionKey│  RowKey  │        Propriedades         │
├─────────────┼──────────┼─────────────────────────────┤
│  "Paciente" │ GUID-001 │ Nome, DataNasc, ativo, etc  │
│  "Paciente" │ GUID-002 │ Nome, DataNasc, ativo, etc  │
│  "Paciente" │ GUID-003 │ Nome, DataNasc, ativo, etc  │
└─────────────┴──────────┴─────────────────────────────┘
```

**Conexão:**
```csharp
// Em Startup.cs/IocModule.cs
var connectionString = config["AzureTableStorageConnectionString"];
var tableClient = new TableServiceClient(connectionString);
```

**Operações Principais:**
- `InserirEntidadeAsync(table, entity)` - INSERT
- `AtualizarEntidadeAsync(table, entity)` - UPDATE
- `DeletarEntidadeAsync(table, partitionKey, rowKey)` - DELETE
- `ObterEntidadesAsync(table, filterExpression)` - SELECT/WHERE

**Exemplo de Query:**
```csharp
// Buscar todas sessões de um paciente
var filter = TableClient.CreateQueryFilter($"PacienteId eq '{pacienteId}'");
var entities = await tableClient.QueryAsync<SessaoInterativaEntity>(filter).ToListAsync();
```

### Configuração de Tabelas

Uma tabela separada é criada/usada para cada tipo de entidade:

| Tabela | Conteúdo |
|--------|----------|
| `Usuario` | Todos os usuários |
| `Paciente` | Todos os pacientes |
| `SessaoInterativa` | Todas as sessões |
| `HabilidadeAvaliada` | Todas as avaliações |
| `MetaTerapeutica` | Todas as metas |
| `MetricaDesempenho` | Todas as métricas |
| `OrganizacaoCliente` | Organizações |
| `CuidadorPaciente` | Relações cuidador-paciente |
| `Habilidade` | Catálogo de habilidades |
| `NivelDificuldade` | Níveis de dificuldade |

---

## Autenticação e Autorização

### JWT Bearer Token

O sistema implementa autenticação stateless usando JWT:

**Campos do Token:**
```csharp
Claims:
- Issuer (iss): Backend URL
- Audience (aud): Nome da aplicação
- Subject (sub): Identificador do usuário
- Expiration (exp): Tempo de expiração
- Custom Claims:
  - GrupoClaimName: Type de grupo (Usuario, Cliente)
  - Role: Tipo de usuário (Administrador, Terapeuta, etc)
```

**Login:**
```
POST /api/auth/login
Body: { "email": "terapeuta@email.com", "senha": "senha123" }
Response: 
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600  // segundos
}
```

**Uso do Token:**
```
GET /api/pacientes
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Policies de Autorização

```csharp
// UsuarioSitePolicy - Qualquer usuário autenticado do site
policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)

// AdministradorPolicy - Apenas ADMINISTRADOR
policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)
       .RequireClaim(ClaimTypes.Role, TipoUsuario.Administrador)

// TerapeutaPolicy - TERAPEUTA ou ADMINISTRADOR
policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)
       .RequireClaim(ClaimTypes.Role, TipoUsuario.Terapeuta, TipoUsuario.Administrador)

// ProfissionalTerapeuticoPolicy - ASSISTENTE, TERAPEUTA ou ADMINISTRADOR
policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)
       .RequireClaim(ClaimTypes.Role, 
           TipoUsuario.Assistente, 
           TipoUsuario.Terapeuta, 
           TipoUsuario.Administrador)
```

### Uso em Controllers

```csharp
[Authorize(Policy = Policies.TerapeutaPolicy)]
[HttpPost("criar")]
public async Task<IActionResult> CriarPaciente([FromBody] PacienteDto paciente)
{
    // Apenas terapeutas e administradores podem chamar este endpoint
}
```

---

## Estrutura de Projetos .NET

### Projeto 1: MonitoramentoTerapeutico (API)

**Responsabilidade:** Ponto de entrada da aplicação, controllers, autenticação.

**Arquivos Principais:**
- `Program.cs` - Configuração do builder da aplicação
- `Startup.cs` - Registro de serviços e configuração do pipeline HTTP
- `IocModule.cs` - Configuração do Autofac (Injeção de Dependência)
- `ApplicationSettings.cs` - Carregamento de configurações
- `Controllers/` - Endpoints REST (AuthController, PacientesController, etc)
- `appsettings*.json` - Configurações por ambiente

**Dependências:**
- Autofac (IoC Container)
- Azure.Identity (Acesso a Key Vault)
- Azure.Extensions.AspNetCore.Configuration.Secrets
- Microsoft.AspNetCore.Authentication.JwtBearer
- Swashbuckle.AspNetCore (Swagger)
- Microsoft.ApplicationInsights.AspNetCore

---

### Projeto 2: MonitoramentoTerapeutico.Application

**Responsabilidade:** Camada de aplicação, DTOs, AppServices.

**Estrutura:**
```
├── ApplicationProfile.cs           # AutoMapper Profiles
├── AuthAppService.cs               # Serviço de autenticação
├── PacientesAppService.cs          # CRUD de pacientes
├── HabilidadesAppService.cs        # CRUD de habilidades
├── SessaoInterativaAppService.cs   # CRUD de sessões
├── MetasTerapeuticasAppService.cs  # CRUD de metas
├── MetricasDesempenhoAppService.cs # CRUD de métricas
├── UsuariosAppService.cs           # CRUD de usuários
├── OrganizacaoClienteAppService.cs # CRUD de organizações
├── DTOs/
│   ├── PacienteDto.cs
│   ├── SessaoInterativaDto.cs
│   ├── HabilidadeAvaliadaDto.cs
│   ├── MetaTerapeuticaDto.cs
│   ├── MetricaDesempenhoDto.cs
│   └── ... (um DTO por entidade principal)
└── Interfaces/
    ├── IPacientesAppService.cs
    ├── IHabilidadesAppService.cs
    └── ... (uma interface por AppService)
```

**Padrão:**
- Uma `AppService` por entidade principal
- Uma `Interface` correspondente
- Uma ou mais `DTO` para transferência de dados
- AutoMapper profiles para mapeamento

---

### Projeto 3: MonitoramentoTerapeutico.Domain

**Responsabilidade:** Lógica de negócio, modelos de domínio, interfaces de repositório.

**Estrutura:**
```
├── AuthService.cs                  # Lógica de autenticação
├── PacientesService.cs             # Lógica de gestão de pacientes
├── HabilidadesService.cs           # Lógica de habilidades
├── SessaoInterativaService.cs      # Lógica de sessões
├── ... (um Service por entidade)
├── Models/
│   ├── Paciente.cs
│   ├── Habilidade.cs
│   ├── SessaoInterativa.cs
│   ├── HabilidadeAvaliada.cs
│   └── ... (um Model por entidade)
├── Interfaces/
│   ├── IPacientesService.cs
│   ├── IHabilidadesService.cs
│   └── Repositores/
│       ├── IPacientesRepository.cs
│       ├── IHabilidadesRepository.cs
│       └── ... (uma interface por repositório)
```

**Padrão:**
- Um `Service` por entidade (contém lógica)
- Um `Model` por entidade (estrutura de dados + validações)
- Uma `Interface` por Service e Repository

---

### Projeto 4: MonitoramentoTerapeutico.Infra.DataPersistence

**Responsabilidade:** Acesso a dados, mapeamento para Azure Table Storage.

**Estrutura:**
```
├── AzureTableStorage/
│   ├── Interfaces/
│   │   ├── IAzureTableDatabase.cs
│   │   ├── IAzureTableFactory.cs
│   │   └── ITwoWayConverter.cs
│   ├── AzureTableFactory.cs        # Factory para connections
│   ├── AzureTableDatabase.cs       # Operações CRUD genéricas
│   ├── PacientesTableStorage.cs    # Repositório de Pacientes
│   ├── ... (um TableStorage por entidade)
│   ├── TableEntities/
│   │   ├── PacienteEntity.cs
│   │   ├── SessaoInterativaEntity.cs
│   │   └── ... (uma Entity por tabela)
│   └── Converters/
│       ├── PacienteEntityConverter.cs
│       └── ... (um Converter por Entity-Model)
```

**Padrão:**
- Uma `TableStorage` classe (repositório) por entidade
- Uma `TableEntity` por tabela do banco
- Um `Converter` bidirecional por Entity-Model

---

### Projeto 5: MonitoramentoTerapeutico.Shared

**Responsabilidade:** Utilidades, constantes, logging compartilhado.

**Conteúdo:**
```
├── AppConstants.cs                 # Políticas, tipos de usuário, audiência
├── ApplicationInsightsLogger.cs    # Logger centralizado
├── Interfaces/
│   ├── IApplicationSettings.cs
│   ├── IApplicationLogger.cs
│   └── ITwoWayConverter.cs
├── Utilities/
│   ├── HashUtils.cs                # Geração de hash SHA-256
│   ├── DateUtils.cs                # Formatação de datas
│   └── ...
```

---

## Resumo: Fluxo End-to-End

Para entender como tudo funciona junto, siga este exemplo:

**Criar um Paciente:**

```
1. POST /api/pacientes/criar
   ↓
2. [Authorize(Policy = "ProfissionalTerapeuticoPolicy")]
   → Valida JWT, verifica Claims
   ↓
3. PacientesController.CriarPaciente(dto)
   → Valida ModelState
   ↓
4. PacientesAppService.CriarPaciente(dto)
   → AutoMapper dto → Paciente
   → Prepara dados (Id, DataCadastro, etc)
   ↓
5. PacientesService.CriarPaciente(model)
   → Valida regras de negócio
   → Verifica se terapeuta existe
   ↓
6. PacientesTableStorage.CriarPacienteAsync(model)
   → PacienteEntityConverter: Paciente → PacienteEntity
   → AzureTableDatabase.InserirEntidadeAsync()
   ↓
7. Azure Table Storage
   → INSERT em tabela "Paciente"
   → PartitionKey = "Paciente", RowKey = pacienteId
   ↓
8. Response 200 OK
   {
     "id": "new-guid",
     "nome": "João Silva",
     ...
   }
```

---

## Pontos-Chave para Novos Desenvolvedores

1. **Clean Architecture:** Sempre respeite as camadas. Não coloque lógica de persistência nos controllers.

2. **DTOs vs Models:** DTOs para API (JSON), Models para domínio (lógica).

3. **Converters:** Sempre converter bidireccionalmente entre TableEntity ↔ Model.

4. **Autorização:** Verifique sempre a Policy apropriada no controller.

5. **PartitionKey/RowKey:** Pense em como os dados serão consultados ao escolher a partição.

6. **AutoMapper:** Use ReverseMap para evitar duplicação de mapeamentos.

7. **Versionamento:** API segue `/api/v1/...` (preparado para v2, v3, etc).

8. **Logging:** Use IApplicationLogger para toda exceção importante.

9. **Validação:** Valide nos 3 níveis:
   - DTO (ModelState no controller)
   - Service (regras de negócio)
   - Repository (restrições de dados)

10. **Async/Await:** Todo acesso a I/O (banco, rede) deve ser assíncrono.

---
