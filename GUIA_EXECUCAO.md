# 🚀 Guia de Execução - Tech Challenge Microservices

## Guia Completo para Executar o Projeto do Zero

Este guia mostra como executar a aplicação de microserviços de 3 formas diferentes:
1. **Docker Compose** (Recomendado - Mais fácil)
2. **Localmente** (Para desenvolvimento)
3. **Kubernetes** (Para produção)

---

## 📋 Pré-requisitos

### **Opção 1: Docker Compose (Recomendado)**
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado
- Git para clonar o repositório
- **Apenas isso!** Docker Compose cuida do resto.

### **Opção 2: Execução Local**
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para MongoDB, RabbitMQ e SQL Server)
- Git

### **Opção 3: Kubernetes**
- Kubernetes cluster (Docker Desktop com Kubernetes habilitado, Minikube, ou cluster na nuvem)
- kubectl configurado
- Docker para build das imagens

---

## 🎯 Opção 1: Docker Compose (RECOMENDADO)

### **Passo 1: Clonar o Repositório**

```bash
git clone <url-do-repositorio>
cd Tech-Challenge-Hexagonal
```

### **Passo 2: Executar com Docker Compose**

```bash
# Subir todos os serviços
docker-compose -f docker-compose.microservices.yml up -d

# Ver logs
docker-compose -f docker-compose.microservices.yml logs -f

# Parar todos os serviços
docker-compose -f docker-compose.microservices.yml down

# Parar e remover volumes (apaga dados)
docker-compose -f docker-compose.microservices.yml down -v
```

### **Passo 3: Verificar Serviços**

Aguarde alguns segundos e verifique se todos os serviços estão rodando:

```bash
docker-compose -f docker-compose.microservices.yml ps
```

Você deve ver:
- ✅ mongodb (porta 27017)
- ✅ sqlserver (porta 1433)
- ✅ rabbitmq (portas 5672, 15672)
- ✅ pedido-service (porta 5001)
- ✅ produto-service (porta 5002)
- ✅ pagamento-service (porta 5003)
- ✅ api-gateway (porta 5000)

### **Passo 4: Acessar as Aplicações**

**API Gateway (Ponto de Entrada):**
```
http://localhost:5000
```

**Swagger de cada serviço:**
- PedidoService: http://localhost:5001/swagger
- ProdutoService: http://localhost:5002/swagger
- PagamentoService: http://localhost:5003/swagger

**RabbitMQ Management:**
```
http://localhost:15672
Usuário: guest
Senha: guest
```

### **Passo 5: Testar a Aplicação**

Veja a seção [Testando a Aplicação](#-testando-a-aplicação) abaixo.

---

## 💻 Opção 2: Execução Local (Desenvolvimento)

### **Passo 1: Clonar o Repositório**

```bash
git clone <url-do-repositorio>
cd Tech-Challenge-Hexagonal
```

### **Passo 2: Subir Dependências com Docker**

```bash
# MongoDB
docker run -d --name mongodb \
  -p 27017:27017 \
  -e MONGO_INITDB_ROOT_USERNAME=admin \
  -e MONGO_INITDB_ROOT_PASSWORD=admin123 \
  mongo:7.0

# RabbitMQ
docker run -d --name rabbitmq \
  -p 5672:5672 \
  -p 15672:15672 \
  rabbitmq:3.12-management

# SQL Server
docker run -d --name sqlserver \
  -e "ACCEPT_EULA=Y" \
  -e "SA_PASSWORD=SenhaBanco!123" \
  -p 1433:1433 \
  mcr.microsoft.com/mssql/server:2022-latest
```

**Verificar se estão rodando:**
```bash
docker ps
```

### **Passo 3: Restaurar Dependências**

```bash
cd Tech-Challenge-Hexagonal
dotnet restore TechChallenge.Microservices.sln
```

### **Passo 4: Executar os Serviços**

Abra **4 terminais diferentes**:

**Terminal 1 - API Gateway:**
```bash
cd ApiGateway/ApiGateway
dotnet run
# Aguarde mensagem: "Now listening on: http://localhost:5000"
```

**Terminal 2 - PedidoService:**
```bash
cd Servicos/PedidoService/Api
dotnet run
# Aguarde mensagem: "Now listening on: http://localhost:5001"
```

**Terminal 3 - ProdutoService:**
```bash
cd Servicos/ProdutoService/Api
dotnet run
# Aguarde mensagem: "Now listening on: http://localhost:5002"
```

**Terminal 4 - PagamentoService:**
```bash
cd Servicos/PagamentoService/Api
dotnet run
# Aguarde mensagem: "Now listening on: http://localhost:5003"
```

### **Passo 5: Verificar Health Checks**

```bash
# API Gateway
curl http://localhost:5000/health

# PedidoService
curl http://localhost:5001/healthz

# ProdutoService
curl http://localhost:5002/healthz

# PagamentoService
curl http://localhost:5003/healthz
```

Todos devem retornar: `Healthy`

### **Passo 6: Testar a Aplicação**

Veja a seção [Testando a Aplicação](#-testando-a-aplicação) abaixo.

---

## ☸️ Opção 3: Kubernetes (Produção)

### **Passo 1: Construir Imagens Docker**

```bash
cd Tech-Challenge-Hexagonal

# Build de todas as imagens
docker build -t pedido-service:latest -f Servicos/PedidoService/Dockerfile .
docker build -t produto-service:latest -f Servicos/ProdutoService/Dockerfile .
docker build -t pagamento-service:latest -f Servicos/PagamentoService/Dockerfile .
docker build -t api-gateway:latest -f ApiGateway/Dockerfile .
```

### **Passo 2: Carregar Imagens no Cluster (se usando Minikube)**

```bash
minikube image load pedido-service:latest
minikube image load produto-service:latest
minikube image load pagamento-service:latest
minikube image load api-gateway:latest
```

**Para Docker Desktop:** As imagens já estarão disponíveis automaticamente.

**Para Cloud (EKS/AKS/GKE):** Faça push para um registry (ECR, ACR, GCR):
```bash
# Exemplo com ECR
docker tag pedido-service:latest <account>.dkr.ecr.<region>.amazonaws.com/pedido-service:latest
docker push <account>.dkr.ecr.<region>.amazonaws.com/pedido-service:latest
```

### **Passo 3: Aplicar Manifestos Kubernetes**

```bash
cd k8s-microservices

# Aplicar todos os manifestos em ordem
kubectl apply -f 01-namespace.yaml
kubectl apply -f 02-secrets.yaml
kubectl apply -f 03-configmap.yaml

# Infraestrutura (bancos de dados e RabbitMQ)
kubectl apply -f 04-mongodb-storage.yaml
kubectl apply -f 05-mongodb-statefulset.yaml
kubectl apply -f 06-mongodb-service.yaml

kubectl apply -f 07-produto-sqlserver-storage.yaml
kubectl apply -f 08-produto-sqlserver-statefulset.yaml
kubectl apply -f 09-produto-sqlserver-service.yaml

kubectl apply -f 10-pagamento-sqlserver-storage.yaml
kubectl apply -f 11-pagamento-sqlserver-statefulset.yaml
kubectl apply -f 12-pagamento-sqlserver-service.yaml

kubectl apply -f 13-rabbitmq-storage.yaml
kubectl apply -f 14-rabbitmq-statefulset.yaml
kubectl apply -f 15-rabbitmq-service.yaml

# Aguardar bancos de dados estarem prontos
kubectl wait --for=condition=ready pod -l app=mongodb -n techchallenge --timeout=300s
kubectl wait --for=condition=ready pod -l app=produto-mssql -n techchallenge --timeout=300s
kubectl wait --for=condition=ready pod -l app=pagamento-mssql -n techchallenge --timeout=300s
kubectl wait --for=condition=ready pod -l app=rabbitmq -n techchallenge --timeout=300s

# Microserviços
kubectl apply -f 16-pedido-service-deployment.yaml
kubectl apply -f 17-pedido-service-service.yaml
kubectl apply -f 18-pedido-service-hpa.yaml

kubectl apply -f 19-produto-service-deployment.yaml
kubectl apply -f 20-produto-service-service.yaml
kubectl apply -f 21-produto-service-hpa.yaml

kubectl apply -f 22-pagamento-service-deployment.yaml
kubectl apply -f 23-pagamento-service-service.yaml
kubectl apply -f 24-pagamento-service-hpa.yaml

# API Gateway
kubectl apply -f 25-api-gateway-deployment.yaml
kubectl apply -f 26-api-gateway-service.yaml
kubectl apply -f 27-api-gateway-hpa.yaml
```

**Ou aplicar tudo de uma vez:**
```bash
kubectl apply -f k8s-microservices/
```

### **Passo 4: Verificar Status do Deploy**

```bash
# Ver todos os pods
kubectl get pods -n techchallenge

# Ver services
kubectl get svc -n techchallenge

# Ver HPAs (autoscalers)
kubectl get hpa -n techchallenge

# Ver logs de um serviço
kubectl logs -f deployment/pedido-service -n techchallenge
kubectl logs -f deployment/produto-service -n techchallenge
kubectl logs -f deployment/pagamento-service -n techchallenge
kubectl logs -f deployment/api-gateway -n techchallenge
```

### **Passo 5: Acessar a Aplicação**

**Minikube:**
```bash
# Obter URL do API Gateway
minikube service api-gateway -n techchallenge --url

# Ou criar túnel (em outro terminal)
minikube tunnel
# Depois acessar: http://localhost
```

**Docker Desktop:**
```bash
# O LoadBalancer ficará disponível em localhost
kubectl get svc api-gateway -n techchallenge
# Acessar em http://localhost
```

**Cloud (EKS, AKS, GKE):**
```bash
# Obter IP externo do LoadBalancer
kubectl get svc api-gateway -n techchallenge -w
# Aguardar EXTERNAL-IP ser provisionado
# Acessar em http://<EXTERNAL-IP>
```

### **Passo 6: Verificar Health Checks**

```bash
# Port-forward para acessar localmente (se não tiver LoadBalancer externo)
kubectl port-forward -n techchallenge svc/api-gateway 8080:80

# Em outro terminal
curl http://localhost:8080/health
curl http://localhost:8080/services/pedidos/health
curl http://localhost:8080/services/produtos/health
curl http://localhost:8080/services/pagamentos/health
```

### **Passo 7: Acessar RabbitMQ Management**

```bash
kubectl port-forward -n techchallenge svc/rabbitmq-service 15672:15672
# Acessar: http://localhost:15672
# Usuário: guest / Senha: guest
```

### **Comandos Úteis Kubernetes**

```bash
# Escalar manualmente
kubectl scale deployment pedido-service -n techchallenge --replicas=5

# Ver eventos
kubectl get events -n techchallenge --sort-by='.lastTimestamp'

# Descrever pod com problemas
kubectl describe pod <POD_NAME> -n techchallenge

# Executar comandos dentro de um pod
kubectl exec -it mongodb-0 -n techchallenge -- mongosh
kubectl exec -it produto-sqlserver-0 -n techchallenge -- /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "SenhaBanco!123" -N -C

# Deletar tudo
kubectl delete namespace techchallenge
```

**Para mais detalhes sobre Kubernetes, consulte:** [k8s-microservices/README.md](k8s-microservices/README.md)

---

## 🧪 Testando a Aplicação

### **1. Verificar Status do Gateway**

```bash
curl http://localhost:5000/
```

Retorno esperado:
```json
{
  "service": "Tech Challenge API Gateway",
  "version": "1.0.0",
  "timestamp": "2026-01-14T...",
  "services": {
    "pedidos": "http://localhost:5001",
    "produtos": "http://localhost:5002",
    "pagamentos": "http://localhost:5003"
  }
}
```

---

### **2. Criar um Produto**

```bash
curl -X POST http://localhost:5000/api/produtos \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "Hambúrguer Clássico",
    "descricao": "Hambúrguer artesanal com queijo cheddar e alface",
    "preco": 25.00,
    "categoria": 1,
    "imagemUrl": "https://example.com/burger.jpg"
  }'
```

**Retorno esperado:**
```json
{
  "id": "guid-do-produto",
  "nome": "Hambúrguer Clássico",
  "descricao": "Hambúrguer artesanal com queijo cheddar e alface",
  "preco": 25.00,
  "categoria": 1,
  "imagemUrl": "https://example.com/burger.jpg",
  "isAtivo": true,
  "dataCriacao": "2026-01-14T...",
  "dataAtualizacao": "2026-01-14T..."
}
```

**Copie o `id` do produto para usar no pedido!**

---

### **3. Criar um Cliente**

```bash
curl -X POST http://localhost:5000/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva",
    "email": "joao.silva@example.com",
    "cpf": "12345678900"
  }'
```

**Retorno esperado:**
```json
{
  "id": "guid-do-cliente",
  "nome": "João Silva",
  "email": "joao.silva@example.com",
  "cpf": "12345678900",
  "dataCadastro": "2026-01-14T..."
}
```

**Copie o `id` do cliente para usar no pedido!**

---

### **4. Criar um Pedido**

**IMPORTANTE:** Substitua os GUIDs pelos valores reais obtidos acima!

```bash
curl -X POST http://localhost:5000/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "cliente": {
      "id": "COLE-O-GUID-DO-CLIENTE-AQUI",
      "nome": "João Silva",
      "cpf": "12345678900"
    },
    "itens": [
      {
        "produto": {
          "id": "COLE-O-GUID-DO-PRODUTO-AQUI",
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

**Retorno esperado:**
```json
{
  "id": "guid-do-pedido",
  "numeroPedido": 1,
  "cliente": {
    "id": "guid-do-cliente",
    "nome": "João Silva",
    "cpf": "12345678900"
  },
  "itens": [...],
  "status": 1,
  "valorTotal": 50.00,
  "dataCriacao": "2026-01-14T...",
  "dataUltimaAtualizacao": "2026-01-14T..."
}
```

---

### **5. Verificar Evento no RabbitMQ**

Acesse o RabbitMQ Management:
```
http://localhost:15672
Usuário: guest
Senha: guest
```

1. Vá em **Queues**
2. Procure pela fila do **PagamentoService**
3. Você verá que o evento `PedidoCriadoEvent` foi consumido

---

### **6. Verificar Pagamento Criado Automaticamente**

```bash
curl http://localhost:5000/api/pagamentos/pedido/{GUID-DO-PEDIDO}
```

**Retorno esperado:**
```json
{
  "id": "guid-do-pagamento",
  "pedidoId": "guid-do-pedido",
  "clienteId": "guid-do-cliente",
  "clienteNome": "João Silva",
  "valor": 50.00,
  "qrCode": "00020126580014br.gov.bcb.pix...",
  "status": 1,
  "idPagamentoExterno": "MP-ABC123...",
  "dataPagamento": null,
  "dataCriacao": "2026-01-14T..."
}
```

**✅ Pagamento foi criado automaticamente via Event Consumer!**

---

### **7. Simular Confirmação de Pagamento**

```bash
curl -X POST http://localhost:5000/api/pagamentos/{ID-PAGAMENTO-EXTERNO}/confirmar
```

Isso irá:
1. Confirmar o pagamento
2. Publicar `PagamentoConfirmadoEvent`
3. PedidoService consumirá e atualizará o status do pedido

---

### **8. Verificar Status do Pedido Atualizado**

```bash
curl http://localhost:5000/api/pedidos/{GUID-DO-PEDIDO}
```

**Status deve ter mudado para `Recebido` (status 1)!**

---

### **9. Fluxo Completo da Cozinha**

**Iniciar Preparo:**
```bash
curl -X POST http://localhost:5000/api/pedidos/{GUID-DO-PEDIDO}/iniciar-preparo
```

**Finalizar Preparo:**
```bash
curl -X POST http://localhost:5000/api/pedidos/{GUID-DO-PEDIDO}/finalizar-preparo
```

**Entregar Pedido:**
```bash
curl -X POST http://localhost:5000/api/pedidos/{GUID-DO-PEDIDO}/entregar
```

---

## 📊 Monitoramento

### **RabbitMQ Management UI**
```
URL: http://localhost:15672
Usuário: guest
Senha: guest
```

**O que verificar:**
- **Exchanges:** Eventos publicados
- **Queues:** Eventos sendo consumidos
- **Consumers:** PedidoCriadoConsumer ativo

---

### **Health Checks**

**Via API Gateway:**
```bash
# Gateway health
curl http://localhost:5000/health

# Saúde de cada serviço via Gateway
curl http://localhost:5000/services/pedidos/health
curl http://localhost:5000/services/produtos/health
curl http://localhost:5000/services/pagamentos/health
```

**Direto em cada serviço:**
```bash
curl http://localhost:5001/healthz  # Pedido
curl http://localhost:5002/healthz  # Produto
curl http://localhost:5003/healthz  # Pagamento
```

---

### **Logs**

**Docker Compose:**
```bash
# Todos os logs
docker-compose -f docker-compose.microservices.yml logs -f

# Log de um serviço específico
docker-compose -f docker-compose.microservices.yml logs -f pedido-service
docker-compose -f docker-compose.microservices.yml logs -f produto-service
docker-compose -f docker-compose.microservices.yml logs -f pagamento-service
docker-compose -f docker-compose.microservices.yml logs -f api-gateway
```

**Execução Local:**
Os logs aparecem diretamente nos terminais onde os serviços estão rodando.

---

## 🛑 Parando a Aplicação

### **Docker Compose:**
```bash
# Parar serviços (mantém volumes)
docker-compose -f docker-compose.microservices.yml down

# Parar e remover volumes (limpa tudo)
docker-compose -f docker-compose.microservices.yml down -v
```

### **Execução Local:**
- Pressione `Ctrl+C` em cada terminal
- Parar containers Docker:
```bash
docker stop mongodb rabbitmq sqlserver
docker rm mongodb rabbitmq sqlserver
```

---

## 🐛 Troubleshooting

### **Problema: Serviços não conseguem conectar ao banco**

**Solução:**
```bash
# Verificar se os containers estão rodando
docker ps

# Verificar logs do banco
docker logs mongodb
docker logs sqlserver
docker logs rabbitmq

# Aguardar health checks ficarem verdes
docker-compose -f docker-compose.microservices.yml ps
```

---

### **Problema: Porta já está em uso**

**Solução:**
```bash
# Windows
netstat -ano | findstr :5000
netstat -ano | findstr :5001
# Matar processo: taskkill /PID <PID> /F

# Linux/Mac
lsof -ti:5000
lsof -ti:5001
# Matar processo: kill -9 <PID>
```

---

### **Problema: Migrations não rodam automaticamente**

**Solução:**
```bash
# ProdutoService
cd Servicos/ProdutoService/Infrastructure
dotnet ef database update --startup-project ../Api

# PagamentoService
cd Servicos/PagamentoService/Infrastructure
dotnet ef database update --startup-project ../Api
```

---

### **Problema: Consumer não está processando eventos**

**Verificar:**
1. RabbitMQ está rodando: http://localhost:15672
2. Verificar se o consumer está registrado (aba Consumers no RabbitMQ)
3. Ver logs do PagamentoService

**Reprocessar:**
```bash
# Reiniciar PagamentoService
docker-compose -f docker-compose.microservices.yml restart pagamento-service
```

---

## 📚 Endpoints Disponíveis

### **API Gateway (Porta 5000)**

**Gateway Info:**
```
GET /                  - Informações do gateway
GET /health           - Health check do gateway
GET /healthz          - Kubernetes liveness
GET /readyz           - Kubernetes readiness
```

**Pedidos:**
```
POST   /api/pedidos                     - Criar pedido
GET    /api/pedidos                     - Listar todos
GET    /api/pedidos/{id}                - Obter por ID
GET    /api/pedidos/status/{status}     - Filtrar por status
PUT    /api/pedidos/{id}/status         - Atualizar status
POST   /api/pedidos/{id}/iniciar-preparo
POST   /api/pedidos/{id}/finalizar-preparo
POST   /api/pedidos/{id}/entregar
```

**Produtos:**
```
POST   /api/produtos                    - Criar produto
GET    /api/produtos                    - Listar todos
GET    /api/produtos/{id}               - Obter por ID
GET    /api/produtos/categoria/{cat}    - Por categoria
PUT    /api/produtos/{id}               - Atualizar
DELETE /api/produtos/{id}               - Desativar
POST   /api/produtos/{id}/ativar        - Reativar
```

**Clientes:**
```
POST   /api/clientes                    - Criar cliente
GET    /api/clientes                    - Listar todos
GET    /api/clientes/{id}               - Obter por ID
GET    /api/clientes/cpf/{cpf}          - Buscar por CPF
PUT    /api/clientes/{id}               - Atualizar
```

**Pagamentos:**
```
POST   /api/pagamentos/gerar-qrcode        - Gerar QR Code
GET    /api/pagamentos/{id}                - Obter por ID
GET    /api/pagamentos/pedido/{pedidoId}   - Por pedido
GET    /api/pagamentos/cliente/{clienteId} - Por cliente
GET    /api/pagamentos/{id}/status         - Consultar status
POST   /api/pagamentos/{idExterno}/confirmar
```

**Webhooks:**
```
POST   /api/webhooks/mercadopago        - Webhook Mercado Pago
```

---

## 🎯 Resumo - Comandos Rápidos

### **Início Rápido com Docker Compose:**
```bash
# Clonar
git clone <url>
cd Tech-Challenge-Hexagonal

# Subir tudo
docker-compose -f docker-compose.microservices.yml up -d

# Ver logs
docker-compose -f docker-compose.microservices.yml logs -f

# Acessar
# Gateway: http://localhost:5000
# RabbitMQ: http://localhost:15672 (guest/guest)
```

### **Início Rápido Local:**
```bash
# Bancos
docker run -d -p 27017:27017 --name mongodb mongo:7.0
docker run -d -p 5672:5672 -p 15672:15672 --name rabbitmq rabbitmq:3.12-management
docker run -d -p 1433:1433 -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=SenhaBanco!123" --name sqlserver mcr.microsoft.com/mssql/server:2022-latest

# Serviços (4 terminais)
cd ApiGateway/ApiGateway && dotnet run
cd Servicos/PedidoService/Api && dotnet run
cd Servicos/ProdutoService/Api && dotnet run
cd Servicos/PagamentoService/Api && dotnet run
```

---

## 📖 Documentação Adicional

- [MIGRATION_PLAN.md](MIGRATION_PLAN.md) - Plano de migração completo
- [GUIA_CONTINUACAO.md](GUIA_CONTINUACAO.md) - Guia para continuar desenvolvimento
- [README_MICROSERVICES.md](README_MICROSERVICES.md) - Visão geral da arquitetura
- [RESUMO_FINAL_MICROSERVICES.md](RESUMO_FINAL_MICROSERVICES.md) - Resumo da implementação

---

## ✅ Checklist de Verificação

Antes de começar a usar:

- [ ] Docker instalado e rodando
- [ ] Todas as portas disponíveis (5000-5003, 1433, 5672, 15672, 27017)
- [ ] `docker-compose up` executado com sucesso
- [ ] Todos os containers em status `healthy`
- [ ] API Gateway respondendo em http://localhost:5000
- [ ] RabbitMQ acessível em http://localhost:15672
- [ ] Swagger acessível em cada serviço

---

## 🎉 Pronto!

Sua aplicação de microserviços está rodando!

**Próximos Passos:**
1. Testar todos os endpoints via Swagger
2. Criar produtos, clientes e pedidos
3. Observar eventos no RabbitMQ
4. Ver pagamentos sendo criados automaticamente
5. Testar todo o fluxo de pedido

**Boa sorte!** 🚀
