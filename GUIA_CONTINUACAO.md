# Guia de Continuação da Migração para Microserviços

## ✅ Progresso Atual

### Completado:

1. ✅ **Plano de Migração Documentado** ([MIGRATION_PLAN.md](MIGRATION_PLAN.md))
2. ✅ **Estrutura de Solução Criada**
3. ✅ **Projeto Compartilhado (SharedKernel)**
   - Events (Eventos de domínio)
   - Enums compartilhados
4. ✅ **PedidoService (Order Service) - COMPLETO**
   - ✅ Core com Entidades e Use Cases
   - ✅ Infrastructure com MongoDB Repository
   - ✅ API com Controllers
   - ✅ Integração com RabbitMQ (MassTransit)
   - ✅ Health Checks configurados

### Nova Estrutura de Arquivos:

```
Tech-Challenge-Hexagonal/
├── Servicos/
│   ├── PedidoService/ ✅ COMPLETO
│   │   ├── Api/
│   │   │   ├── Controllers/PedidosController.cs
│   │   │   ├── DTOs/
│   │   │   ├── Program.cs
│   │   │   └── appsettings.json
│   │   ├── Core/
│   │   │   ├── Entity/Pedido.cs
│   │   │   ├── Interfaces/IPedidoRepository.cs
│   │   │   └── UseCases/PedidoUseCases.cs
│   │   └── Infrastructure/
│   │       └── Persistence/
│   │           ├── MongoDbSettings.cs
│   │           └── PedidoRepository.cs
│   ├── ProdutoService/ ⏳ PENDENTE
│   └── PagamentoService/ ⏳ PENDENTE
├── Compartilhado/ ✅ COMPLETO
│   └── Compartilhado/
│       ├── Events/
│       │   ├── PedidoCriadoEvent.cs
│       │   ├── PagamentoConfirmadoEvent.cs
│       │   ├── PagamentoFalhouEvent.cs
│       │   ├── StatusPedidoAlteradoEvent.cs
│       │   └── ProdutoAtualizadoEvent.cs
│       └── Enums/
│           ├── EStatusPedido.cs
│           ├── ECategoriaProduto.cs
│           └── EStatusPagamento.cs
├── ApiGateway/ ⏳ PENDENTE
├── MIGRATION_PLAN.md ✅
└── TechChallenge.Microservices.sln ✅
```

---

## 🚀 Próximos Passos

### Passo 1: Implementar ProdutoService (Product Service)

**O que fazer:**

#### 1.1 Criar Entidades do Core
```bash
# Arquivo: Servicos/ProdutoService/Core/Entity/Produto.cs
```

Migrar de [Core/Entity/Produto.cs](Core/Entity/Produto.cs) para o novo serviço.

**Entidades necessárias:**
- `Produto` (Id, Nome, Descricao, Preco, Categoria, ImagemUrl, IsActive)

#### 1.2 Criar Repositório e Interface

```bash
# Arquivo: Servicos/ProdutoService/Core/Interfaces/IProdutoRepository.cs
# Arquivo: Servicos/ProdutoService/Infrastructure/Persistence/ProdutoRepository.cs
```

**Métodos:**
- `Task<Produto> CriarAsync(Produto produto)`
- `Task<Produto?> ObterPorIdAsync(Guid id)`
- `Task<List<Produto>> ObterTodosAsync()`
- `Task<List<Produto>> ObterPorCategoriaAsync(ECategoriaProduto categoria)`
- `Task<Produto?> AtualizarAsync(Produto produto)`
- `Task<bool> DeletarAsync(Guid id)`

#### 1.3 Adicionar Pacotes NuGet

```bash
cd Servicos/ProdutoService/Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.5
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.5

cd ../Api
dotnet add package MassTransit.RabbitMQ --version 8.2.0
```

#### 1.4 Criar DbContext e Migrations

```bash
# Arquivo: Servicos/ProdutoService/Infrastructure/Persistence/ProdutoDbContext.cs
```

**Configuração:**
- ConnectionString apontando para SQL Server
- Configurar entidades

**Rodar migrations:**
```bash
cd Servicos/ProdutoService/Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Api
dotnet ef database update --startup-project ../Api
```

#### 1.5 Criar Controller e DTOs

```bash
# Arquivo: Servicos/ProdutoService/Api/Controllers/ProdutosController.cs
# Arquivo: Servicos/ProdutoService/Api/DTOs/ProdutoRequest.cs
# Arquivo: Servicos/ProdutoService/Api/DTOs/ProdutoResponse.cs
```

**Endpoints:**
- GET `/api/produtos` - Listar todos
- GET `/api/produtos/{id}` - Obter por ID
- GET `/api/produtos/categoria/{categoria}` - Filtrar por categoria
- POST `/api/produtos` - Criar produto
- PUT `/api/produtos/{id}` - Atualizar produto
- DELETE `/api/produtos/{id}` - Deletar produto

#### 1.6 Configurar appsettings.json

```json
{
  "ConnectionStrings": {
    "ProdutosDb": "Server=localhost;Database=ProdutosDb;User ID=sa;Password=SenhaBanco!123;TrustServerCertificate=True;"
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Username": "guest",
    "Password": "guest"
  }
}
```

---

### Passo 2: Implementar PagamentoService (Payment Service)

**O que fazer:**

#### 2.1 Criar Entidades do Core

Migrar de:
- [Core/Entity/Cliente.cs](Core/Entity/Cliente.cs)
- [Core/Entity/Cobranca.cs](Core/Entity/Cobranca.cs)

**Entidades:**
- `Cliente` (Id, Nome, Email, CPF)
- `Pagamento` (Id, PedidoId, ClienteId, Valor, QrCode, Status, DataPagamento)
- `WebhookEvent` (Id, PagamentoId, TipoEvento, Payload, Processado)

#### 2.2 Integração com Mercado Pago

Migrar [Mercado Pago/Service/MercadoPagoService.cs](Mercado%20Pago/Service/MercadoPagoService.cs) para:
```bash
# Servicos/PagamentoService/Infrastructure/ExternalServices/MercadoPagoService.cs
```

#### 2.3 Consumers (Event Handlers)

Criar handler para consumir eventos:
```csharp
// Servicos/PagamentoService/Api/Consumers/PedidoCriadoConsumer.cs
public class PedidoCriadoConsumer : IConsumer<PedidoCriadoEvent>
{
    public async Task Consume(ConsumeContext<PedidoCriadoEvent> context)
    {
        // Criar registro de pagamento quando pedido é criado
        // Gerar QR Code
    }
}
```

#### 2.4 Webhook Controller

```bash
# Servicos/PagamentoService/Api/Controllers/WebhookController.cs
```

Migrar de [Mercado Pago/Controllers/WebhookController.cs](Mercado%20Pago/Controllers/WebhookController.cs)

#### 2.5 Adicionar Pacotes

```bash
cd Servicos/PagamentoService/Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.5

cd ../Api
dotnet add package MassTransit.RabbitMQ --version 8.2.0
```

---

### Passo 3: Criar API Gateway

**Tecnologia:** YARP (Yet Another Reverse Proxy)

#### 3.1 Adicionar Pacotes

```bash
cd ApiGateway/ApiGateway
dotnet add package Yarp.ReverseProxy --version 2.1.0
```

#### 3.2 Configurar appsettings.json

```json
{
  "ReverseProxy": {
    "Routes": {
      "pedidos-route": {
        "ClusterId": "pedido-service",
        "Match": {
          "Path": "/api/pedidos/{**catch-all}"
        }
      },
      "produtos-route": {
        "ClusterId": "produto-service",
        "Match": {
          "Path": "/api/produtos/{**catch-all}"
        }
      },
      "pagamentos-route": {
        "ClusterId": "pagamento-service",
        "Match": {
          "Path": "/api/pagamentos/{**catch-all}"
        }
      },
      "clientes-route": {
        "ClusterId": "pagamento-service",
        "Match": {
          "Path": "/api/clientes/{**catch-all}"
        }
      },
      "webhook-route": {
        "ClusterId": "pagamento-service",
        "Match": {
          "Path": "/api/webhooks/{**catch-all}"
        }
      }
    },
    "Clusters": {
      "pedido-service": {
        "Destinations": {
          "destination1": {
            "Address": "http://localhost:5001"
          }
        }
      },
      "produto-service": {
        "Destinations": {
          "destination1": {
            "Address": "http://localhost:5002"
          }
        }
      },
      "pagamento-service": {
        "Destinations": {
          "destination1": {
            "Address": "http://localhost:5003"
          }
        }
      }
    }
  }
}
```

#### 3.3 Configurar Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapReverseProxy();

app.Run();
```

---

### Passo 4: Docker Compose para Desenvolvimento Local

Criar `docker-compose.microservices.yml`:

```yaml
version: '3.8'

services:
  # MongoDB para PedidoService
  mongodb:
    image: mongo:7.0
    container_name: mongodb
    ports:
      - "27017:27017"
    environment:
      MONGO_INITDB_ROOT_USERNAME: admin
      MONGO_INITDB_ROOT_PASSWORD: admin123
    volumes:
      - mongodb_data:/data/db
    networks:
      - microservices-network

  # SQL Server para ProdutoService e PagamentoService
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: sqlserver
    ports:
      - "1433:1433"
    environment:
      ACCEPT_EULA: "Y"
      SA_PASSWORD: "SenhaBanco!123"
    volumes:
      - sqlserver_data:/var/opt/mssql
    networks:
      - microservices-network

  # RabbitMQ para mensageria
  rabbitmq:
    image: rabbitmq:3.12-management
    container_name: rabbitmq
    ports:
      - "5672:5672"   # AMQP
      - "15672:15672" # Management UI
    environment:
      RABBITMQ_DEFAULT_USER: guest
      RABBITMQ_DEFAULT_PASS: guest
    volumes:
      - rabbitmq_data:/var/lib/rabbitmq
    networks:
      - microservices-network

  # PedidoService
  pedido-service:
    build:
      context: .
      dockerfile: Servicos/PedidoService/Api/Dockerfile
    container_name: pedido-service
    ports:
      - "5001:8080"
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      MongoDb__ConnectionString: "mongodb://mongodb:27017"
      RabbitMQ__Host: "rabbitmq"
    depends_on:
      - mongodb
      - rabbitmq
    networks:
      - microservices-network

  # ProdutoService
  produto-service:
    build:
      context: .
      dockerfile: Servicos/ProdutoService/Api/Dockerfile
    container_name: produto-service
    ports:
      - "5002:8080"
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ConnectionStrings__ProdutosDb: "Server=sqlserver;Database=ProdutosDb;User ID=sa;Password=SenhaBanco!123;TrustServerCertificate=True;"
      RabbitMQ__Host: "rabbitmq"
    depends_on:
      - sqlserver
      - rabbitmq
    networks:
      - microservices-network

  # PagamentoService
  pagamento-service:
    build:
      context: .
      dockerfile: Servicos/PagamentoService/Api/Dockerfile
    container_name: pagamento-service
    ports:
      - "5003:8080"
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ConnectionStrings__PagamentosDb: "Server=sqlserver;Database=PagamentosDb;User ID=sa;Password=SenhaBanco!123;TrustServerCertificate=True;"
      RabbitMQ__Host: "rabbitmq"
    depends_on:
      - sqlserver
      - rabbitmq
    networks:
      - microservices-network

  # API Gateway
  api-gateway:
    build:
      context: .
      dockerfile: ApiGateway/ApiGateway/Dockerfile
    container_name: api-gateway
    ports:
      - "5000:8080"
    environment:
      ASPNETCORE_ENVIRONMENT: Development
    depends_on:
      - pedido-service
      - produto-service
      - pagamento-service
    networks:
      - microservices-network

volumes:
  mongodb_data:
  sqlserver_data:
  rabbitmq_data:

networks:
  microservices-network:
    driver: bridge
```

**Rodar:**
```bash
docker-compose -f docker-compose.microservices.yml up -d
```

---

### Passo 5: Dockerfiles para cada Serviço

Criar Dockerfile para cada serviço:

**Exemplo: `Servicos/PedidoService/Api/Dockerfile`**

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar solution e csproj files
COPY ["TechChallenge.Microservices.sln", "./"]
COPY ["Compartilhado/Compartilhado/Compartilhado.csproj", "Compartilhado/Compartilhado/"]
COPY ["Servicos/PedidoService/Api/Api.csproj", "Servicos/PedidoService/Api/"]
COPY ["Servicos/PedidoService/Core/Core.csproj", "Servicos/PedidoService/Core/"]
COPY ["Servicos/PedidoService/Infrastructure/Infrastructure.csproj", "Servicos/PedidoService/Infrastructure/"]

# Restore
RUN dotnet restore "Servicos/PedidoService/Api/Api.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/Servicos/PedidoService/Api"
RUN dotnet build "Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Api.dll"]
```

Repetir para `ProdutoService` e `PagamentoService`.

---

### Passo 6: Kubernetes Manifests

Criar novos manifestos em `k8s-microservices/`:

#### 6.1 MongoDB StatefulSet
```yaml
# k8s-microservices/mongodb-statefulset.yaml
```

#### 6.2 RabbitMQ StatefulSet
```yaml
# k8s-microservices/rabbitmq-statefulset.yaml
```

#### 6.3 Deployments para cada Serviço
```yaml
# k8s-microservices/pedido-service-deployment.yaml
# k8s-microservices/produto-service-deployment.yaml
# k8s-microservices/pagamento-service-deployment.yaml
# k8s-microservices/api-gateway-deployment.yaml
```

#### 6.4 Services e HPA
```yaml
# k8s-microservices/pedido-service-service.yaml
# k8s-microservices/pedido-service-hpa.yaml
# (repetir para outros serviços)
```

---

## 🧪 Como Testar

### Testar PedidoService Localmente

1. **Subir MongoDB local:**
```bash
docker run -d -p 27017:27017 --name mongodb mongo:7.0
```

2. **Subir RabbitMQ local:**
```bash
docker run -d -p 5672:5672 -p 15672:15672 --name rabbitmq rabbitmq:3.12-management
```

3. **Rodar o serviço:**
```bash
cd Servicos/PedidoService/Api
dotnet run
```

4. **Acessar Swagger:**
```
http://localhost:5000/swagger
```

5. **Criar um pedido via Swagger ou cURL:**
```bash
curl -X POST http://localhost:5000/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "cliente": {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "nome": "João Silva",
      "cpf": "12345678900"
    },
    "itens": [
      {
        "produto": {
          "id": "223e4567-e89b-12d3-a456-426614174000",
          "nome": "Hambúrguer",
          "preco": 25.00,
          "categoria": "Lanche"
        },
        "quantidade": 2,
        "observacao": "Sem cebola"
      }
    ]
  }'
```

---

## 📋 Checklist Completo

- [x] Plano de migração documentado
- [x] Estrutura de solução criada
- [x] Projeto Compartilhado (SharedKernel)
- [x] **PedidoService completo** ✅
  - [x] Core (Entities, Use Cases, Interfaces)
  - [x] Infrastructure (MongoDB Repository)
  - [x] API (Controllers, DTOs, Program.cs)
  - [x] Integração RabbitMQ
  - [x] Health Checks
- [ ] **ProdutoService**
  - [ ] Core
  - [ ] Infrastructure (SQL Server Repository)
  - [ ] API
- [ ] **PagamentoService**
  - [ ] Core
  - [ ] Infrastructure (SQL Server Repository)
  - [ ] API
  - [ ] Integração Mercado Pago
  - [ ] Webhook Handler
  - [ ] Event Consumers
- [ ] **API Gateway**
  - [ ] YARP Configuration
  - [ ] Routing Rules
- [ ] **Docker Compose**
  - [ ] MongoDB
  - [ ] SQL Server
  - [ ] RabbitMQ
  - [ ] Todos os serviços
- [ ] **Dockerfiles**
  - [ ] PedidoService
  - [ ] ProdutoService
  - [ ] PagamentoService
  - [ ] API Gateway
- [ ] **Kubernetes Manifests**
  - [ ] MongoDB
  - [ ] RabbitMQ
  - [ ] SQL Server
  - [ ] Serviços
  - [ ] API Gateway
- [ ] **Testes**
  - [ ] Testes unitários
  - [ ] Testes de integração
  - [ ] Testes E2E
- [ ] **Observability**
  - [ ] Logging estruturado
  - [ ] Distributed Tracing
  - [ ] Metrics (Prometheus)

---

## 🚨 Pontos de Atenção

1. **Denormalização de Dados:**
   - PedidoService armazena snapshot de Cliente e Produto
   - Isso evita chamadas síncronas entre serviços
   - Atualizar snapshots quando produtos/clientes mudam

2. **Consistência Eventual:**
   - Eventos podem demorar para propagar
   - Implementar retry policies
   - Lidar com falhas de publicação

3. **Transações Distribuídas:**
   - Usar padrão Saga se necessário
   - Compensating transactions para rollback

4. **Segurança:**
   - Implementar autenticação/autorização no Gateway
   - Secure inter-service communication (mTLS)

5. **Migração de Dados:**
   - Executar scripts de migração do banco antigo
   - Período de dual-write
   - Validação de consistência

---

## 📞 Comandos Úteis

```bash
# Build da solution
dotnet build TechChallenge.Microservices.sln

# Rodar um serviço específico
dotnet run --project Servicos/PedidoService/Api

# Criar migration
dotnet ef migrations add MigrationName --project Servicos/ProdutoService/Infrastructure --startup-project Servicos/ProdutoService/Api

# Docker build
docker build -f Servicos/PedidoService/Api/Dockerfile -t pedido-service:latest .

# Kubernetes apply
kubectl apply -f k8s-microservices/
```

---

**Última Atualização:** 2026-01-13
**Status:** PedidoService 100% completo. Próximo: ProdutoService
