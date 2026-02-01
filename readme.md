# Primeiros Passos - MigrationEngine Template

Este documento explica como utilizar o template MigrationEngine para criar seu proprio motor de migracao.

> **Requisitos**: .NET 10 SDK

---

## Indice

1. [Visao Geral da Arquitetura](#1-visao-geral-da-arquitetura)
2. [Estrutura do Projeto](#2-estrutura-do-projeto)
3. [Fluxo de uma Mensagem](#3-fluxo-de-uma-mensagem)
4. [Como Criar um Novo Command](#4-como-criar-um-novo-command)
5. [Como Criar um Novo Event](#5-como-criar-um-novo-event)
6. [Configuracao do Ambiente](#6-configuracao-do-ambiente)
7. [Integrando SDKs da Empresa](#7-integrando-sdks-da-empresa)
8. [Feature Flags](#8-feature-flags)
9. [Observabilidade](#9-observabilidade)
10. [Checklist do Desenvolvedor](#10-checklist-do-desenvolvedor)

---

## 1. Visao Geral da Arquitetura

O projeto segue **Clean Architecture** com **CQRS (Command Query Responsibility Segregation)** usando MediatR.

```
┌─────────────────────────────────────────────────────────────────────┐
│                           KAFKA TOPIC                                │
└─────────────────────────────────────────────────────────────────────┘
                                  │
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    MigrationEngine.Worker                            │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  KafkaConsumerHostedService (BackgroundService)              │   │
│  │     - Consome mensagens continuamente                        │   │
│  │     - Extrai CorrelationId                                   │   │
│  │     - Passa para MessageRouter                               │   │
│  └──────────────────────────────────────────────────────────────┘   │
│                                  │                                   │
│                                  ▼                                   │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  MessageRouter                                                │   │
│  │     - Le propriedade "name" do JSON                          │   │
│  │     - Encontra o Consumer registrado                         │   │
│  │     - Despacha para o Consumer correto                       │   │
│  └──────────────────────────────────────────────────────────────┘   │
│                                  │                                   │
│                                  ▼                                   │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  Consumer (ex: ConfigureMigrationConsumer)                   │   │
│  │     - Deserializa JSON para o tipo fortemente tipado         │   │
│  │     - Envia Command para MediatR                             │   │
│  └──────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
                                  │
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    MigrationEngine.Application                       │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  MediatR Pipeline                                             │   │
│  │     1. CorrelationIdBehavior (propaga CorrelationId)         │   │
│  │     2. Handler (logica de negocio)                           │   │
│  └──────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
                                  │
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                  MigrationEngine.Infrastructure                      │
│     - Kafka (publicar events/commands)                              │
│     - Redis (cache)                                                 │
│     - SQL Server / DynamoDB (persistencia)                          │
│     - Hangfire (jobs em background)                                 │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 2. Estrutura do Projeto

```
MigrationEngine/
├── MigrationEngine.Worker/           # Entry Point - Kafka Consumer
│   ├── IOC/                          # Injecao de Dependencia
│   │   └── DependencyInjection.cs
│   ├── Configuration/                # Configuracoes tipadas
│   ├── Consumers/                    # Consumers de mensagens
│   │   ├── IMessageConsumer.cs       # Interface base
│   │   ├── BaseMessageConsumer.cs    # Classe base
│   │   ├── MessageRouter.cs          # Roteador de mensagens
│   │   └── _SampleConsumer.cs        # Exemplo
│   ├── HostedServices/
│   │   └── KafkaConsumerHostedService.cs
│   └── appsettings.json
│
├── MigrationEngine.Contracts/        # Commands, Events, DTOs
│   └── Messaging/
│       ├── IMessage.cs               # Interface base
│       ├── ICommand.cs               # Interface para commands
│       ├── IEvent.cs                 # Interface para events
│       ├── BaseMessage.cs            # Record base
│       ├── Commands/                 # Seus commands
│       │   └── ConfigureMigrationCommand.cs
│       └── Events/                   # Seus events
│
├── MigrationEngine.Application/      # Handlers e Behaviors
│   ├── Behaviors/
│   │   └── CorrelationIdBehavior.cs
│   ├── Handlers/                     # Seus handlers MediatR
│   │   └── (criar aqui)
│   └── Common/
│       └── CorrelationIdProvider.cs
│
├── MigrationEngine.Domain/           # Entidades e Value Objects
│   └── Common/
│       ├── Entity.cs
│       └── ICorrelationIdProvider.cs
│
├── MigrationEngine.Infrastructure/   # Implementacoes externas
│   ├── Messaging/Kafka/
│   │   ├── Sdk/                      # SDK da empresa (implementar)
│   │   │   ├── KafkaProducerAdapter.cs
│   │   │   └── KafkaConsumerAdapter.cs
│   │   └── KafkaOptions.cs
│   ├── Cache/
│   │   └── Sdk/
│   │       └── RedisCacheAdapter.cs
│   ├── Persistence/
│   │   └── Context/Sdk/
│   │       └── DynamoDbContextAdapter.cs
│   └── Jobs/Hangfire/
│
└── MigrationEngine.API/              # Endpoints HTTP (opcional)
    ├── IOC/
    └── Endpoints/
```

---

## 3. Fluxo de uma Mensagem

### 3.1 Estrutura da Mensagem Kafka

Todas as mensagens chegam como JSON no **body** (nao em headers):

```json
{
  "name": "CONFIGURE_MIGRATION_COMMAND",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "timestamp": "2024-01-15T10:30:00Z",
  "partitionKey": "company-123",
  "sortKey": "migration-001",
  "companyKey": "company-123",
  "phaseId": "phase-1",
  "idempotencyKey": "unique-key-123",
  "migrationId": "mig-001",
  "sourceSystem": "LegacyERP",
  "targetSystem": "NewERP",
  "description": "Migracao de clientes"
}
```

### 3.2 Fluxo Completo

```
1. KAFKA                     Mensagem JSON chega no topico
      │
      ▼
2. KafkaConsumerHostedService    Consome a mensagem
      │                          Extrai CorrelationId do JSON
      │                          Cria scope de DI
      │
      ▼
3. MessageRouter                 Le campo "name" do JSON
      │                          Busca Consumer registrado para "CONFIGURE_MIGRATION_COMMAND"
      │
      ▼
4. ConfigureMigrationConsumer    Deserializa JSON → ConfigureMigrationCommand
      │                          Chama _mediator.Send(command)
      │
      ▼
5. CorrelationIdBehavior         Pipeline MediatR
      │                          Garante CorrelationId no escopo
      │
      ▼
6. ConfigureMigrationHandler     Executa logica de negocio
      │                          Acessa DB, Cache, etc.
      │                          Retorna Result
      │
      ▼
7. Consumer                      Recebe o resultado
      │                          Faz log
      │
      ▼
8. KafkaConsumerHostedService    Commit offset no Kafka
```

---

## 4. Como Criar um Novo Command

### Passo 1: Criar o Command em Contracts

📁 `MigrationEngine.Contracts/Messaging/Commands/AbortMigrationCommand.cs`

```csharp
using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Commands;

/// <summary>
/// Command para abortar uma migracao em andamento.
/// </summary>
public record AbortMigrationCommand : BaseMessage, ICommand<AbortMigrationResult>
{
    // IMPORTANTE: Este valor deve corresponder ao "name" que vem no JSON
    public const string MessageName = "ABORT_MIGRATION_COMMAND";

    [JsonPropertyName("migrationId")]
    public required string MigrationId { get; init; }

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("abortedBy")]
    public required string AbortedBy { get; init; }
}

/// <summary>
/// Resultado do comando de abort.
/// </summary>
public record AbortMigrationResult(
    bool Success,
    string? Message,
    string? MigrationId
);
```

### Passo 2: Criar o Handler em Application

📁 `MigrationEngine.Application/Handlers/AbortMigrationHandler.cs`

```csharp
using MediatR;
using Microsoft.Extensions.Logging;
using MigrationEngine.Contracts.Messaging.Commands;

namespace MigrationEngine.Application.Handlers;

public class AbortMigrationHandler : IRequestHandler<AbortMigrationCommand, AbortMigrationResult>
{
    private readonly ILogger<AbortMigrationHandler> _logger;
    // Injetar outros servicos conforme necessario:
    // private readonly IMigrationRepository _repository;
    // private readonly IMessageBus _messageBus;

    public AbortMigrationHandler(ILogger<AbortMigrationHandler> logger)
    {
        _logger = logger;
    }

    public async Task<AbortMigrationResult> Handle(
        AbortMigrationCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Abortando migracao {MigrationId} por {AbortedBy}. Motivo: {Reason}",
            request.MigrationId,
            request.AbortedBy,
            request.Reason);

        // TODO: Implementar logica de negocio
        // 1. Buscar migracao no banco
        // 2. Validar se pode ser abortada
        // 3. Atualizar status
        // 4. Publicar evento MigrationAbortedEvent

        await Task.CompletedTask; // Placeholder

        return new AbortMigrationResult(
            Success: true,
            Message: "Migracao abortada com sucesso",
            MigrationId: request.MigrationId
        );
    }
}
```

### Passo 3: Criar o Consumer em Worker

📁 `MigrationEngine.Worker/Consumers/AbortMigrationConsumer.cs`

```csharp
using MediatR;
using MigrationEngine.Contracts.Messaging.Commands;

namespace MigrationEngine.Worker.Consumers;

/// <summary>
/// Consumer para processar comandos de abort de migracao.
/// </summary>
public class AbortMigrationConsumer : BaseMessageConsumer<AbortMigrationCommand>
{
    private readonly IMediator _mediator;
    private readonly ILogger<AbortMigrationConsumer> _logger;

    // IMPORTANTE: Deve corresponder a AbortMigrationCommand.MessageName
    public override string MessageName => AbortMigrationCommand.MessageName;

    public AbortMigrationConsumer(IMediator mediator, ILogger<AbortMigrationConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task HandleAsync(AbortMigrationCommand message, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Recebido {MessageName} para migracao {MigrationId}",
            message.Name,
            message.MigrationId);

        // Delega para o Handler via MediatR
        var result = await _mediator.Send(message, cancellationToken);

        _logger.LogInformation(
            "Comando processado: Success={Success}, Message={Message}",
            result.Success,
            result.Message);
    }
}
```

### Passo 4: Registrar o Consumer na DI

📁 `MigrationEngine.Worker/IOC/DependencyInjection.cs`

Adicione no metodo `AddMessageConsumers()`:

```csharp
private static IServiceCollection AddMessageConsumers(this IServiceCollection services)
{
    // ... consumers existentes ...

    // AbortMigrationConsumer
    services.AddScoped<AbortMigrationConsumer>();
    services.AddScoped<IMessageConsumer>(sp => sp.GetRequiredService<AbortMigrationConsumer>());

    return services;
}
```

### Resumo - Checklist para Novo Command

- [ ] Criar `[Nome]Command.cs` em `Contracts/Messaging/Commands/`
- [ ] Criar `[Nome]Handler.cs` em `Application/Handlers/`
- [ ] Criar `[Nome]Consumer.cs` em `Worker/Consumers/`
- [ ] Registrar Consumer em `Worker/IOC/DependencyInjection.cs`

---

## 5. Como Criar um Novo Event

Events seguem o mesmo padrao, mas sao usados para notificar que algo aconteceu.

### Passo 1: Criar o Event em Contracts

📁 `MigrationEngine.Contracts/Messaging/Events/MigrationCompletedEvent.cs`

```csharp
using System.Text.Json.Serialization;

namespace MigrationEngine.Contracts.Messaging.Events;

public record MigrationCompletedEvent : BaseMessage, IEvent
{
    public const string MessageName = "MIGRATION_COMPLETED_EVENT";

    [JsonPropertyName("migrationId")]
    public required string MigrationId { get; init; }

    [JsonPropertyName("recordsProcessed")]
    public int RecordsProcessed { get; init; }

    [JsonPropertyName("completedAt")]
    public DateTime CompletedAt { get; init; }
}
```

### Passo 2: Publicar o Event (de dentro de um Handler)

```csharp
public class CompleteMigrationHandler : IRequestHandler<CompleteMigrationCommand, Result>
{
    private readonly IMessageBus _messageBus;

    public async Task<Result> Handle(CompleteMigrationCommand request, CancellationToken ct)
    {
        // ... logica de negocio ...

        // Publicar evento
        var @event = new MigrationCompletedEvent
        {
            Name = MigrationCompletedEvent.MessageName,
            CorrelationId = request.CorrelationId,
            MigrationId = request.MigrationId,
            RecordsProcessed = 1500,
            CompletedAt = DateTime.UtcNow
        };

        await _messageBus.PublishEventAsync(@event, "migration-events-topic", ct);

        return Result.Success();
    }
}
```

---

## 6. Configuracao do Ambiente

### 6.1 appsettings.json

```json
{
  "Features": {
    "Hangfire": {
      "Enabled": false,
      "Dashboard": false
    },
    "KafkaConsumer": {
      "Enabled": true,
      "Topics": ["migration-commands", "migration-events"]
    }
  },
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "ConsumerGroup": "migration-engine-group",
    "DefaultTopics": ["migration-commands"]
  },
  "Cache": {
    "Enabled": true,
    "ConnectionString": "localhost:6379"
  },
  "Database": {
    "Sql": {
      "Enabled": true,
      "Provider": "SqlServer",
      "ConnectionString": "Server=localhost;Database=MigrationEngine;..."
    },
    "NoSql": {
      "Enabled": false,
      "Provider": "DynamoDb"
    }
  }
}
```

### 6.2 Variaveis de Ambiente (Producao)

```bash
# Kafka
Kafka__BootstrapServers=kafka-prod:9092
Kafka__ConsumerGroup=migration-engine-prod

# Redis
Cache__ConnectionString=redis-prod:6379

# SQL Server
Database__Sql__ConnectionString=Server=sql-prod;Database=MigrationEngine;...

# Telemetria
Telemetry__OtlpEndpoint=http://otel-collector:4317
```

---

## 7. Integrando SDKs da Empresa

Os adapters estao com `NotImplementedException` para voce implementar com os SDKs da sua empresa.

### 7.1 Kafka Producer

📁 `Infrastructure/Messaging/Kafka/Sdk/KafkaProducerAdapter.cs`

```csharp
public class KafkaProducerAdapter : IKafkaProducer
{
    // TODO: Injetar SDK da empresa
    // private readonly EmpresaKafkaClient _client;

    public async Task ProduceAsync<T>(string topic, T message, CancellationToken ct)
    {
        // TODO: Implementar com SDK da empresa
        // var json = JsonSerializer.Serialize(message);
        // await _client.ProduceAsync(topic, json);

        throw new NotImplementedException("Implementar com SDK Kafka da empresa");
    }
}
```

### 7.2 Kafka Consumer

📁 `Infrastructure/Messaging/Kafka/Sdk/KafkaConsumerAdapter.cs`

```csharp
public class KafkaConsumerAdapter : IKafkaConsumer
{
    public async Task<ConsumeResult<T>?> ConsumeAsync<T>(CancellationToken ct)
    {
        // TODO: Implementar consumo com SDK da empresa
        throw new NotImplementedException("Implementar com SDK Kafka da empresa");
    }

    public void Subscribe(params string[] topics)
    {
        // TODO: Implementar subscribe com SDK
    }
}
```

### 7.3 Redis Cache

📁 `Infrastructure/Cache/Sdk/RedisCacheAdapter.cs`

```csharp
public class RedisCacheAdapter : ICacheService
{
    public async Task<T?> GetAsync<T>(string key, CancellationToken ct)
    {
        // TODO: Implementar com StackExchange.Redis ou SDK da empresa
        throw new NotImplementedException();
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration, CancellationToken ct)
    {
        // TODO: Implementar
        throw new NotImplementedException();
    }
}
```

---

## 8. Feature Flags

### 8.1 Hangfire (Jobs em Background)

Para habilitar o Hangfire:

```json
{
  "Features": {
    "Hangfire": {
      "Enabled": true,
      "Dashboard": true
    }
  }
}
```

### 8.2 Kafka Consumer

Para desabilitar o consumo de Kafka (util para testes):

```json
{
  "Features": {
    "KafkaConsumer": {
      "Enabled": false
    }
  }
}
```

### 8.3 Bancos de Dados

SQL e NoSQL podem rodar simultaneamente:

```json
{
  "Database": {
    "Sql": { "Enabled": true },
    "NoSql": { "Enabled": true }
  }
}
```

---

## 9. Observabilidade

### 9.1 CorrelationId - Visao Geral

O CorrelationId permite rastrear uma requisicao atraves de todos os servicos e operacoes. Ele e propagado automaticamente:

1. Extraido do JSON da mensagem (Kafka) ou header HTTP
2. Armazenado em `AsyncLocal` (thread-safe)
3. Disponivel via injecao de dependencia (`ICorrelationIdProvider`)
4. Injetado em todos os logs automaticamente
5. Passado para novos Commands/Events publicados

### 9.2 Arquitetura do CorrelationId

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                         FONTES DE CORRELATIONID                              │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│   HTTP Request                          Kafka Message                        │
│   ┌─────────────────┐                   ┌─────────────────┐                 │
│   │ Header:         │                   │ Body JSON:      │                 │
│   │ X-Correlation-Id│                   │ "correlationId" │                 │
│   └────────┬────────┘                   └────────┬────────┘                 │
│            │                                     │                           │
│            ▼                                     ▼                           │
│   CorrelationIdMiddleware          KafkaConsumerHostedService               │
│            │                                     │                           │
│            └──────────────┬──────────────────────┘                          │
│                           ▼                                                  │
│            ┌──────────────────────────────┐                                 │
│            │   CorrelationIdAccessor      │  ◄── AsyncLocal<string>         │
│            │   (acesso estatico)          │      (propagacao async)         │
│            └──────────────┬───────────────┘                                 │
│                           │                                                  │
│                           ▼                                                  │
│            ┌──────────────────────────────┐                                 │
│            │   ICorrelationIdProvider     │  ◄── Scoped (1 por request)     │
│            │   (injecao de dependencia)   │                                 │
│            └──────────────┬───────────────┘                                 │
│                           │                                                  │
│                           ▼                                                  │
│   ┌─────────────────────────────────────────────────────────────────┐       │
│   │                    SERVICOS DA APLICACAO                         │       │
│   │  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐              │       │
│   │  │ SQL Insert  │  │ NoSQL Put   │  │ Kafka Pub   │              │       │
│   │  │ SQL Select  │  │ NoSQL Get   │  │ Cache Get   │              │       │
│   │  └─────────────┘  └─────────────┘  └─────────────┘              │       │
│   │         │                │                │                      │       │
│   │         └────────────────┴────────────────┘                      │       │
│   │                          │                                       │       │
│   │                          ▼                                       │       │
│   │              Logs com CorrelationId                              │       │
│   └─────────────────────────────────────────────────────────────────┘       │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘
```

### 9.3 Componentes do CorrelationId

| Componente | Camada | Arquivo | Responsabilidade |
|------------|--------|---------|------------------|
| `ICorrelationIdProvider` | Domain | `Domain/Common/ICorrelationIdProvider.cs` | Interface para injecao |
| `CorrelationIdProvider` | Application | `Application/Common/CorrelationIdProvider.cs` | Implementacao scoped |
| `CorrelationIdAccessor` | Infrastructure | `Infrastructure/Correlation/CorrelationIdAccessor.cs` | Acesso estatico via AsyncLocal |
| `CorrelationIdMiddleware` | Infrastructure | `Infrastructure/Correlation/CorrelationIdMiddleware.cs` | Extrai de HTTP requests |
| `CorrelationIdBehavior` | Application | `Application/Behaviors/CorrelationIdBehavior.cs` | Pipeline MediatR |

### 9.4 Como Usar o CorrelationId

#### Injecao em qualquer servico

```csharp
using MigrationEngine.Domain.Common;

public class MeuServico
{
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MeuServico> _logger;

    public MeuServico(
        ICorrelationIdProvider correlationIdProvider,
        ILogger<MeuServico> logger)
    {
        _correlationIdProvider = correlationIdProvider;
        _logger = logger;
    }

    public async Task ExecutarAsync()
    {
        // O CorrelationId ja esta configurado automaticamente
        var correlationId = _correlationIdProvider.CorrelationId;

        _logger.LogInformation(
            "Executando operacao com CorrelationId: {CorrelationId}",
            correlationId);
    }
}
```

#### Exemplo: SQL Insert com CorrelationId

```csharp
public class MigrationJobRepository : IMigrationJobRepository
{
    private readonly ICorrelationIdProvider _correlationIdProvider;
    private readonly ILogger<MigrationJobRepository> _logger;

    public async Task AddAsync(MigrationJob entity, CancellationToken ct)
    {
        _logger.LogInformation(
            "[SQL INSERT] JobId: {Id}, CorrelationId: {CorrelationId}",
            entity.Id, _correlationIdProvider.CorrelationId);

        await _dbContext.MigrationJobs.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);
    }
}
```

#### Exemplo: NoSQL Put com CorrelationId

```csharp
public class MigrationJobNoSqlRepository : IMigrationJobNoSqlRepository
{
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public async Task SaveAsync(MigrationJob job, CancellationToken ct)
    {
        _logger.LogInformation(
            "[NOSQL PUT] JobId: {Id}, CorrelationId: {CorrelationId}",
            job.Id, _correlationIdProvider.CorrelationId);

        await _dynamoContext.PutItemAsync(job, ct);
    }
}
```

#### Exemplo: Publicar Evento Kafka com CorrelationId

```csharp
public class MigrationJobService
{
    private readonly IMessageBus _messageBus;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public async Task CreateJobAsync(string name, CancellationToken ct)
    {
        var job = MigrationJob.Create(name, _correlationIdProvider.CorrelationId);

        // O CorrelationId e propagado para o evento
        var @event = new MigrationJobCreatedEvent
        {
            Name = MigrationJobCreatedEvent.MessageName,
            CorrelationId = _correlationIdProvider.CorrelationId,  // Mesmo ID!
            MigrationJobId = job.Id,
            JobName = job.Name
        };

        await _messageBus.PublishEventAsync(@event, cancellationToken: ct);
    }
}
```

### 9.5 Fluxo Completo - Exemplo Pratico

```
1. HTTP Request chega com header "X-Correlation-Id: abc-123"
   │
   ▼
2. CorrelationIdMiddleware extrai e seta:
   - CorrelationIdAccessor.CorrelationId = "abc-123"
   - ICorrelationIdProvider.SetCorrelationId("abc-123")
   │
   ▼
3. Controller chama MigrationJobService.CreateJobAsync()
   │
   ▼
4. MigrationJobService usa _correlationIdProvider.CorrelationId
   │
   ├──► SQL INSERT - Log: "[SQL] JobId: xxx, CorrelationId: abc-123"
   │
   ├──► NoSQL PUT - Log: "[NOSQL] JobId: xxx, CorrelationId: abc-123"
   │
   └──► Kafka PUBLISH - Evento com CorrelationId: "abc-123"
        │
        ▼
5. Outro Worker consome o evento Kafka
   │
   ▼
6. KafkaConsumerHostedService extrai CorrelationId do JSON
   - CorrelationIdAccessor.CorrelationId = "abc-123"
   │
   ▼
7. Proximo servico continua com o mesmo CorrelationId
   - Todos os logs mostram: CorrelationId: abc-123
```

### 9.6 Redis Cache com CorrelationId

O cache Redis e integrado com CorrelationId para rastreabilidade completa.

#### Configuracao (appsettings.json)

```json
{
  "Cache": {
    "Enabled": true,
    "ConnectionString": "localhost:6379",
    "InstanceName": "MigrationEngine:",
    "DefaultExpirationMinutes": 60
  }
}
```

#### Componentes

| Componente | Arquivo | Descricao |
|------------|---------|-----------|
| `ICacheService` | `Application/Abstractions/ICacheService.cs` | Interface generica de cache |
| `RedisCacheAdapter` | `Infrastructure/Cache/Sdk/RedisCacheAdapter.cs` | Implementacao Redis (SDK) |
| `IMigrationJobCacheService` | `Application/Abstractions/IMigrationJobCacheService.cs` | Cache especifico para MigrationJob |
| `MigrationJobCacheService` | `Infrastructure/Cache/MigrationJobCacheService.cs` | Implementacao com logging |

#### Exemplo de Uso

```csharp
public class MeuServico
{
    private readonly IMigrationJobCacheService _cacheService;
    private readonly IMigrationJobRepository _sqlRepository;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public async Task<MigrationJob?> GetJobAsync(Guid jobId, CancellationToken ct)
    {
        // Tenta buscar do cache primeiro
        var job = await _cacheService.GetByIdAsync(jobId, ct);

        if (job != null)
        {
            _logger.LogDebug(
                "[CACHE HIT] JobId: {JobId}, CorrelationId: {CorrelationId}",
                jobId, _correlationIdProvider.CorrelationId);
            return job;
        }

        // Cache miss - busca do banco
        _logger.LogDebug(
            "[CACHE MISS] JobId: {JobId}, CorrelationId: {CorrelationId}",
            jobId, _correlationIdProvider.CorrelationId);

        job = await _sqlRepository.GetByIdAsync(jobId, ct);

        if (job != null)
        {
            await _cacheService.SetAsync(job, ct);
        }

        return job;
    }
}
```

#### Padrao Cache-Aside com GetOrLoadAsync

```csharp
// Busca do cache ou carrega do banco automaticamente
var job = await _cacheService.GetOrLoadAsync(
    jobId,
    factory: () => _sqlRepository.GetByIdAsync(jobId, ct),
    expiration: TimeSpan.FromMinutes(30),
    cancellationToken: ct);
```

---

### 9.7 Metricas e Tracing com OpenTelemetry

O sistema usa OpenTelemetry para metricas e tracing, integrado com CorrelationId.

#### Configuracao (appsettings.json)

```json
{
  "Telemetry": {
    "Enabled": true,
    "ServiceName": "MigrationEngine",
    "ServiceVersion": "1.0.0",
    "OtlpEndpoint": "http://otel-collector:4317",
    "EnableTracing": true,
    "EnableMetrics": true,
    "EnableLogging": true,
    "EnableConsoleExporter": false
  }
}
```

#### Metricas Disponiveis

| Metrica | Tipo | Descricao |
|---------|------|-----------|
| `migration.jobs.created` | Counter | Jobs criados |
| `migration.jobs.completed` | Counter | Jobs completados |
| `migration.jobs.failed` | Counter | Jobs com falha |
| `migration.records.processed` | Counter | Registros processados |
| `migration.kafka.messages.consumed` | Counter | Mensagens Kafka consumidas |
| `migration.kafka.messages.published` | Counter | Mensagens Kafka publicadas |
| `migration.cache.hits` | Counter | Cache hits |
| `migration.cache.misses` | Counter | Cache misses |
| `migration.job.duration` | Histogram | Duracao dos jobs |
| `migration.message.processing.duration` | Histogram | Duracao do processamento |

#### Exemplo de Uso - Metricas

```csharp
public class MeuServico
{
    private readonly IMigrationMetrics _metrics;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public async Task ProcessarMigracaoAsync(MigrationJob job, CancellationToken ct)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // ... processar migracao ...
            var recordsProcessed = 1500;

            stopwatch.Stop();

            // Registrar metricas de sucesso
            _metrics.RecordJobCompleted(
                sourceSystem: job.SourceSystem,
                targetSystem: job.TargetSystem,
                recordsProcessed: recordsProcessed,
                duration: stopwatch.Elapsed,
                companyKey: job.CompanyKey);
        }
        catch (Exception ex)
        {
            // Registrar metricas de falha
            _metrics.RecordJobFailed(
                sourceSystem: job.SourceSystem,
                targetSystem: job.TargetSystem,
                errorType: ex.GetType().Name,
                companyKey: job.CompanyKey);

            throw;
        }
    }
}
```

#### Exemplo de Uso - Tracing

```csharp
public class MeuServico
{
    private readonly IMigrationMetrics _metrics;

    public async Task ProcessarAsync(CancellationToken ct)
    {
        // Cria um span/activity automaticamente com CorrelationId
        using var activity = _metrics.StartActivity("ProcessarMigracao", ActivityKind.Internal);

        // Ou usar BeginOperation para rastrear duracao
        using var operationScope = _metrics.BeginOperation("ProcessarMigracao");

        // ... codigo da operacao ...
        // Logs automaticos de inicio e fim com duracao e CorrelationId
    }
}
```

#### Fluxo Completo com Cache, Metricas e CorrelationId

```
1. Request HTTP chega
   │
   ▼
2. CorrelationIdMiddleware seta CorrelationId
   │
   ▼
3. MigrationJobService.CreateJobAsync()
   │
   ├──► _metrics.StartActivity("CreateMigrationJob")  [TRACE]
   │
   ├──► SQL INSERT
   │    └── Log: [SQL] JobId: xxx, CorrelationId: abc-123
   │
   ├──► NoSQL PUT
   │    └── Log: [NOSQL] JobId: xxx, CorrelationId: abc-123
   │
   ├──► Redis SET
   │    └── Log: [REDIS SET] JobId: xxx, CorrelationId: abc-123
   │
   ├──► Kafka PUBLISH
   │    └── Log: [KAFKA] JobId: xxx, CorrelationId: abc-123
   │
   └──► _metrics.RecordJobCreated(...)  [METRICS]
        └── Tags: source.system, target.system, correlation.id
```

---

### 9.8 Logs Estruturados

Todos os logs incluem automaticamente:

```json
{
  "timestamp": "2024-01-15T10:30:00Z",
  "level": "Information",
  "message": "Processando migracao",
  "correlationId": "550e8400-e29b-41d4-a716-446655440000",
  "migrationId": "mig-001"
}
```

### 9.9 Health Checks

Endpoints disponiveis:

- `GET /health` - Status geral
- `GET /health/ready` - Readiness (Kafka, Redis, DB)
- `GET /health/live` - Liveness

---

## 10. Checklist do Desenvolvedor

### Antes de Comecar

- [ ] Configurar `appsettings.json` com conexoes corretas
- [ ] Implementar adapters SDK em `Infrastructure/*/Sdk/`
- [ ] Criar topicos Kafka necessarios

### Para Cada Nova Feature

1. **Definir o Command/Event**
   - [ ] Criar arquivo em `Contracts/Messaging/Commands/` ou `Events/`
   - [ ] Definir `MessageName` constante
   - [ ] Definir propriedades com `[JsonPropertyName]`

2. **Implementar a Logica**
   - [ ] Criar Handler em `Application/Handlers/`
   - [ ] Injetar repositorios e servicos necessarios

3. **Conectar ao Kafka**
   - [ ] Criar Consumer em `Worker/Consumers/`
   - [ ] Registrar Consumer em `Worker/IOC/DependencyInjection.cs`

4. **Testar**
   - [ ] Criar testes unitarios para o Handler
   - [ ] Testar consumo de mensagens localmente

### Comandos Uteis

```bash
# Buildar solucao
dotnet build MigrationEngine.sln

# Rodar Worker
dotnet run --project MigrationEngine.Worker

# Rodar testes
dotnet test MigrationEngine.UnitTests

# Verificar health
curl http://localhost:5000/health
```

---

## Duvidas Frequentes

### Por que nao usar Kafka Headers?

As mensagens deste sistema trafegam com todas as propriedades no body JSON para compatibilidade com sistemas legados e facilitar debug.

### Posso ter multiplos Consumers para o mesmo MessageName?

Nao. O `MessageRouter` mapeia 1:1 entre `MessageName` e `Consumer`. Se precisar de multiplos handlers, use MediatR Notifications.

### Como adicionar um novo behavior no pipeline MediatR?

Registre em `Application/DependencyInjection.cs`:

```csharp
cfg.AddOpenBehavior(typeof(SeuNovoBehavior<,>));
```

### Como publicar mensagens de volta para o Kafka?

Injete `IMessageBus` no seu Handler:

```csharp
await _messageBus.PublishEventAsync(evento, "topic-name", ct);
```

---

**Bom desenvolvimento!** 🚀
