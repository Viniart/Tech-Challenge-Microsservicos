# Tech Challenge - Arquitetura de Microserviços

## 🎯 Objetivo

Migração da aplicação monolítica para arquitetura de microserviços com:
- **3 microserviços independentes**
- **3 bancos de dados separados** (1 NoSQL + 2 SQL)
- **Comunicação assíncrona** via RabbitMQ
- **API Gateway** para roteamento
- **Deploy em Kubernetes**

---

## 🏗️ Arquitetura

```
                    ┌─────────────────┐
                    │   API Gateway   │
                    │     (YARP)      │
                    └────────┬────────┘
                             │
          ┌──────────────────┼──────────────────┐
          │                  │                  │
          ▼                  ▼                  ▼
    ┌─────────┐        ┌─────────┐        ┌─────────┐
    │ Pedido  │        │ Produto │        │Pagamento│
    │ Service │        │ Service │        │ Service │
    │         │        │         │        │         │
    │Port 5001│        │Port 5002│        │Port 5003│
    └────┬────┘        └────┬────┘        └────┬────┘
         │                  │                  │
         ▼                  ▼                  ▼
    ┌─────────┐        ┌─────────┐        ┌─────────┐
    │ MongoDB │        │SQL Server│       │SQL Server│
    │ (NoSQL) │        │          │       │          │
    └─────────┘        └─────────┘        └─────────┘

              ┌──────────────────────────┐
              │   RabbitMQ (Mensageria)  │
              │   Event-Driven Arch      │
              └──────────────────────────┘
```

---

## 📦 Microserviços

### 1. **PedidoService (Order Service)** ✅ IMPLEMENTADO

**Banco de Dados:** MongoDB (NoSQL)

**Responsabilidades:**
- Criação e gerenciamento de pedidos
- Controle de status do pedido
- Fila de preparação (kitchen display)
- Histórico de pedidos

**Tecnologias:**
- ASP.NET Core 8.0
- MongoDB.Driver 2.24.0
- MassTransit.RabbitMQ 8.2.0

**Endpoints:**
- `POST /api/pedidos` - Criar pedido
- `GET /api/pedidos` - Listar pedidos
- `GET /api/pedidos/{id}` - Obter pedido
- `GET /api/pedidos/status/{status}` - Filtrar por status
- `PUT /api/pedidos/{id}/status` - Atualizar status
- `POST /api/pedidos/{id}/iniciar-preparo` - Iniciar preparo
- `POST /api/pedidos/{id}/finalizar-preparo` - Finalizar preparo
- `POST /api/pedidos/{id}/entregar` - Entregar pedido

**Eventos Publicados:**
- `PedidoCriadoEvent`
- `StatusPedidoAlteradoEvent`

**Eventos Consumidos:**
- `PagamentoConfirmadoEvent`
- `PagamentoFalhouEvent`

**Port:** 5001

---

### 2. **ProdutoService (Product Service)** ⏳ PENDENTE

**Banco de Dados:** SQL Server

**Responsabilidades:**
- Gerenciamento do catálogo de produtos
- Categorias de produtos
- Precificação
- Disponibilidade

**Endpoints Planejados:**
- `GET /api/produtos` - Listar produtos
- `GET /api/produtos/{id}` - Obter produto
- `GET /api/produtos/categoria/{categoria}` - Filtrar por categoria
- `POST /api/produtos` - Criar produto
- `PUT /api/produtos/{id}` - Atualizar produto
- `DELETE /api/produtos/{id}` - Deletar produto

**Eventos Publicados:**
- `ProdutoAtualizadoEvent`
- `ProdutoCriadoEvent`
- `ProdutoDeletadoEvent`

**Port:** 5002

---

### 3. **PagamentoService (Payment Service)** ⏳ PENDENTE

**Banco de Dados:** SQL Server

**Responsabilidades:**
- Gerenciamento de clientes
- Processamento de pagamentos
- Integração com Mercado Pago
- Webhooks de pagamento
- Histórico de transações

**Endpoints Planejados:**
- `POST /api/pagamentos/gerar-qrcode` - Gerar QR Code
- `GET /api/pagamentos/{id}` - Status do pagamento
- `POST /api/webhooks/mercadopago` - Webhook do Mercado Pago
- `POST /api/clientes` - Registrar cliente
- `GET /api/clientes/{cpf}` - Buscar cliente por CPF

**Eventos Publicados:**
- `PagamentoConfirmadoEvent`
- `PagamentoFalhouEvent`
- `ClienteRegistradoEvent`

**Eventos Consumidos:**
- `PedidoCriadoEvent` (criar registro de pagamento)

**Port:** 5003

---

## 🔄 Comunicação entre Serviços

### **Síncrona (REST):**
Através do API Gateway para chamadas de cliente → serviço

### **Assíncrona (RabbitMQ):**
Comunicação entre serviços via eventos

**Exemplo de Fluxo:**
```
1. Cliente cria pedido
   → PedidoService publica PedidoCriadoEvent

2. PagamentoService consome PedidoCriadoEvent
   → Cria registro de pagamento
   → Gera QR Code

3. Webhook do Mercado Pago chega
   → PagamentoService publica PagamentoConfirmadoEvent

4. PedidoService consome PagamentoConfirmadoEvent
   → Atualiza status do pedido para "Recebido"
   → Pronto para preparo
```

---

## 🗂️ Estrutura de Diretórios

```
Tech-Challenge-Hexagonal/
├── Servicos/
│   ├── PedidoService/          ✅ Implementado
│   │   ├── Api/
│   │   ├── Core/
│   │   └── Infrastructure/
│   ├── ProdutoService/         ⏳ Pendente
│   │   ├── Api/
│   │   ├── Core/
│   │   └── Infrastructure/
│   └── PagamentoService/       ⏳ Pendente
│       ├── Api/
│       ├── Core/
│       └── Infrastructure/
├── Compartilhado/              ✅ Implementado
│   └── Compartilhado/
│       ├── Events/
│       └── Enums/
├── ApiGateway/                 ⏳ Pendente
│   └── ApiGateway/
├── k8s-microservices/          ⏳ Pendente
├── TechChallenge.Microservices.sln
├── MIGRATION_PLAN.md
├── GUIA_CONTINUACAO.md
└── README_MICROSERVICES.md
```

---

## 🚀 Como Rodar

### **Pré-requisitos:**
- .NET 8.0 SDK
- Docker & Docker Compose
- MongoDB (local ou container)
- RabbitMQ (local ou container)
- SQL Server (para futuros serviços)

### **1. Rodar Dependências (MongoDB + RabbitMQ):**

```bash
# MongoDB
docker run -d -p 27017:27017 --name mongodb mongo:7.0

# RabbitMQ
docker run -d -p 5672:5672 -p 15672:15672 --name rabbitmq rabbitmq:3.12-management
```

### **2. Rodar PedidoService:**

```bash
cd Servicos/PedidoService/Api
dotnet run
```

Acesse: `http://localhost:5001/swagger`

### **3. Testar Criar Pedido:**

```bash
curl -X POST http://localhost:5001/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "cliente": {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "nome": "João Silva",
      "cpf": "12345678900"
    },
    "itens": [
      {
        "produto": {
          "id": "660e8400-e29b-41d4-a716-446655440000",
          "nome": "Hambúrguer Clássico",
          "preco": 25.00,
          "categoria": "Lanche"
        },
        "quantidade": 2,
        "observacao": "Sem cebola"
      }
    ]
  }'
```

### **4. Verificar RabbitMQ:**

Acesse: `http://localhost:15672` (guest/guest)

Você verá os eventos sendo publicados nas exchanges.

---

## 🐳 Docker Compose (Futuro)

```bash
# Quando todos os serviços estiverem prontos
docker-compose -f docker-compose.microservices.yml up -d
```

Isso subirá:
- MongoDB
- SQL Server
- RabbitMQ
- PedidoService
- ProdutoService
- PagamentoService
- API Gateway

---

## ☸️ Deploy Kubernetes (Futuro)

```bash
# Criar namespace
kubectl create namespace tech-challenge-microservices

# Aplicar manifestos
kubectl apply -f k8s-microservices/ -n tech-challenge-microservices

# Verificar pods
kubectl get pods -n tech-challenge-microservices
```

---

## 📊 Status do Projeto

| Componente | Status | Progresso |
|------------|--------|-----------|
| **PedidoService** | ✅ Completo | 100% |
| **ProdutoService** | ⏳ Pendente | 0% |
| **PagamentoService** | ⏳ Pendente | 0% |
| **API Gateway** | ⏳ Pendente | 0% |
| **Docker Compose** | ⏳ Pendente | 0% |
| **Kubernetes** | ⏳ Pendente | 0% |
| **Testes** | ⏳ Pendente | 0% |

**Progresso Geral:** ~25% (1 de 4 serviços principais)

---

## 📚 Documentação

- [MIGRATION_PLAN.md](MIGRATION_PLAN.md) - Plano completo de migração
- [GUIA_CONTINUACAO.md](GUIA_CONTINUACAO.md) - Guia detalhado dos próximos passos

---

## 🛠️ Tecnologias Utilizadas

| Categoria | Tecnologia | Versão |
|-----------|------------|--------|
| Framework | ASP.NET Core | 8.0 |
| Linguagem | C# | 12.0 |
| NoSQL Database | MongoDB | 7.0 |
| SQL Database | SQL Server | 2022 |
| Message Broker | RabbitMQ | 3.12 |
| Messaging Library | MassTransit | 8.2.0 |
| API Gateway | YARP | 2.1.0 |
| Container | Docker | Latest |
| Orchestration | Kubernetes | 1.x |
| Payment Gateway | Mercado Pago API | v1 |

---

## 🧪 Testes e Cobertura de Código

### Cobertura Atingida: **90.4%** na Camada Core ✅

#### Resumo dos Testes

| Microserviço       | Testes Unitários | Testes BDD | Total | Cobertura Core |
|--------------------|------------------|------------|-------|----------------|
| PagamentoService   | 65               | 20         | 85    | ~95%           |
| PedidoService      | 33               | 0          | 33    | ~96%           |
| ProdutoService     | 38               | 0          | 38    | ~99%           |
| **TOTAL**          | **136**          | **20**     | **156**| **90.4%**     |

#### Tecnologias de Teste

- **xUnit** - Framework de testes unitários
- **Moq** - Biblioteca para mocking de dependências
- **FluentAssertions** - Assertions fluentes e legíveis
- **Reqnroll** - Framework BDD (Behavior-Driven Development)
- **Coverlet** - Ferramenta de cobertura de código
- **ReportGenerator** - Relatórios visuais de cobertura

#### Executar Testes Rapidamente

**Windows (PowerShell):**
```powershell
.\run-tests-with-coverage.ps1
```

**Linux/Mac (Bash):**
```bash
./run-tests-with-coverage.sh
```

**Manualmente:**
```bash
dotnet test
```

#### Documentação Completa

👉 **Consulte:**
- [README-TESTES.md](README-TESTES.md) - Guia rápido de testes
- [TESTES-E-COBERTURA.md](TESTES-E-COBERTURA.md) - Documentação completa

---

## 🎯 Próximos Passos

1. ✅ ~~Implementar PedidoService~~
2. ✅ ~~Implementar ProdutoService~~
3. ✅ ~~Implementar PagamentoService~~
4. ✅ ~~Criar API Gateway com YARP~~
5. ✅ ~~Configurar Docker Compose~~
6. ✅ ~~Criar Dockerfiles~~
7. ⏳ Preparar manifestos Kubernetes
8. ✅ ~~Implementar testes (156 testes - 90.4% cobertura)~~
9. ⏳ Adicionar observabilidade (logging, metrics, tracing)
10. ⏳ Migração de dados

Consulte [GUIA_CONTINUACAO.md](GUIA_CONTINUACAO.md) para instruções detalhadas.

---

## 👥 Contribuindo

Para continuar o desenvolvimento, siga o [GUIA_CONTINUACAO.md](GUIA_CONTINUACAO.md).

---

## 📝 Notas

- **Denormalização:** PedidoService armazena snapshots de Cliente e Produto para evitar dependências síncronas
- **Consistência Eventual:** A arquitetura adota consistência eventual via eventos
- **Resiliência:** Implementar retry policies e circuit breakers para comunicação entre serviços
- **Segurança:** Adicionar autenticação/autorização no API Gateway em produção

---

**Última Atualização:** 2026-01-18
**Versão:** 1.0.0 (Todos os microserviços implementados com testes)
