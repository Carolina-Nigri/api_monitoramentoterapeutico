# 📝 Changelog - Alterações do Backend e Banco de Dados

**Data do commit de referência:** 18/03/2026 (18h)
**Documentação atualizada em:** 18/03/2026
**Escopo:** Alterações feitas no código e banco de dados
**Branch Base (antes):** main (PR 13)
**Branch Atual (depois):** protocolo_e_categoria

---

## 📖 Resumo Executivo

Implementado suporte a **Protocolos de Intervenção** e **Categorias** como estruturas de primeira classe no sistema. Essa mudança permite que o backend seja generalizado para suportar múltiplos protocolos terapêuticos, não apenas o ESDM.

**Escopo das Mudanças:**
- ✅ **2 novas entidades** criadas: ProtocoloIntervencao e Categoria (CRUD completo)
- ✅ **5 entidades modificadas** para integrar Foreign Keys (FK) com protocolo/categoria
- ✅ **~60 novos arquivos** (Models, DTOs, Services, Controllers, Entities, Converters)
- ✅ **~40 arquivos modificados** (DTOs, Models, Services, Controllers, Repositórios)
- ✅ **5 tabelas do banco** recebem novos campos (com migração de dados)

---

## 🆕 Novas Entidades Criadas

### **1. ProtocoloIntervencao**

**Propósito:** Representa um protocolo terapêutico (ex: "ESDM/Denver", "Portage", "VB-MAPP"). Define o contexto geral de intervenção.

**Estrutura:**
```csharp
Model: ProtocoloIntervencao.cs
├─ id (string GUID)
├─ nome (string) 
└─ dataCriacao (DateTime)

Entity: ProtocoloIntervencaoEntity.cs
├─ PartitionKey = "ProtocoloIntervencao" (fixa)
├─ RowKey = id (GUID do protocolo)
└─ Properties: Nome, DataCriacao

DTO: ProtocoloIntervencaoDto.cs (API request/response)

Service Layer: ProtocoloIntervencaoService + IProtocoloIntervencaoService
Repository: ProtocoloIntervencaoTableStorage + IProtocoloIntervencaoRepository
AppService: ProtocoloIntervencaoAppService + IProtocoloIntervencaoAppService
Controller: ProtocoloIntervencaoController
```

**Endpoints REST:**
```
POST   /api/protocolos/criar                 - Somente admin
GET    /api/protocolos                       - Listar todos
GET    /api/protocolos/{id}                  - Obter específico
PUT    /api/protocolos/atualizar             - Somente admin
DELETE /api/protocolos/{id}                  - Somente admin
```

**Converter:** ProtocoloIntervencaoEntityConverter (bidirecional Entity ↔ Model)

---

### **2. Categoria** (Agrupador de habilidades)

**Propósito:** Agrupa habilidades dentro de um protocolo (ex: "Comunicação Expressiva", "Motricidade", "Socialização").

**Estrutura:**
```csharp
Model: Categoria.cs
├─ id (string GUID)
├─ nome (string)
├─ protocoloId (string - FK para ProtocoloIntervencao)
└─ dataCriacao (DateTime)

Entity: CategoriaEntity.cs
├─ PartitionKey = protocoloId (otimização Azure)
├─ RowKey = id (GUID da categoria)
└─ Properties: Nome, DataCriacao

DTO: CategoriaDto.cs

Service: CategoriaService + ICategoriaService
Repository: CategoriaTableStorage + ICategoriaRepository
AppService: CategoriaAppService + ICategoriaAppService
Controller: CategoriaController
```

**Endpoints REST:**
```
POST   /api/categorias/criar                    - Somente admin
GET    /api/categorias                          - Listar todas
GET    /api/categorias/{id}                     - Obter específica
GET    /api/categorias/protocolo/{protocoloId}  - Listar por protocolo
PUT    /api/categorias/atualizar                - Somente admin
DELETE /api/categorias/{id}                     - Somente admin
```

**Converter:** CategoriaEntityConverter (bidirecional)

**Validações:** Nome obrigatório, ProtocoloId deve existir

---

## ✏️ Entidades Modificadas

5 entidades existentes foram modificadas para integrar referências a Protocolo e/ou Categoria:

### **1. HabilidadeAvaliada**
**Campos adicionados:**
```csharp
+ string CategoriaId    // FK referenciando a categoria avaliada
+ string ProtocoloId    // FK referenciando o protocolo em uso
```

**Arquivos alterados:**
- `HabilidadeAvaliadaDto.cs` (DTO)
- `HabilidadeAvaliada.cs` (Model)
- `HabilidadeAvaliadaEntity.cs` (Entity)
- `HabilidadeAvaliadaEntityConverter.cs` (Converter - atualizado)

---

### **2. HabilidadeEntity & HabilidadeDto**
**Campos adicionados:**
```csharp
+ string CategoriaId    // FK referenciando categoria da habilidade
```

**Arquivos alterados:**
- `HabilidadeDto.cs` (novo arquivo DTO)
- `Habilidade.cs` (Model - adicionados campos)
- `HabilidadeEntity.cs` (Entity - atualizada)
- `HabilidadeEntityConverter.cs` (Converter - atualizado)

**Novos endpoints:**
```
GET /api/habilidades/protocolo/{protocoloId}    - Listar por protocolo
GET /api/habilidades/categoria/{categoriaId}    - Listar por categoria
```

---

### **3. MetaTerapeutica**
**Campos adicionados:**
```csharp
+ string CategoriaId    // FK referenciando categoria da meta
+ string ProtocoloId    // FK referenciando protocolo
```

**Arquivos alterados:**
- `MetaTerapeuticaDto.cs` (adicionados campos)
- `MetaTerapeutica.cs` (Model)
- `MetaTerapeuticaEntity.cs` (Entity)
- `MetaTerapeuticaEntityConverter.cs` (Converter - atualizado)

---

### **4. MetricaDesempenho**
**Campos adicionados:**
```csharp
+ string CategoriaId    // FK para categoria
+ string ProtocoloId    // FK para protocolo
```

**Arquivos alterados:**
- `MetricaDesempenhoDto.cs`
- `MetricaDesempenho.cs` (Model)
- `MetricaDesempenhoEntity.cs` (Entity)
- `MetricaDesempenhoEntityConverter.cs` (Converter - atualizado)

**Observação:** Métodos renomeados com padrão `(...)MetricaDesempenho(...)` para consistência.

---

### **5. SessaoInterativa**
**Campos adicionados:**
```csharp
+ string ProtocoloId    // FK referenciando protocolo da sessão
```

**Arquivos alterados:**
- `SessaoInterativaDto.cs` (adicionado ProtocoloId)
- `SessaoInterativa.cs` (Model)
- `SessaoInterativaEntity.cs` (Entity)
- `SessaoInterativaEntityConverter.cs` (Converter - atualizado)

---

## 📊 Resumo Consolidado de Mudanças

### Novos Arquivos: ~60

| Camada | Arquivos | Descrição |
|--------|----------|-----------|
| **Domain Models** | 2 | ProtocoloIntervencao.cs, Categoria.cs |
| **Domain Services** | 2 | ProtocoloIntervencaoService.cs, CategoriaService.cs |
| **Domain Interfaces** | 6 | IProtocoloIntervencaoService.cs, ICategoriaService.cs + 4 repositories |
| **Application Services** | 2 | ProtocoloIntervencaoAppService.cs, CategoriaAppService.cs |
| **Application Interfaces** | 2 | IProtocoloIntervencaoAppService.cs, ICategoriaAppService.cs |
| **Application DTOs** | 2 | ProtocoloIntervencaoDto.cs, CategoriaDto.cs (+ HabilidadeDto.cs novo) |
| **Infra Repositories** | 2 | ProtocoloIntervencaoTableStorage.cs, CategoriaTableStorage.cs |
| **Infra Entities** | 2 | ProtocoloIntervencaoEntity.cs, CategoriaEntity.cs |
| **Infra Converters** | 2 | ProtocoloIntervencaoEntityConverter.cs, CategoriaEntityConverter.cs |
| **Controllers** | 2 | ProtocoloIntervencaoController.cs, CategoriaController.cs |
| **Outros** | 2+ | Novas interfaces de repositório, etc |

**Total:** ~35-40 arquivos completamente novos

### Arquivos Modificados: ~40

| Camada | Arquivos | Tipo de Mudança |
|--------|----------|-----------------|
| **DTOs** | 5 | Adição de CategoriaId/ProtocoloId |
| **Models** | 5 | Adição de FK properties |
| **Entities** | 5 | Adição de campos, otimização PartitionKey |
| **Converters** | 5 | Atualização de mapeamentos bidirecionais |
| **Domain Services** | 5 | Validação de FK + novos query methods |
| **AppServices** | 5 | Mapeamento de novos campos |
| **Controllers** | 5 | Novos endpoints (query por protocolo/categoria) |
| **Repositories** | 5 | Novos métodos de filtro |
| **Configuration** | 1 | IocModule.cs (registros de injeção) |

**Total:** ~40 arquivos com modificações

---

## 🗄️ Impacto no Banco de Dados

**Mudanças em Azure Table Storage:**

| Tabela | Campos Adicionados | Tipo | Obrigatório | Notas |
|--------|------------------|------|-----------|-------|
| HabilidadeAvaliada | CategoriaId, ProtocoloId | String (GUID) | ✅ Sim | Referencia categoria e protocolo da avaliação |
| HabilidadeEntity | CategoriaId | String | ✅ Sim | CategoriaId: FK |
| MetaTerapeutica | CategoriaId, ProtocoloId | String (GUID) | ✅ Sim | Rastreamento por protocolo/categoria |
| MetricaDesempenho | CategoriaId, ProtocoloId | String (GUID) | ✅ Sim | Contexto de qual protocolo/categoria |
| SessaoInterativa | ProtocoloId | String (GUID) | ✅ Sim | Sessão vinculada a protocolo específico |

**Novos Relacionamentos:**
```
ProtocoloIntervencao (1) ──→ (N) Categoria ──→ (N) Habilidade
                                ↓
                         SessaoInterativa ──→ HabilidadeAvaliada
                                ↓
                         MetricaDesempenho 
                         MetaTerapeutica
```

---

## 🔄 Migração de Dados

**Como foi feita:**

1. **Identificação:** 732 registros em 5 tabelas precisavam de novos campos (ProtocoloId/CategoriaId)

2. **Estratégia:** Mapeamento baseado em protocolos existentes
   - Protocolo ESDM atribuído a todos os registros como default
   - Categorias ESDM mapeadas por nome (ex: "Comunicação Expressiva" → categoria UUID)
   - Habilidades vinculadas às categorias correspondentes

3. **Resultado:** Dados legados compatibilizados com nova estrutura sem perda

---

## 🔄 Fluxo de Dados

O novo relacionamento entre entidades segue este fluxo típico:

```
1. Admin cria ProtocoloIntervencao (ex: "Protocolo ESDM")
   ↓
2. Admin cria Categorias para o protocolo 
   (ex: "Comunicação Expressiva" → ProtocoloId = "protocolo-esdm")
   ↓
3. Admin cria Habilidades dentro de Categorias
   (CategoriaId = "comunicacao-expressiva", ProtocoloId = "protocolo-esdm")
   ↓
4. Terapeuta inicia SessaoInterativa 
   (ProtocoloId = "protocolo-esdm")
   ↓
5. Durante sessão, cria HabilidadeAvaliada
   (CategoriaId, ProtocoloId preenchidos automaticamente do contexto)
   ↓
6. Registra MetricaDesempenho com contexto completo
   (CategoriaId, ProtocoloId disponíveis para rastreamento)
```

---

## ✅ Autorização e Validação

**Políticas de Autorização:** Mantêm-se as mesmas - nenhuma mudança

```csharp
AdministradorPolicy    → Create/Update/Delete Protocolo e Categoria
TerapeutaPolicy        → Criar SessaoInterativa, avaliar habilidades
ProfissionalPolicy     → CRUD de pacientes, consultar dados
```

---

## 📋 Exemplos de Uso

**Protocolo**
```http
POST /api/protocolos/criar
Authorization: Bearer {admin_token}
{ "nome": "Protocolo ESDM" }

GET /api/protocolos/{protocoloId}
```

**Categoria** (referencia Protocolo)
```http
POST /api/categorias/criar
{ "nome": "Comunicação Expressiva", "protocolo_id": "uuid-protocolo" }

GET /api/categorias/protocolo/{protocoloId}
```

**Sessão** (referencia Protocolo)
```http
POST /api/sessoes/criar
{ 
  "paciente_id": "uuid",
  "usuario_id": "uuid",
  "protocolo_id": "uuid-protocolo",
  "data_hora": "2026-03-18T14:00:00Z"
}
```

**Habilidade Avaliada** (referencia Categoria e Protocolo)
```http
POST /api/habilidades-avaliadas/criar
{
  "habilidade_id": "ESDM-N1-001",
  "sessao_id": "uuid",
  "categoria_id": "uuid-categoria",
  "protocolo_id": "uuid-protocolo",
  "nivel_atingido": "Em progresso"
}
```

---

## ⚠️ Pontos Críticos

1. **Foreign Keys Obrigatórias:** ProtocoloId e CategoriaId são obrigatórios (não nullable)
2. **Validação FK:** Services validam existência das FKs - falha lança erro 400
3. **Sem Cascata:** Deletar Protocolo não deleta automaticamente dados associados
4. **Novos Endpoints:** Query por Protocolo/Categoria via `GET /api/{entity}/protocolo/{protocoloId}`

---

## 🔄 Compatibilidade

**✅ Mantém Compatibilidade:**
- Endpoints antigos funcionam normalmente
- Autorização JWT/Policies inalteradas

**⚠️ Quebra Compatibilidade:**
- Inserir novo registro requer ProtocoloId/CategoriaId (obrigatório)
- Queries podem retornar mais dados se existem novos registros

---

## 🎯 Referência Rápida

| O Quê | Localização |
|-------|------------|
| Models | `MonitoramentoTerapeutico.Domain/Models/` |
| Services | `MonitoramentoTerapeutico.Domain/` |
| DTOs | `MonitoramentoTerapeutico.Application/DTOs/` |
| Controllers | `MonitoramentoTerapeutico/Controllers/` |
| Repositórios | `MonitoramentoTerapeutico.Infra.DataPersistence/AzureTableStorage/` |
| Converters | `...AzureTableStorage/Converters/` |
| Injeção IoC | `MonitoramentoTerapeutico/IocModule.cs` |

---
