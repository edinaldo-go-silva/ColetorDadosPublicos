# ColetorDadosPublicos — Worker .NET 8 de ingestão de dados

> Serviço em segundo plano (**Worker Service**) em .NET 8 que coleta periodicamente **cotações de moedas** de uma API pública e armazena o histórico em **PostgreSQL** via Entity Framework Core. Pronto para rodar em Docker.

![.NET](https://img.shields.io/badge/.NET%208-512BD4?logo=dotnet&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)

## 📌 Sobre

Exemplo de **pipeline de ingestão de dados externos**: a cada intervalo configurável, o serviço consulta a [AwesomeAPI](https://docs.awesomeapi.com.br/) (dados públicos de câmbio), lê as cotações de **USD-BRL** e **EUR-BRL** e grava cada leitura no banco, formando um histórico consultável.

É o tipo de automação que empresas pedem para alimentar dashboards, relatórios e integrações — rodando sozinho, sem intervenção.

## ✨ O que demonstra

- **BackgroundService** com laço temporizado e tratamento de erros
- Consumo de **API REST externa** com `HttpClient` tipado (`AddHttpClient`)
- Persistência com **EF Core + PostgreSQL**
- Configuração por `appsettings.json` / variáveis de ambiente
- Orquestração completa com **docker-compose** (app + banco)

## 🛠️ Stack

.NET 8 · C# · Worker Service · Entity Framework Core · Npgsql (PostgreSQL) · HttpClient · Docker / docker-compose

## 🚀 Como executar

### Opção 1 — Tudo via Docker (recomendado)

```bash
docker-compose up --build
```

Sobe o PostgreSQL e o coletor juntos. Os logs mostram cada coleta.

### Opção 2 — Local com .NET SDK

Pré-requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download) e um PostgreSQL rodando.

Ajuste a connection string em `appsettings.json` e execute:

```bash
dotnet restore
dotnet run
```

## ⚙️ Configuração

| Chave                      | Descrição                              | Padrão |
|----------------------------|----------------------------------------|--------|
| `ConnectionStrings:Postgres` | String de conexão do PostgreSQL       | local  |
| `Coleta:IntervaloMinutos`  | Intervalo entre coletas (minutos)      | 60     |

## 🗃️ Dado coletado

Cada registro na tabela `Cotacoes`: `Par` (ex.: USD-BRL), `Valor` e `ColetadaEm` (UTC).

## 👤 Autor

**Edinaldo Silva** — Analista de Sistemas e Desenvolvedor .NET
[GitHub](https://github.com/edinaldo-go-silva)
