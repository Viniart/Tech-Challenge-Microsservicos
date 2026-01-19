# Guia de Execução

Este guia mostra como executar o projeto de 3 formas diferentes.

## Pré-requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (apenas para execução local)
- kubectl (apenas para Kubernetes)

---

## Opção 1: Docker Compose (Recomendado)

```bash
cd "Versao Microservicos"

# Subir todos os serviços
docker-compose -f docker-compose.microservices.yml up -d

# Ver logs
docker-compose -f docker-compose.microservices.yml logs -f

# Parar serviços
docker-compose -f docker-compose.microservices.yml down
```

### Serviços Disponíveis

| Serviço | URL |
|---------|-----|
| API Gateway | http://localhost:5000 |
| PedidoService Swagger | http://localhost:5001/swagger |
| ProdutoService Swagger | http://localhost:5002/swagger |
| PagamentoService Swagger | http://localhost:5003/swagger |
| RabbitMQ Management | http://localhost:15672 (guest/guest) |

---

## Opção 2: Execução Local

### 1. Subir infraestrutura

```bash
docker run -d --name mongodb -p 27017:27017 mongo:7.0
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3.13-management
docker run -d --name sqlserver -p 1433:1433 \
  -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=SenhaBanco!123" \
  mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Executar serviços (4 terminais)

```bash
# Terminal 1 - API Gateway
cd "Versao Microservicos/ApiGateway/ApiGateway"
dotnet run

# Terminal 2 - Pedido Service
cd "Versao Microservicos/Servicos/PedidoService/Api"
dotnet run

# Terminal 3 - Produto Service
cd "Versao Microservicos/Servicos/ProdutoService/Api"
dotnet run

# Terminal 4 - Pagamento Service
cd "Versao Microservicos/Servicos/PagamentoService/Api"
dotnet run
```

---

## Opção 3: Kubernetes

### 1. Build das imagens

```bash
cd "Versao Microservicos"

docker build -t pedido-service:latest -f Servicos/PedidoService/Dockerfile .
docker build -t produto-service:latest -f Servicos/ProdutoService/Dockerfile .
docker build -t pagamento-service:latest -f Servicos/PagamentoService/Dockerfile .
docker build -t api-gateway:latest -f ApiGateway/Dockerfile .
```

### 2. Deploy

```bash
cd k8s-microservices

# Linux/Mac
./deploy.sh

# Windows
.\deploy.ps1
```

### 3. Acessar

```bash
# Verificar pods
kubectl get pods -n techchallenge

# Port-forward para API Gateway
kubectl port-forward svc/api-gateway 5000:80 -n techchallenge
```

---

## Testando a Aplicação

### Criar Produto

```bash
curl -X POST http://localhost:5000/api/produtos \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "X-Burger",
    "descricao": "Hambúrguer artesanal",
    "preco": 25.90,
    "categoria": 1,
    "imagemUrl": "https://example.com/xburger.jpg"
  }'
```

### Criar Cliente

```bash
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva",
    "email": "joao@example.com",
    "cpf": "12345678900"
  }'
```

### Criar Pedido

```bash
curl -X POST http://localhost:5000/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "cliente": {
      "id": "<GUID-DO-CLIENTE>",
      "nome": "João Silva",
      "cpf": "12345678900"
    },
    "itens": [{
      "produto": {
        "id": "<GUID-DO-PRODUTO>",
        "nome": "X-Burger",
        "preco": 25.90,
        "categoria": "Lanche"
      },
      "quantidade": 2
    }]
  }'
```

O pedido criará automaticamente um pagamento via evento RabbitMQ.

---

## Troubleshooting

### Container não inicia

```bash
# Ver logs do container
docker logs <container-name>

# Verificar se portas estão em uso
netstat -an | grep <porta>
```

### Erro de conexão com banco

Aguarde alguns segundos para os bancos de dados iniciarem completamente.

### Erro de conexão RabbitMQ

Verifique se o container está saudável:

```bash
docker ps | grep rabbitmq
```
