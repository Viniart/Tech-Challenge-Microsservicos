# Tech Challenge - Arquitetura de Microserviços

Este projeto evoluiu de uma aplicação monolítica ASP.NET Core para uma **arquitetura completa de microserviços**, mantendo todos os padrões e boas práticas do projeto original.

## 🎯 O Que É Este Projeto?

Uma aplicação de gerenciamento de pedidos para restaurantes, implementada com:

- ✅ **3 Microserviços independentes** (Pedido, Produto, Pagamento)
- ✅ **Event-Driven Architecture** (RabbitMQ + MassTransit)
- ✅ **Database per Service** (MongoDB + 2x SQL Server)
- ✅ **API Gateway** (YARP)
- ✅ **Docker & Kubernetes** ready
- ✅ **Hexagonal Architecture** (Clean Architecture)
- ✅ **Observabilidade** completa (Health checks, Logs, Monitoring)

## 🚀 Início Rápido

**Quer rodar o projeto agora?** Execute em 2 minutos:

```bash
# Clonar repositório
git clone <url-do-repositorio>
cd Tech-Challenge-Hexagonal

# Subir tudo com Docker Compose
docker-compose -f docker-compose.microservices.yml up -d

# Acessar
# API Gateway: http://localhost:5000
# RabbitMQ: http://localhost:15672 (guest/guest)
```

**Pronto!** Todos os serviços estão rodando.

📖 **Para instruções detalhadas, leia:** [GUIA_EXECUCAO.md](GUIA_EXECUCAO.md)

---

## 🏗️ Arquitetura de Microserviços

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

### Diagramas Originais (Projeto Monolítico)

![Diagrama Kubernetes](Diagramas/Kubernetes-TechChallenge.drawio.png)
![Diagrama De Fluxo Geral](Diagramas/Fluxo_Geral.jpg)
![Diagrama De Fluxo](Diagramas/Diagrama_de_Fluxo.jpg)

---

## 📖 Documentação Completa

| Documento | Descrição |
|-----------|-----------|
| **[GUIA_EXECUCAO.md](GUIA_EXECUCAO.md)** | 🔥 **COMECE AQUI!** Guia completo com 3 formas de executar |
| **[PROJETO_COMPLETO.md](PROJETO_COMPLETO.md)** | 📋 Resumo completo do projeto (arquitetura, tecnologias, status) |
| **[k8s-microservices/README.md](k8s-microservices/README.md)** | ☸️ Documentação completa do Kubernetes |
| **[MIGRATION_PLAN.md](MIGRATION_PLAN.md)** | 📝 Plano detalhado da migração |
| **[RESUMO_FINAL_MICROSERVICES.md](RESUMO_FINAL_MICROSERVICES.md)** | ✅ Resumo técnico da implementação |

---

## 🛠️ Tecnologias

- **.NET 8.0** - Framework
- **MongoDB 7.0** - NoSQL (PedidoService)
- **SQL Server 2022** - Relacional (Produto e Pagamento)
- **RabbitMQ 3.13** - Message Broker
- **MassTransit** - Event-driven
- **YARP** - API Gateway
- **Docker** - Containerização
- **Kubernetes** - Orquestração
- **Entity Framework Core 9.0** - ORM

---

## 🚀 Formas de Executar

### 1️⃣ Docker Compose (RECOMENDADO)

```bash
docker-compose -f docker-compose.microservices.yml up -d
# Acesse: http://localhost:5000
```

**Mais fácil!** Tudo sobe em minutos.

### 2️⃣ Kubernetes

```bash
# Build imagens
docker build -t pedido-service:latest -f Servicos/PedidoService/Dockerfile .
docker build -t produto-service:latest -f Servicos/ProdutoService/Dockerfile .
docker build -t pagamento-service:latest -f Servicos/PagamentoService/Dockerfile .
docker build -t api-gateway:latest -f ApiGateway/Dockerfile .

# Deploy (script automático)
cd k8s-microservices
./deploy.sh          # Linux/Mac
.\deploy.ps1         # Windows
```

### 3️⃣ Local (Desenvolvimento)

```bash
# Subir dependências
docker run -d --name mongodb -p 27017:27017 mongo:7.0
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3.13-management
docker run -d --name sqlserver -p 1433:1433 -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=SenhaBanco!123" mcr.microsoft.com/mssql/server:2022-latest

# Rodar serviços (4 terminais)
cd ApiGateway/ApiGateway && dotnet run
cd Servicos/PedidoService/Api && dotnet run
cd Servicos/ProdutoService/Api && dotnet run
cd Servicos/PagamentoService/Api && dotnet run
```

📖 **Instruções detalhadas:** [GUIA_EXECUCAO.md](GUIA_EXECUCAO.md)

---

## 🧪 Testando

### Via API Gateway

```bash
# Criar produto
curl -X POST http://localhost:5000/api/produtos \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "X-Burger",
    "descricao": "Hambúrguer artesanal",
    "preco": 25.90,
    "categoria": 1,
    "imagemUrl": "https://example.com/xburger.jpg"
  }'

# Criar cliente
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva",
    "email": "joao@example.com",
    "cpf": "12345678900"
  }'

# Criar pedido (cria pagamento automaticamente via evento!)
curl -X POST http://localhost:5000/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "cliente": { "id": "GUID-DO-CLIENTE", "nome": "João Silva", "cpf": "12345678900" },
    "itens": [{
      "produto": { "id": "GUID-DO-PRODUTO", "nome": "X-Burger", "preco": 25.90, "categoria": "Lanche" },
      "quantidade": 2,
      "observacao": "Sem cebola"
    }]
  }'
```

**Swagger disponível em:**
- http://localhost:5001/swagger (PedidoService)
- http://localhost:5002/swagger (ProdutoService)
- http://localhost:5003/swagger (PagamentoService)

---

## 📊 Funcionalidades

### ✅ Fluxo End-to-End Completo

1. **Criar Produto** → Salvo no SQL Server
2. **Criar Cliente** → Salvo no SQL Server
3. **Criar Pedido** → Salvo no MongoDB + **Publica evento `PedidoCriadoEvent`**
4. **PagamentoService consome evento** → **Cria pagamento automaticamente**
5. **Confirmar Pagamento** → **Publica evento `PagamentoConfirmadoEvent`**
6. **PedidoService consome evento** → Atualiza status para "Recebido"
7. **Fluxo da Cozinha** → Iniciar preparo → Finalizar → Entregar

**Tudo 100% desacoplado e event-driven!**

---

## 📁 Estrutura do Projeto

```
Tech-Challenge-Hexagonal/
├── Servicos/                    # Microserviços
│   ├── PedidoService/          # MongoDB + Event Publisher
│   ├── ProdutoService/         # SQL Server
│   └── PagamentoService/       # SQL Server + Event Consumer
├── Compartilhado/              # Shared Kernel (Events, Enums)
├── ApiGateway/                 # YARP Reverse Proxy
├── k8s-microservices/          # Manifestos Kubernetes
│   ├── deploy.sh / deploy.ps1  # Scripts de deploy
│   └── *.yaml                  # 27 manifestos
├── docker-compose.microservices.yml
└── Documentação/
    ├── GUIA_EXECUCAO.md        # ⭐ Comece aqui
    ├── PROJETO_COMPLETO.md
    └── ...
```

---

## 🎯 Status

**✅ 100% COMPLETO**

- ✅ 3 Microserviços implementados
- ✅ Event-Driven Architecture
- ✅ API Gateway configurado
- ✅ Docker Compose pronto
- ✅ Kubernetes manifestos completos
- ✅ Scripts de deploy
- ✅ Documentação completa

---

## 🔗 Links Úteis

- **API Gateway:** http://localhost:5000
- **RabbitMQ Management:** http://localhost:15672 (guest/guest)
- **Swagger:** http://localhost:5001/swagger (e portas 5002, 5003)

---

## 📝 Projeto Original (Monolito)

O projeto monolítico original está preservado no diretório `k8s/`:

```bash
# Deploy do monolito original
kubectl apply -f k8s/
```

Ver documentação em: [k8s/README.md](k8s/README.md)

---

## 🙏 Contribuindo

1. Fork o repositório
2. Crie uma branch (`git checkout -b feature/nova-feature`)
3. Commit suas mudanças (`git commit -m 'feat: adiciona nova feature'`)
4. Push para a branch (`git push origin feature/nova-feature`)
5. Abra um Pull Request

---

## 📄 Licença

Este projeto é parte de um Tech Challenge educacional.

---

**Happy Coding!** 🚀

Para mais detalhes, consulte: [PROJETO_COMPLETO.md](PROJETO_COMPLETO.md)
