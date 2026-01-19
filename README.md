# Tech Challenge - Sistema de Pedidos

Sistema de gerenciamento de pedidos para restaurantes com duas implementações:

- **Versao Monolito/** - Arquitetura monolítica original
- **Versao Microservicos/** - Arquitetura de microserviços

## Estrutura do Repositório

```
Tech-Challenge-Microservicos/
├── Versao Monolito/           # Aplicação monolítica
│   ├── Api/                   # API REST
│   ├── Core/                  # Lógica de negócio
│   ├── Infrastructure/        # Persistência
│   └── k8s/                   # Kubernetes manifests
│
├── Versao Microservicos/      # Arquitetura de microserviços
│   ├── Servicos/
│   │   ├── PedidoService/     # MongoDB
│   │   ├── ProdutoService/    # SQL Server
│   │   └── PagamentoService/  # SQL Server
│   ├── ApiGateway/            # YARP Reverse Proxy
│   ├── Compartilhado/         # Shared Kernel
│   └── k8s-microservices/     # Kubernetes manifests
│
└── Diagramas/                 # Documentação visual
```

## Tecnologias

| Componente | Monolito | Microserviços |
|------------|----------|---------------|
| Framework | .NET 8.0 | .NET 8.0 |
| Banco de Dados | SQL Server | MongoDB + SQL Server |
| Mensageria | - | RabbitMQ + MassTransit |
| API Gateway | - | YARP |
| Container | Docker | Docker |
| Orquestração | Kubernetes | Kubernetes |

## Execução Rápida

### Microserviços (Docker Compose)

```bash
cd "Versao Microservicos"
docker-compose -f docker-compose.microservices.yml up -d
```

Acesse: http://localhost:5000

### Monolito (Docker Compose)

```bash
cd "Versao Monolito"
docker-compose up -d
```

Acesse: http://localhost:5000

## Documentação

| Documento | Descrição |
|-----------|-----------|
| [GUIA_EXECUCAO.md](GUIA_EXECUCAO.md) | Instruções detalhadas de execução |
| [TESTES-E-COBERTURA.md](TESTES-E-COBERTURA.md) | Cobertura de testes |
| [Versao Microservicos/SETUP_CI_CD.md](Versao%20Microservicos/SETUP_CI_CD.md) | Configuração CI/CD |
| [Versao Microservicos/k8s-microservices/README.md](Versao%20Microservicos/k8s-microservices/README.md) | Deploy Kubernetes |

## Arquitetura de Microserviços

```
                    ┌─────────────────┐
                    │   API Gateway   │
                    │   (YARP:5000)   │
                    └────────┬────────┘
                             │
         ┌───────────────────┼───────────────────┐
         │                   │                   │
         v                   v                   v
   ┌───────────┐       ┌───────────┐       ┌───────────┐
   │  Pedido   │       │  Produto  │       │ Pagamento │
   │  :5001    │       │  :5002    │       │  :5003    │
   └─────┬─────┘       └─────┬─────┘       └─────┬─────┘
         │                   │                   │
         v                   v                   v
   ┌───────────┐       ┌───────────┐       ┌───────────┐
   │  MongoDB  │       │ SQL Server│       │ SQL Server│
   └───────────┘       └───────────┘       └───────────┘
                             │
                    ┌────────┴────────┐
                    │    RabbitMQ     │
                    │  (MassTransit)  │
                    └─────────────────┘
```

## Testes

```bash
# Executar todos os testes com cobertura
./run-tests-with-coverage.sh    # Linux/Mac
.\run-tests-with-coverage.ps1   # Windows
```

Cobertura atual: **90%+** na camada Core

## Endpoints Principais

| Serviço | Endpoint | Descrição |
|---------|----------|-----------|
| Produtos | `POST /api/produtos` | Criar produto |
| Pedidos | `POST /api/pedidos` | Criar pedido |
| Pagamentos | `POST /api/pagamentos` | Criar pagamento |
| Clientes | `POST /api/clientes` | Registrar cliente |

Swagger disponível em cada serviço: `/swagger`
