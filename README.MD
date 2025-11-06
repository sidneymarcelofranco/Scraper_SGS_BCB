# Sistema de Coleta de Séries Temporais - Crédito Veicular BCB

Sistema automatizado para coleta e processamento de dados de crédito veicular do Sistema Gerenciador de Séries Temporais (SGS) do Banco Central do Brasil.

## Visão Geral

Este projeto implementa uma solução robusta para extração, processamento e armazenamento de dados econômicos específicos do setor de crédito veicular, fornecendo informações estruturadas para análises estratégicas e tomada de decisão.

## Objetivos do Sistema

- Automatizar a coleta de séries temporais críticas do mercado de crédito veicular
- Estruturar dados em formato padronizado para análises posteriores
- Garantir rastreabilidade e documentação completa dos datasets gerados
- Facilitar atualizações periódicas dos dados através de processo automatizado

## Dados Coletados

O sistema processa três séries fundamentais do mercado de crédito veicular:

| Código SGS | Indicador | Descrição | Periodicidade | Unidade |
|------------|-----------|-----------|---------------|---------|
| 20581 | Saldo PF | Estoque de financiamentos de veículos para Pessoas Físicas | Mensal | R$ milhões |
| 20673 | Concessões PF | Novos financiamentos concedidos para Pessoas Físicas | Mensal | R$ milhões |
| 20749 | Juros PF | Taxa média anualizada para Pessoas Físicas | Mensal | % a.a. |

## Arquitetura Técnica

### Tecnologias Utilizadas

- **.NET 8.0**: Framework principal para desenvolvimento da aplicação
- **System.Net.Http**: Cliente HTTP para comunicação com APIs REST
- **Newtonsoft.Json**: Biblioteca para serialização e deserialização JSON
- **Microsoft.Extensions.Configuration**: Sistema de configuração externa
- **Microsoft.Extensions.DependencyInjection**: Injeção de dependência

### Estrutura do Projeto

```
EngDadosScraper/
├── Models/              # Modelos de dados e entidades
│   ├── Serie.cs         # Representação de dados temporais
│   └── SerieMetadata.cs # Metadados das séries coletadas
├── Services/            # Serviços principais da aplicação
│   ├── BcbClient.cs     # Cliente para API do Banco Central
│   ├── CsvWriter.cs     # Exportador de dados em formato CSV
│   └── UpdateManager.cs # Orquestrador do processo de coleta
├── Dictionary/          # Geração de documentação dos dados
│   └── DictionaryBuilder.cs
├── Utils/              # Utilitários e componentes de apoio
│   ├── ConfigLoader.cs # Carregador de configurações
│   └── Logger.cs       # Sistema de logging
├── Program.cs          # Ponto de entrada da aplicação
├── appsettings.json    # Configurações do sistema
└── EngDadosScraper.csproj # Definições do projeto e dependências
```

## Configuração e Execução

### Pré-requisitos

- **.NET 8.0 SDK** ou superior
- Acesso à internet para consulta à API do BCB
- Sistema operacional Windows, Linux ou macOS

**Download do .NET 8.0:**
```
https://dotnet.microsoft.com/pt-br/download/dotnet/8.0
```

**Verificar instalação:**
```bash
dotnet --version
```

### Instalação e Setup

1. **Clonar o repositório**
   ```bash
   git clone <url-do-repositorio>
   cd teste_Engenharia_de_dados_csharp/EngDadosScraper
   ```

2. **Restaurar dependências**
   ```bash
   dotnet restore
   ```
   
   **O comando `dotnet restore` executa:**
   - Baixa e instala os pacotes NuGet definidos no projeto (.csproj)
   - Garante que todas as dependências externas estejam disponíveis
   - Cria o arquivo `project.assets.json` mapeando pacotes e versões

3. **Compilar o projeto**
   ```bash
   dotnet build
   ```

4. **Executar a aplicação**
   ```bash
   dotnet run
   ```

### Dependências do Projeto

O projeto utiliza os seguintes pacotes NuGet:

```xml
<PackageReference Include="Microsoft.Extensions.Configuration" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Configuration.Binder" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.4" />
```

**Para instalar manualmente (se necessário):**
```bash
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.Configuration.Binder
dotnet add package Microsoft.Extensions.DependencyInjection
dotnet add package Newtonsoft.Json
```

### Configuração do Sistema

O arquivo `appsettings.json` define as séries a serem coletadas:

```json
{
  "OutputPath": "data/",
  "Series": [
    {
      "Codigo": 20581,
      "Nome": "VehicleFinancingBalancePF",
      "Descricao": "Saldo PF",
      "IdUnico": "VehicleFinancingBalancePF",
      "Description": "Estoque de financiamentos de veículos – Pessoas Físicas (livres)"
    },
    {
      "Codigo": 20673,
      "Nome": "CreditConcessionsHouseholds",
      "Descricao": "Concessões PF",
      "IdUnico": "CreditConcessionsHouseholds",
      "Description": "Novos financiamentos – Pessoas Físicas (livres)"
    },
    {
      "Codigo": 20749,
      "Nome": "InterestRatesPF",
      "Descricao": "Juros PF",
      "IdUnico": "InterestRatesPF",
      "Description": "Taxa média anualizada – Pessoas Físicas"
    }
  ]
}
```

## Saída de Dados

### Estrutura de Diretórios Gerada

Após a execução, será criada a seguinte estrutura:

```
data/
├── VehicleFinancingBalancePF.csv
├── CreditConcessionsHouseholds.csv
├── InterestRatesPF.csv
└── dictionary.csv
```

### Formato dos Arquivos CSV

Todos os arquivos de séries seguem o padrão:

```csv
data,valor
2024-01-01,15234.56
2024-02-01,15890.32
2024-03-01,16445.78
```

**Características:**
- Separador: vírgula (,)
- Formato de data: YYYY-MM-DD
- Encoding: UTF-8
- Header descritivo: data,valor

### Dicionário de Metadados

O arquivo `dictionary.csv` documenta todos os datasets:

```csv
id_unico,description,file_path
VehicleFinancingBalancePF,"Estoque de financiamentos de veículos – Pessoas Físicas (livres)",VehicleFinancingBalancePF.csv
CreditConcessionsHouseholds,"Novos financiamentos – Pessoas Físicas (livres)",CreditConcessionsHouseholds.csv
InterestRatesPF,"Taxa média anualizada – Pessoas Físicas",InterestRatesPF.csv
```

## Exemplo de Execução

### Logs do Sistema

Durante a execução, o sistema produz logs informativos:

```
[INFO] Processando série: VehicleFinancingBalancePF (Código: 20581)
[DEBUG] Tentando URL: https://api.bcb.gov.br/dados/serie/bcdata.sgs.20581/dados?formato=json&dataInicial=06/11/2022&dataFinal=06/11/2024
[SUCCESS] Série 20581: 24 registros obtidos
[INFO] Série VehicleFinancingBalancePF salva em: VehicleFinancingBalancePF.csv (24 registros)
[INFO] Processando série: CreditConcessionsHouseholds (Código: 20673)
[SUCCESS] Série 20673: 24 registros obtidos
[INFO] Série CreditConcessionsHouseholds salva em: CreditConcessionsHouseholds.csv (24 registros)
[INFO] Processando série: InterestRatesPF (Código: 20749)
[SUCCESS] Série 20749: 24 registros obtidos
[INFO] Série InterestRatesPF salva em: InterestRatesPF.csv (24 registros)
[INFO] Dicionário gerado em: data/dictionary.csv
[INFO] Execução concluída com sucesso.
```

### Amostras de Saída

**VehicleFinancingBalancePF.csv (Saldo PF):**
```csv
data,valor
2022-11-01,89456.78
2022-12-01,91234.56
2023-01-01,88765.43
```

**CreditConcessionsHouseholds.csv (Concessões PF):**
```csv
data,valor
2022-11-01,8234.56
2022-12-01,9876.54
2023-01-01,7654.32
```

**InterestRatesPF.csv (Juros PF):**
```csv
data,valor
2022-11-01,18.45
2022-12-01,19.23
2023-01-01,17.89
```

## Processo de Execução

1. **Inicialização**: Carregamento de configurações e serviços
2. **Validação**: Verificação de conectividade e parâmetros
3. **Coleta**: Requisições à API do BCB para cada série
4. **Processamento**: Transformação e validação dos dados
5. **Exportação**: Geração dos arquivos CSV estruturados
6. **Documentação**: Criação do dicionário de metadados
7. **Finalização**: Relatório de execução

## Tratamento de Erros

### Mecanismos de Resiliência

- Sistema de retry automático para falhas temporárias
- Processamento isolado (falha em uma série não interrompe as outras)
- Validação de dados antes da persistência
- Logging detalhado para auditoria

### Limitações da API BCB

- Limite de consulta de 10 anos para séries diárias
- Necessidade de parâmetros de data para algumas séries
- Dados podem sofrer revisões retroativas
- Rate limiting implícito da API

## Manutenção e Atualizações

### Atualizações Periódicas

```bash
# Execução manual
cd EngDadosScraper
dotnet run

# Verificar arquivos gerados
ls -la data/
```

### Adição de Novas Séries

1. Consultar código SGS no portal do BCB
2. Adicionar série no `appsettings.json`
3. Executar o sistema normalmente

### Monitoramento

Para ambientes de produção, considere:
- Agendamento através de cron jobs ou Task Scheduler
- Alertas para falhas no processo
- Backup automático dos dados coletados
- Monitoramento de espaço em disco

## Desenvolvimento

### Estrutura de Commits

O projeto segue padrões de versionamento semântico:

```bash
git log --oneline --graph --decorate
```

### Extensibilidade

O sistema foi projetado para fácil extensão:
- Adição de novos tipos de dados
- Implementação de diferentes formatos de saída
- Integração com outros sistemas de armazenamento
- Personalização de regras de processamento

## Considerações de Produção

- Implementar cache para otimização de performance
- Configurar timeout adequado para requisições HTTP
- Estabelecer estratégia de backup e recuperação
- Considerar paralelização para grandes volumes
- Implementar healthchecks para monitoramento
