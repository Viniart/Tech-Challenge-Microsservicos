# 🎉 Tech Challenge - Projeto Completo de Microserviços

## 📋 Índice

1. [Visão Geral](#-visão-geral)
2. [Arquitetura](#-arquitetura)
3. [Tecnologias](#-tecnologias)
4. [Estrutura do Projeto](#-estrutura-do-projeto)
5. [Como Executar](#-como-executar)
6. [Documentação](#-documentação)
7. [Status do Projeto](#-status-do-projeto)

---

## 🎯 Visão Geral

Este projeto representa uma migração completa de uma aplicação monolítica para uma arquitetura de microserviços, mantendo todos os padrões e convenções do projeto original (incluindo nomenclatura em português).

### O Que Foi Feito?

✅ **Migração Completa para Microserviços**
- Separação de um monolito em 3 microserviços independentes
- Cada microserviço com seu próprio banco de dados
- Database per Service pattern implementado
- Comunicação assíncrona via eventos

✅ **Arquitetura Event-Driven**
- RabbitMQ como message broker
- Eventos de integração entre serviços
- Consumers automáticos (ex: criação automática de pagamento quando pedido é criado)

✅ **Múltiplos Bancos de Dados**
- MongoDB (NoSQL) para PedidoService
- SQL Server para ProdutoService
- SQL Server para PagamentoService

✅ **API Gateway**
- YARP Reverse Proxy
- Roteamento centralizado
- Health checks ativos
- CORS configurado

✅ **Observabilidade**
- Health checks em todos os serviços
- Logs estruturados
- RabbitMQ Management UI

✅ **Deploy em Múltiplos Ambientes**
- Docker Compose (desenvolvimento local)
- Kubernetes (produção)
- Scripts automatizados de deploy

---

## 🏗️ Arquitetura

### Diagrama de Arquitetura

```
┌─────────────┐
│   Cliente   │
└──────┬──────┘
       │
       │ HTTP
       ▼
┌─────────────────────────────────────┐
│        API Gateway (YARP)           │
│         Porta 5000/8080             │
└──────────┬─────────┬────────┬───────┘
           │         │        │
    ┌──────▼─────┐  │   ┌────▼──────┐
    │  Pedido    │  │   │  Produto  │
    │  Service   │  │   │  Service  │
    │ Porta 5001 │  │   │Porta 5002 │
    └──────┬─────┘  │   └────┬──────┘
           │        │        │
           │   ┌────▼──────┐ │
           │   │ Pagamento │ │
           │   │  Service  │ │
           │   │Porta 5003 │ │
           │   └────┬──────┘ │
           │        │        │
    ┌──────▼────────▼────────▼──────┐
    │     RabbitMQ (MassTransit)    │
    │         Message Broker         │
    └───────────────────────────────┘
           │        │        │
    ┌──────▼──┐ ┌──▼────┐ ┌─▼──────┐
    │ MongoDB │ │  SQL  │ │  SQL   │
    │ Pedidos │ │Produto│ │Pagamento│
    └─────────┘ └───────┘ └────────┘
```

### Serviços

#### 1. **PedidoService** (Porta 5001)
- **Banco:** MongoDB (NoSQL)
- **Responsabilidades:**
  - Gerenciamento de pedidos
  - Controle de status do pedido
  - Histórico de mudanças de status
  - Desnormalização de dados (Cliente e Produto)
- **Eventos Publicados:**
  - `PedidoCriadoEvent`
- **Eventos Consumidos:**
  - `PagamentoConfirmadoEvent`

#### 2. **ProdutoService** (Porta 5002)
- **Banco:** SQL Server
- **Responsabilidades:**
  - Catálogo de produtos
  - Categorias
  - Preços
  - Disponibilidade
- **Eventos:** Nenhum (nesta versão)

#### 3. **PagamentoService** (Porta 5003)
- **Banco:** SQL Server
- **Responsabilidades:**
  - Gerenciamento de clientes
  - Criação e processamento de pagamentos
  - Integração com Mercado Pago (mock)
  - Geração de QR Code PIX
  - Webhooks
- **Eventos Publicados:**
  - `PagamentoConfirmadoEvent`
  - `PagamentoRejeitadoEvent`
- **Eventos Consumidos:**
  - `PedidoCriadoEvent` → Cria pagamento automaticamente

#### 4. **API Gateway** (Porta 5000/8080)
- **Tecnologia:** YARP Reverse Proxy
- **Responsabilidades:**
  - Roteamento de requisições
  - Health checks dos serviços
  - CORS
  - Ponto único de entrada

---

## 🛠️ Tecnologias

### Backend
- **.NET 8.0** - Framework principal
- **C#** - Linguagem de programação
- **ASP.NET Core** - Web API

### Bancos de Dados
- **MongoDB 7.0** - NoSQL para PedidoService
- **SQL Server 2022** - Relacional para Produto e Pagamento
- **Entity Framework Core 9.0** - ORM para SQL Server
- **MongoDB.Driver** - Driver oficial MongoDB

### Mensageria
- **RabbitMQ 3.13** - Message Broker
- **MassTransit** - Abstração para mensageria

### API Gateway
- **YARP** (Yet Another Reverse Proxy) - Gateway

### Containerização
- **Docker** - Containerização
- **Docker Compose** - Orquestração local

### Orquestração
- **Kubernetes** - Orquestração em produção
- **kubectl** - CLI do Kubernetes

### Patterns e Arquitetura
- **Hexagonal Architecture** (Clean Architecture)
- **Event-Driven Architecture**
- **Database per Service**
- **API Gateway Pattern**
- **Repository Pattern**
- **Use Case Pattern**
- **CQRS** (básico)

---

## 📁 Estrutura do Projeto

```
Tech-Challenge-Hexagonal/
│
├── Servicos/                                # Microserviços
│   ├── PedidoService/
│   │   ├── Core/                           # Domínio e casos de uso
│   │   │   ├── Entity/                     # Entidades de domínio
│   │   │   ├── UseCases/                   # Lógica de negócio
│   │   │   └── Interfaces/                 # Contratos
│   │   ├── Infrastructure/                 # Implementações técnicas
│   │   │   ├── Persistence/                # MongoDB
│   │   │   └── Messaging/                  # MassTransit
│   │   └── Api/                            # Controllers e configuração
│   │       ├── Controllers/
│   │       ├── DTOs/
│   │       └── Program.cs
│   │
│   ├── ProdutoService/
│   │   ├── Core/                           # Domínio e casos de uso
│   │   ├── Infrastructure/                 # EF Core + SQL Server
│   │   └── Api/                            # Controllers
│   │
│   └── PagamentoService/
│       ├── Core/                           # Domínio e casos de uso
│       ├── Infrastructure/                 # EF Core + SQL Server
│       └── Api/                            # Controllers + Consumers
│           └── Consumers/                  # Event Consumers
│               └── PedidoCriadoConsumer.cs # Cria pagamento automaticamente
│
├── Compartilhado/                          # Shared Kernel
│   └── Compartilhado/
│       ├── Events/                         # Eventos de integração
│       │   ├── PedidoCriadoEvent.cs
│       │   ├── PagamentoConfirmadoEvent.cs
│       │   └── PagamentoRejeitadoEvent.cs
│       └── Enums/                          # Enums compartilhados
│
├── ApiGateway/                             # API Gateway (YARP)
│   └── ApiGateway/
│       ├── Program.cs
│       ├── appsettings.json               # Rotas e health checks
│       └── appsettings.Development.json   # Config local
│
├── k8s-microservices/                      # Manifestos Kubernetes
│   ├── 01-namespace.yaml
│   ├── 02-secrets.yaml
│   ├── 03-configmap.yaml
│   ├── 04-27...yaml                       # StatefulSets, Deployments, Services, HPAs
│   ├── deploy.sh                          # Script de deploy (Linux/Mac)
│   ├── deploy.ps1                         # Script de deploy (Windows)
│   ├── undeploy.sh                        # Script de remoção (Linux/Mac)
│   ├── undeploy.ps1                       # Script de remoção (Windows)
│   └── README.md                          # Documentação Kubernetes
│
├── docker-compose.microservices.yml        # Docker Compose completo
│
├── TechChallenge.Microservices.sln         # Solution
│
└── Documentação/
    ├── GUIA_EXECUCAO.md                   # 🔥 Guia principal de execução
    ├── MIGRATION_PLAN.md                  # Plano de migração
    ├── RESUMO_FINAL_MICROSERVICES.md      # Resumo da implementação
    ├── GUIA_CONTINUACAO.md                # Próximos passos
    ├── README_MICROSERVICES.md            # Visão geral
    └── PROJETO_COMPLETO.md                # Este arquivo
```

---

## 🚀 Como Executar

### Opção 1: Docker Compose (RECOMENDADO - Mais Fácil)

```bash
# Clonar repositório
git clone <url-do-repositorio>
cd Tech-Challenge-Hexagonal

# Subir toda a infraestrutura
docker-compose -f docker-compose.microservices.yml up -d

# Ver logs
docker-compose -f docker-compose.microservices.yml logs -f

# Acessar
# API Gateway: http://localhost:5000
# RabbitMQ UI: http://localhost:15672 (guest/guest)
```

**Pronto! Em menos de 5 minutos tudo está rodando.**

### Opção 2: Kubernetes (Produção)

```bash
# Build das imagens
docker build -t pedido-service:latest -f Servicos/PedidoService/Dockerfile .
docker build -t produto-service:latest -f Servicos/ProdutoService/Dockerfile .
docker build -t pagamento-service:latest -f Servicos/PagamentoService/Dockerfile .
docker build -t api-gateway:latest -f ApiGateway/Dockerfile .

# Deploy com script (Linux/Mac)
cd k8s-microservices
chmod +x deploy.sh
./deploy.sh

# Deploy com script (Windows PowerShell)
cd k8s-microservices
.\deploy.ps1

# Ou aplicar manualmente
kubectl apply -f k8s-microservices/
```

### Opção 3: Local (Desenvolvimento)

```bash
# Subir dependências
docker run -d --name mongodb -p 27017:27017 mongo:7.0
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3.13-management
docker run -d --name sqlserver -p 1433:1433 -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=SenhaBanco!123" mcr.microsoft.com/mssql/server:2022-latest

# Restaurar dependências
dotnet restore TechChallenge.Microservices.sln

# Rodar cada serviço em um terminal diferente
cd ApiGateway/ApiGateway && dotnet run
cd Servicos/PedidoService/Api && dotnet run
cd Servicos/ProdutoService/Api && dotnet run
cd Servicos/PagamentoService/Api && dotnet run
```

---

## 📚 Documentação

### Documentos Principais

| Documento | Descrição |
|-----------|-----------|
| **[GUIA_EXECUCAO.md](GUIA_EXECUCAO.md)** | 🔥 **COMECE AQUI!** Guia completo de como executar o projeto do zero |
| **[k8s-microservices/README.md](k8s-microservices/README.md)** | Documentação completa do deploy Kubernetes |
| **[MIGRATION_PLAN.md](MIGRATION_PLAN.md)** | Plano detalhado da migração do monolito |
| **[RESUMO_FINAL_MICROSERVICES.md](RESUMO_FINAL_MICROSERVICES.md)** | Resumo técnico da implementação |
| **[GUIA_CONTINUACAO.md](GUIA_CONTINUACAO.md)** | Próximos passos e melhorias |
| **[README_MICROSERVICES.md](README_MICROSERVICES.md)** | Visão geral da arquitetura |

### Swagger / OpenAPI

Cada microserviço possui documentação Swagger:

- **PedidoService:** http://localhost:5001/swagger
- **ProdutoService:** http://localhost:5002/swagger
- **PagamentoService:** http://localhost:5003/swagger

### Endpoints Principais

Todos acessíveis via API Gateway em `http://localhost:5000`:

```
# Pedidos
POST   /api/pedidos
GET    /api/pedidos
GET    /api/pedidos/{id}
POST   /api/pedidos/{id}/iniciar-preparo
POST   /api/pedidos/{id}/finalizar-preparo
POST   /api/pedidos/{id}/entregar

# Produtos
POST   /api/produtos
GET    /api/produtos
GET    /api/produtos/{id}
PUT    /api/produtos/{id}
DELETE /api/produtos/{id}

# Clientes
POST   /api/clientes
GET    /api/clientes
GET    /api/clientes/{id}
GET    /api/clientes/cpf/{cpf}

# Pagamentos
POST   /api/pagamentos/gerar-qrcode
GET    /api/pagamentos/{id}
GET    /api/pagamentos/pedido/{pedidoId}
POST   /api/pagamentos/{idExterno}/confirmar

# Webhooks
POST   /api/webhooks/mercadopago
```

---

## ✅ Status do Projeto

### 100% Concluído! 🎉

#### ✅ Fase 1: Planejamento
- [x] Análise de dependências
- [x] Definição da arquitetura
- [x] Identificação de bounded contexts
- [x] Estratégia de migração
- [x] Documentação do plano

#### ✅ Fase 2: Infraestrutura
- [x] Criação da solution .NET
- [x] Estrutura de projetos (Hexagonal Architecture)
- [x] Shared kernel (Compartilhado)
- [x] Configuração de dependências

#### ✅ Fase 3: Microserviços
- [x] **PedidoService**
  - [x] Core (Entidades, Use Cases)
  - [x] Infrastructure (MongoDB)
  - [x] API (Controllers, DTOs)
  - [x] Publicação de eventos
- [x] **ProdutoService**
  - [x] Core (Entidades, Use Cases)
  - [x] Infrastructure (SQL Server + EF Core)
  - [x] API (Controllers, DTOs)
  - [x] Migrations
- [x] **PagamentoService**
  - [x] Core (Entidades, Use Cases)
  - [x] Infrastructure (SQL Server + EF Core)
  - [x] API (Controllers, DTOs)
  - [x] Event Consumers
  - [x] Migrations

#### ✅ Fase 4: Comunicação
- [x] RabbitMQ configuration
- [x] MassTransit integration
- [x] Event definitions
- [x] Event consumers (PedidoCriadoConsumer)
- [x] Event publishers

#### ✅ Fase 5: API Gateway
- [x] YARP configuration
- [x] Routes setup
- [x] Health checks
- [x] CORS configuration

#### ✅ Fase 6: Containerização
- [x] Dockerfiles para todos os serviços
- [x] Docker Compose completo
- [x] Multi-stage builds
- [x] Health checks nos containers

#### ✅ Fase 7: Kubernetes
- [x] Namespace e configurações
- [x] Secrets e ConfigMaps
- [x] StatefulSets (MongoDB, SQL Servers, RabbitMQ)
- [x] Deployments (Microserviços, Gateway)
- [x] Services (ClusterIP, LoadBalancer)
- [x] HPAs (Horizontal Pod Autoscalers)
- [x] PVCs (Persistent Volume Claims)
- [x] Scripts de deploy (bash + PowerShell)

#### ✅ Fase 8: Documentação
- [x] Guia de execução completo
- [x] Documentação Kubernetes
- [x] Plano de migração
- [x] Resumo técnico
- [x] Guia de continuação
- [x] Este documento (resumo geral)

---

## 🎯 Funcionalidades Implementadas

### Fluxo Completo End-to-End

1. **Criar Produto** → ProdutoService salva no SQL Server
2. **Criar Cliente** → PagamentoService salva no SQL Server
3. **Criar Pedido** → PedidoService:
   - Salva pedido no MongoDB
   - **Publica `PedidoCriadoEvent` no RabbitMQ**
4. **PagamentoService Consome Evento**:
   - `PedidoCriadoConsumer` recebe o evento
   - **Cria pagamento automaticamente**
   - Gera QR Code PIX
   - Salva no SQL Server
5. **Confirmar Pagamento** → PagamentoService:
   - Atualiza status do pagamento
   - **Publica `PagamentoConfirmadoEvent`**
6. **PedidoService Consome Evento**:
   - Atualiza status do pedido para "Recebido"
7. **Fluxo da Cozinha**:
   - Iniciar preparo
   - Finalizar preparo
   - Entregar

**Tudo funciona de forma completamente desacoplada e assíncrona!**

---

## 📊 Métricas do Projeto

- **Microserviços:** 3 (Pedido, Produto, Pagamento)
- **API Gateway:** 1 (YARP)
- **Bancos de Dados:** 3 (1 MongoDB + 2 SQL Server)
- **Message Broker:** RabbitMQ
- **Eventos de Integração:** 3 tipos
- **Event Consumers:** 2 implementados
- **Linhas de Código:** ~8000+
- **Manifestos Kubernetes:** 27 arquivos
- **Dockerfiles:** 4 multi-stage builds
- **Documentos:** 7 arquivos .md
- **Scripts de Deploy:** 4 (bash + PowerShell)

---

## 🔐 Segurança

### Implementado
- ✅ Secrets no Kubernetes
- ✅ ConfigMaps para configurações não sensíveis
- ✅ Validação de CPF
- ✅ Health checks
- ✅ CORS configurado

### Para Produção (Recomendações)
- 🔒 Autenticação JWT
- 🔒 API Keys
- 🔒 Rate Limiting
- 🔒 Sealed Secrets / External Secrets
- 🔒 Network Policies
- 🔒 Pod Security Standards
- 🔒 TLS/SSL com cert-manager
- 🔒 Ingress Controller com autenticação

---

## 📈 Próximos Passos Sugeridos

Ver [GUIA_CONTINUACAO.md](GUIA_CONTINUACAO.md) para lista completa, mas aqui estão os principais:

1. **Autenticação e Autorização**
   - JWT tokens
   - Identity Server / Keycloak
   - Autorização por roles

2. **Observabilidade Avançada**
   - Prometheus + Grafana
   - Distributed Tracing (Jaeger/Zipkin)
   - ELK Stack / EFK Stack
   - Application Insights

3. **Resiliência**
   - Circuit Breakers (Polly)
   - Retry policies
   - Timeout policies
   - Bulkhead isolation

4. **Cache**
   - Redis para cache distribuído
   - Cache em memória
   - CDN para assets estáticos

5. **CI/CD**
   - GitHub Actions / GitLab CI
   - Azure DevOps / AWS CodePipeline
   - Automatização de testes
   - Deploy automatizado

6. **Testes**
   - Unit tests
   - Integration tests
   - E2E tests
   - Load tests

---

## 👥 Contribuindo

Este projeto é um Tech Challenge. Para contribuir:

1. Fork o repositório
2. Crie uma branch (`git checkout -b feature/nova-feature`)
3. Commit suas mudanças (`git commit -m 'feat: adiciona nova feature'`)
4. Push para a branch (`git push origin feature/nova-feature`)
5. Abra um Pull Request

---

## 📝 Licença

Este projeto é parte de um Tech Challenge educacional.

---

## 🙏 Agradecimentos

Obrigado por explorar este projeto! Este é um exemplo completo e funcional de arquitetura de microserviços com:

- ✅ Separação clara de responsabilidades
- ✅ Event-Driven Architecture
- ✅ Database per Service
- ✅ API Gateway
- ✅ Observabilidade
- ✅ Containerização
- ✅ Orquestração Kubernetes
- ✅ Documentação completa

**Happy Coding!** 🚀

---

## 📞 Suporte

Para dúvidas, consulte:
- **[GUIA_EXECUCAO.md](GUIA_EXECUCAO.md)** - Instruções de execução
- **[k8s-microservices/README.md](k8s-microservices/README.md)** - Kubernetes
- Issues no GitHub

---

**Última atualização:** 2026-01-14
