#!/bin/bash

# Script de Deploy para Kubernetes - Tech Challenge Microservices
# Uso: ./deploy.sh [ambiente]
# Ambientes: dev, prod (default: dev)

set -e

AMBIENTE=${1:-dev}
NAMESPACE="techchallenge"

echo "=========================================="
echo "  Tech Challenge - Deploy Kubernetes"
echo "  Ambiente: $AMBIENTE"
echo "=========================================="
echo ""

# Cores para output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

# Funções auxiliares
print_step() {
    echo -e "${GREEN}[STEP]${NC} $1"
}

print_warn() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Verificar se kubectl está disponível
if ! command -v kubectl &> /dev/null; then
    print_error "kubectl não encontrado. Por favor, instale kubectl."
    exit 1
fi

# Verificar se o cluster está acessível
if ! kubectl cluster-info &> /dev/null; then
    print_error "Não foi possível conectar ao cluster Kubernetes."
    exit 1
fi

print_step "Cluster Kubernetes detectado"
kubectl cluster-info | grep -i "running"
echo ""

# 1. Namespace e Configurações
print_step "Criando namespace e configurações..."
kubectl apply -f 01-namespace.yaml
kubectl apply -f 02-secrets.yaml
kubectl apply -f 03-configmap.yaml
echo ""

# 2. MongoDB
print_step "Criando MongoDB..."
kubectl apply -f 04-mongodb-storage.yaml
kubectl apply -f 05-mongodb-statefulset.yaml
kubectl apply -f 06-mongodb-service.yaml
echo ""

# 3. SQL Server - Produto
print_step "Criando SQL Server para ProdutoService..."
kubectl apply -f 07-produto-sqlserver-storage.yaml
kubectl apply -f 08-produto-sqlserver-statefulset.yaml
kubectl apply -f 09-produto-sqlserver-service.yaml
echo ""

# 4. SQL Server - Pagamento
print_step "Criando SQL Server para PagamentoService..."
kubectl apply -f 10-pagamento-sqlserver-storage.yaml
kubectl apply -f 11-pagamento-sqlserver-statefulset.yaml
kubectl apply -f 12-pagamento-sqlserver-service.yaml
echo ""

# 5. RabbitMQ
print_step "Criando RabbitMQ..."
kubectl apply -f 13-rabbitmq-storage.yaml
kubectl apply -f 14-rabbitmq-statefulset.yaml
kubectl apply -f 15-rabbitmq-service.yaml
echo ""

# 6. Aguardar bancos de dados
print_step "Aguardando bancos de dados ficarem prontos..."
print_warn "Isso pode levar alguns minutos..."

kubectl wait --for=condition=ready pod -l app=mongodb -n $NAMESPACE --timeout=300s || {
    print_error "MongoDB não ficou pronto a tempo"
    exit 1
}
print_step "MongoDB pronto!"

kubectl wait --for=condition=ready pod -l app=produto-mssql -n $NAMESPACE --timeout=300s || {
    print_error "SQL Server (Produto) não ficou pronto a tempo"
    exit 1
}
print_step "SQL Server (Produto) pronto!"

kubectl wait --for=condition=ready pod -l app=pagamento-mssql -n $NAMESPACE --timeout=300s || {
    print_error "SQL Server (Pagamento) não ficou pronto a tempo"
    exit 1
}
print_step "SQL Server (Pagamento) pronto!"

kubectl wait --for=condition=ready pod -l app=rabbitmq -n $NAMESPACE --timeout=300s || {
    print_error "RabbitMQ não ficou pronto a tempo"
    exit 1
}
print_step "RabbitMQ pronto!"
echo ""

# 7. PedidoService
print_step "Criando PedidoService..."
kubectl apply -f 16-pedido-service-deployment.yaml
kubectl apply -f 17-pedido-service-service.yaml
kubectl apply -f 18-pedido-service-hpa.yaml
echo ""

# 8. ProdutoService
print_step "Criando ProdutoService..."
kubectl apply -f 19-produto-service-deployment.yaml
kubectl apply -f 20-produto-service-service.yaml
kubectl apply -f 21-produto-service-hpa.yaml
echo ""

# 9. PagamentoService
print_step "Criando PagamentoService..."
kubectl apply -f 22-pagamento-service-deployment.yaml
kubectl apply -f 23-pagamento-service-service.yaml
kubectl apply -f 24-pagamento-service-hpa.yaml
echo ""

# 10. API Gateway
print_step "Criando API Gateway..."
kubectl apply -f 25-api-gateway-deployment.yaml
kubectl apply -f 26-api-gateway-service.yaml
kubectl apply -f 27-api-gateway-hpa.yaml
echo ""

# 11. Aguardar microserviços
print_step "Aguardando microserviços ficarem prontos..."
sleep 30

echo ""
echo "=========================================="
echo "  Deploy Concluído!"
echo "=========================================="
echo ""

# Mostrar status
print_step "Status dos recursos:"
echo ""
echo "Pods:"
kubectl get pods -n $NAMESPACE
echo ""
echo "Services:"
kubectl get svc -n $NAMESPACE
echo ""
echo "HPAs:"
kubectl get hpa -n $NAMESPACE
echo ""

# Instruções de acesso
print_step "Como acessar a aplicação:"
echo ""

# Detectar tipo de cluster
if kubectl get nodes | grep -q minikube; then
    print_warn "Minikube detectado!"
    echo "Execute um dos comandos abaixo para acessar:"
    echo "  minikube service api-gateway -n $NAMESPACE --url"
    echo "  ou"
    echo "  minikube tunnel  (em outro terminal)"
elif kubectl get nodes | grep -q docker-desktop; then
    print_warn "Docker Desktop detectado!"
    echo "API Gateway estará disponível em: http://localhost"
else
    print_warn "Cluster em nuvem detectado!"
    echo "Aguarde o LoadBalancer provisionar o IP externo:"
    echo "  kubectl get svc api-gateway -n $NAMESPACE -w"
fi

echo ""
echo "Para ver logs:"
echo "  kubectl logs -f deployment/pedido-service -n $NAMESPACE"
echo "  kubectl logs -f deployment/produto-service -n $NAMESPACE"
echo "  kubectl logs -f deployment/pagamento-service -n $NAMESPACE"
echo "  kubectl logs -f deployment/api-gateway -n $NAMESPACE"
echo ""

echo "Para acessar RabbitMQ Management:"
echo "  kubectl port-forward -n $NAMESPACE svc/rabbitmq-service 15672:15672"
echo "  Acesse: http://localhost:15672 (guest/guest)"
echo ""

print_step "Deploy finalizado com sucesso!"
