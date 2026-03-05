# Monitoramento Terapêutico API

API ASP.NET Core para monitoramento de pacientes e acompanhamento terapêutico, com arquitetura em camadas (Controllers, Application, Domain, Infrastructure) e integração com Azure Key Vault para gerenciamento seguro de configurações.

## Requisitos de Instalação

### .NET
Necessário para compilar e executar a aplicação.

Acesse o site oficial do dotnet (https://dotnet.microsoft.com/download/dotnet) e instale a **SDK** (recomendação: versão 9) para seu sistema operacional. Verifique a instalação com ``dotnet --version``.

### Azure CLI
Necessário para autenticar com sua conta Azure e acessar o Key Vault.

Instale a Azure CLI para seu sistema operacional em: https://learn.microsoft.com/cli/azure/install-azure-cli. Verifique a instalação com ``az --version``.

### IDE
Tenha o Visual Studio Code ou o Visual Studio instalado. Caso utilize o VS Code, recomenda-se instalar a extensão oficial da Microsoft para o C# ("C# Dev Kit").

## Configuração do Projeto

### Login com Azure CLI

Faça login com sua conta Azure:
```powershell
az login
```

Selecione sua conta Microsoft e assinatura que tem acesso aos recursos da Azure da aplicação.

### Configurar Acesso ao Key Vault

O projeto utiliza o Azure Key Vault para armazenar configurações sensíveis. Você precisa ter permissão para acessar o vault `monitoramentoterapeutico`.

**Configuração de Acesso:**
1. Acesse o [Portal Azure do SistemaMonitoramentoTerapeutico](https://portal.azure.com/#@sgapucminasbr.onmicrosoft.com/resource/subscriptions/73c4be8f-9a7f-40d2-b233-fce5e4f77532/resourceGroups/SistemaMonitoramentoTerapeutico/overview)
2. Procure pelo **Key Vault "monitoramentoterapeutico"**
3. No menu esquerdo, clique em **Políticas de acesso**
4. Clique em **Criar**
5. Na página "Criar uma política de acesso":
   - Selecione **todas as permissões**
   - Procure e selecione seu usuário em **Entidade de segurança** 
   - Pule a configuração opcional de Aplicativo
   - Clique em **Criar** para confirmar

**Verificar acesso:**
```powershell
az keyvault secret list --vault-name monitoramentoterapeutico
```

### Build e Execução

Execute os comandos para restaurar as dependências, compilar o projeto e depois executar a aplicação.

```powershell
cd MonitoramentoTerapeutico
dotnet restore
dotnet build
dotnet run
```

## Desenvolvimento

### Executar Testes

```powershell
cd ..
cd MonitoramentoTerapeutico.Tests
dotnet test
```