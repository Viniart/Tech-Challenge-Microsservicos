# Manifestos Kubernetes - Tech Challenge Microservices

Este diretório contém todos os manifestos Kubernetes necessários para fazer deploy da arquitetura de microserviços do Tech Challenge.

## Arquitetura

A solução é composta por:

- **3 Microserviços**:
  - **Pedido Service** (porta 5001) - MongoDB
  - **Produto Service** (porta 5002) - SQL Server
  - **Pagamento Service** (porta 5003) - SQL Server

- **Infraestrutura**:
  - MongoDB (NoSQL para pedidos)
  - 2x SQL Server (para produtos e pagamentos)
  - RabbitMQ (mensageria)
  - API Gateway (YARP reverse proxy)

- **Recursos Kubernetes**:
  - StatefulSets para bancos de dados
  - Deployments para serviços
  - Services (ClusterIP e LoadBalancer)
  - HPAs (Horizontal Pod Autoscalers)
  - PVCs (Persistent Volume Claims)
  - ConfigMaps e Secrets

## Pré-requisitos

1. **Cluster Kubernetes funcionando**:
   - Minikube: `minikube start`
   - Docker Desktop: Ativar Kubernetes nas configurações
   - Cloud (EKS, AKS, GKE): Já configurado

2. **kubectl instalado e configurado**:
   ```bash
   kubectl version --client
   ```

3. **Imagens Docker construídas**:
   ```bash
   # No diretório raiz do projeto
   docker build -t pedido-service:latest -f Servicos/PedidoService/Dockerfile .
   docker build -t produto-service:latest -f Servicos/ProdutoService/Dockerfile .
   docker build -t pagamento-service:latest -f Servicos/PagamentoService/Dockerfile .
   docker build -t api-gateway:latest -f ApiGateway/Dockerfile .
   ```

4. **Para Minikube, carregar as imagens**:
   ```bash
   minikube image load pedido-service:latest
   minikube image load produto-service:latest
   minikube image load pagamento-service:latest
   minikube image load api-gateway:latest
   ```

## Deploy Completo

### 1. Aplicar todos os manifestos em ordem

```bash
cd k8s-microservices

# Namespace e configurações
kubectl apply -f 01-namespace.yaml
kubectl apply -f 02-secrets.yaml
kubectl apply -f 03-configmap.yaml

# MongoDB
kubectl apply -f 04-mongodb-storage.yaml
kubectl apply -f 05-mongodb-statefulset.yaml
kubectl apply -f 06-mongodb-service.yaml

# SQL Server - Produto
kubectl apply -f 07-produto-sqlserver-storage.yaml
kubectl apply -f 08-produto-sqlserver-statefulset.yaml
kubectl apply -f 09-produto-sqlserver-service.yaml

# SQL Server - Pagamento
kubectl apply -f 10-pagamento-sqlserver-storage.yaml
kubectl apply -f 11-pagamento-sqlserver-statefulset.yaml
kubectl apply -f 12-pagamento-sqlserver-service.yaml

# RabbitMQ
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

### 2. Ou aplicar tudo de uma vez

```bash
kubectl apply -f k8s-microservices/
```

## Verificação do Deploy

### 1. Verificar todos os recursos

```bash
# Ver todos os pods
kubectl get pods -n techchallenge

# Ver todos os services
kubectl get svc -n techchallenge

# Ver HPAs
kubectl get hpa -n techchallenge

# Ver PVCs
kubectl get pvc -n techchallenge
```

### 2. Verificar logs

```bash
# Logs do Pedido Service
kubectl logs -f deployment/pedido-service -n techchallenge

# Logs do Produto Service
kubectl logs -f deployment/produto-service -n techchallenge

# Logs do Pagamento Service
kubectl logs -f deployment/pagamento-service -n techchallenge

# Logs do API Gateway
kubectl logs -f deployment/api-gateway -n techchallenge
```

### 3. Verificar health checks

```bash
# Port-forward para acessar localmente
kubectl port-forward -n techchallenge svc/api-gateway 8080:80

# Em outro terminal, testar endpoints
curl http://localhost:8080/health
curl http://localhost:8080/services/pedidos/health
curl http://localhost:8080/services/produtos/health
curl http://localhost:8080/services/pagamentos/health
```

## Acessar a Aplicação

### Minikube

```bash
# Obter URL do API Gateway
minikube service api-gateway -n techchallenge --url

# Ou criar túnel
minikube tunnel
```

### Docker Desktop

```bash
# O LoadBalancer ficará disponível em localhost
kubectl get svc api-gateway -n techchallenge
# Acessar em http://localhost
```

### Cloud (EKS, AKS, GKE)

```bash
# Obter IP externo do LoadBalancer
kubectl get svc api-gateway -n techchallenge
# Aguardar o EXTERNAL-IP ser provisionado
```

## Testes

```bash
# Criar produto
curl -X POST http://localhost/api/produtos \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "X-Burger",
    "descricao": "Hambúrguer artesanal",
    "preco": 25.90,
    "categoria": 0,
    "imagemUrl": "https://example.com/xburger.jpg"
  }'

# Listar produtos
curl http://localhost/api/produtos

# Criar cliente
curl -X POST http://localhost/api/clientes \
  -H "Content-Type: application/json" \
  -d '{
    "cpf": "12345678901",
    "nome": "João Silva",
    "email": "joao@example.com"
  }'

# Criar pedido (vai disparar evento e criar pagamento automaticamente)
curl -X POST http://localhost/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "clienteId": "GUID_DO_CLIENTE",
    "itens": [
      {
        "produtoId": "GUID_DO_PRODUTO",
        "quantidade": 2,
        "observacoes": "Sem cebola"
      }
    ]
  }'

# Verificar pagamento criado automaticamente
curl http://localhost/api/pagamentos
```

## Escalonamento

Os HPAs estão configurados para escalar automaticamente baseado em CPU (70%) e memória (80%):

```bash
# Ver status dos HPAs
kubectl get hpa -n techchallenge -w

# Forçar escalonamento manual (se necessário)
kubectl scale deployment pedido-service -n techchallenge --replicas=5
```

## Monitoramento

### RabbitMQ Management UI

```bash
# Port-forward para acessar RabbitMQ Management
kubectl port-forward -n techchallenge svc/rabbitmq-service 15672:15672

# Acessar em http://localhost:15672
# Usuário: guest
# Senha: guest
```

### Logs agregados

```bash
# Ver logs de todos os pods de um serviço
kubectl logs -n techchallenge -l app=pedido-service --tail=100 -f
```

## Troubleshooting

### Pods não iniciam

```bash
# Ver detalhes do pod
kubectl describe pod <POD_NAME> -n techchallenge

# Ver eventos do namespace
kubectl get events -n techchallenge --sort-by='.lastTimestamp'
```

### Problemas com banco de dados

```bash
# Obter senha do secret
export SA_PASSWORD=$(kubectl get secret techchallenge-secrets -n techchallenge -o jsonpath='{.data.sa_password}' | base64 -d)
export MONGO_PASSWORD=$(kubectl get secret techchallenge-secrets -n techchallenge -o jsonpath='{.data.mongodb_password}' | base64 -d)

# Conectar no MongoDB
kubectl exec -it mongodb-0 -n techchallenge -- mongosh -u admin -p $MONGO_PASSWORD

# Conectar no SQL Server (Produto)
kubectl exec -it produto-sqlserver-0 -n techchallenge -- /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -N -C

# Conectar no SQL Server (Pagamento)
kubectl exec -it pagamento-sqlserver-0 -n techchallenge -- /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -N -C
```

### Problemas com RabbitMQ

```bash
# Verificar filas
kubectl exec -it rabbitmq-0 -n techchallenge -- rabbitmqctl list_queues

# Ver conexões
kubectl exec -it rabbitmq-0 -n techchallenge -- rabbitmqctl list_connections

# Ver status
kubectl exec -it rabbitmq-0 -n techchallenge -- rabbitmqctl status
```

### Resetar ambiente

```bash
# Deletar tudo
kubectl delete namespace techchallenge

# Ou deletar recursos específicos
kubectl delete -f k8s-microservices/
```

## Produção

Para deploy em produção, considere:

1. **Secrets**: Use ferramentas como Sealed Secrets, External Secrets, ou Vault
2. **Ingress**: Configure Ingress Controller em vez de LoadBalancer
3. **Certificados SSL**: Use cert-manager para TLS/SSL
4. **Monitoramento**: Instale Prometheus + Grafana
5. **Logging**: Configure EFK/ELK stack
6. **Backup**: Configure backup automático dos PVCs
7. **Resource Limits**: Ajuste requests/limits baseado em métricas reais
8. **Network Policies**: Configure políticas de rede
9. **Pod Security**: Configure Pod Security Policies/Standards
10. **CI/CD**: Integre com pipeline de deploy automatizado

## Estrutura de Arquivos

```
k8s-microservices/
├── 01-namespace.yaml                      # Namespace techchallenge
├── 02-secrets.yaml                        # Senhas e tokens
├── 03-configmap.yaml                      # Configurações
├── 04-mongodb-storage.yaml                # PVC MongoDB
├── 05-mongodb-statefulset.yaml            # MongoDB StatefulSet
├── 06-mongodb-service.yaml                # MongoDB Service
├── 07-produto-sqlserver-storage.yaml      # PVC SQL Produto
├── 08-produto-sqlserver-statefulset.yaml  # SQL Produto StatefulSet
├── 09-produto-sqlserver-service.yaml      # SQL Produto Service
├── 10-pagamento-sqlserver-storage.yaml    # PVC SQL Pagamento
├── 11-pagamento-sqlserver-statefulset.yaml # SQL Pagamento StatefulSet
├── 12-pagamento-sqlserver-service.yaml    # SQL Pagamento Service
├── 13-rabbitmq-storage.yaml               # PVC RabbitMQ
├── 14-rabbitmq-statefulset.yaml           # RabbitMQ StatefulSet
├── 15-rabbitmq-service.yaml               # RabbitMQ Service
├── 16-pedido-service-deployment.yaml      # Pedido Deployment
├── 17-pedido-service-service.yaml         # Pedido Service
├── 18-pedido-service-hpa.yaml             # Pedido HPA
├── 19-produto-service-deployment.yaml     # Produto Deployment
├── 20-produto-service-service.yaml        # Produto Service
├── 21-produto-service-hpa.yaml            # Produto HPA
├── 22-pagamento-service-deployment.yaml   # Pagamento Deployment
├── 23-pagamento-service-service.yaml      # Pagamento Service
├── 24-pagamento-service-hpa.yaml          # Pagamento HPA
├── 25-api-gateway-deployment.yaml         # API Gateway Deployment
├── 26-api-gateway-service.yaml            # API Gateway Service (LoadBalancer)
├── 27-api-gateway-hpa.yaml                # API Gateway HPA
└── README.md                              # Este arquivo
```

## Suporte

Para mais informações, consulte:
- [GUIA_EXECUCAO.md](../GUIA_EXECUCAO.md) - Guia de execução geral
- [RESUMO_FINAL_MICROSERVICES.md](../RESUMO_FINAL_MICROSERVICES.md) - Resumo da arquitetura
- [MIGRATION_PLAN.md](../MIGRATION_PLAN.md) - Plano de migração
