# Sistema de Coleta de Séries Temporais - Crédito Veicular BCB

Sistema automatizado para coleta e processamento de dados de crédito veicular do Sistema Gerenciador de Séries Temporais (SGS) do Banco Central do Brasil.

## Dados Coletados

| Código SGS | Indicador | Descrição | Unidade |
|------------|-----------|-----------|---------|
| 20581 | Saldo PF | Estoque de financiamentos de veículos – Pessoas Físicas | R$ milhões |
| 20673 | Concessões PF | Novos financiamentos – Pessoas Físicas | R$ milhões |
| 20749 | Juros PF | Taxa média anualizada – Pessoas Físicas | % a.a. |
| 21084 | Inadimplência PF | Inadimplência da carteira de crédito – Pessoas Físicas | % |

## Tecnologias

- **.NET 8.0** - Framework principal
- **System.Net.Http** - Cliente HTTP para APIs REST
- **Newtonsoft.Json** - Serialização JSON
- **Microsoft.Extensions** - Configuração e injeção de dependência

## Instalação e Execução

### Pré-requisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)
- Acesso à internet

### Setup
```bash
# Clonar repositório
git clone <url-do-repositorio>
cd teste_Engenharia_de_dados_csharp/EngDadosScraper

# Restaurar dependências
dotnet restore

# Executar
dotnet run
```

## Estrutura do Projeto

```
EngDadosScraper/
├── Models/              # Modelos de dados
├── Services/            # Lógica de negócio
│   ├── BcbClient.cs     # Cliente API BCB
│   ├── CsvWriter.cs     # Exportação CSV
│   └── UpdateManager.cs # Orquestrador
├── Dictionary/          # Geração de metadados
├── Utils/              # Utilitários
│   ├── ConfigLoader.cs # Configurações
│   └── Logger.cs       # Sistema de logs
├── appsettings.json    # Configuração das séries
└── Program.cs          # Entry point
```

## Saída de Dados

### Arquivos Gerados
```
data/
├── VehicleFinancingBalancePF.csv      # Saldo PF
├── CreditConcessionsHouseholds.csv    # Concessões PF  
├── InterestRatesPF.csv                # Juros PF
├── DefaultRatesPF.csv                 # Inadimplência PF
└── dictionary.csv                     # Metadados

logs/
└── execucoes_bcb.txt                  # Log histórico
```

### Formato CSV
```csv
data,valor
2024-01-01,15234.56
2024-02-01,15890.32
```

### Dicionário de Metadados
```csv
id_unico,description,file_path
VehicleFinancingBalancePF,"Estoque de financiamentos de veículos – Pessoas Físicas",VehicleFinancingBalancePF.csv
CreditConcessionsHouseholds,"Novos financiamentos – Pessoas Físicas",CreditConcessionsHouseholds.csv
InterestRatesPF,"Taxa média anualizada – Pessoas Físicas",InterestRatesPF.csv
DefaultRatesPF,"Inadimplência da carteira de crédito – Pessoas Físicas",DefaultRatesPF.csv
```

## Configuração

### appsettings.json
```json
{
  "OutputPath": "data/",
  "Series": [
    {
      "Codigo": 20581,
      "Nome": "VehicleFinancingBalancePF",
      "Descricao": "Saldo PF",
      "Description": "Estoque de financiamentos de veículos – Pessoas Físicas"
    }
  ]
}
```

## Logs

- **Log incremental** em `logs/execucoes_bcb.txt`
- **Histórico completo** de todas as execuções
- **Rastreabilidade** completa para auditoria

## Funcionalidades

- **Coleta automatizada** de séries do BCB
- **Processamento paralelo** das séries
- **Tratamento de erros** robusto
- **Logs incrementais** para histórico
- **CSV padronizado** para análises
- **Metadados documentados** automaticamente
- **Configuração flexível** via JSON

## Atualizações Periódicas

O sistema foi projetado para execuções regulares:


## Arquitetura

- **Modular**: Componentes isolados e testáveis
- **Configurável**: Fácil adição de novas séries
- **Resiliente**: Falhas individuais não comprometem o processo
- **Auditável**: Logs detalhados para monitoramento
- **Extensível**: Pronto para novos formatos de saída



