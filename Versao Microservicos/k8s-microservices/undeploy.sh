#!/bin/bash

# Script para remover o deploy do Kubernetes - Tech Challenge Microservices
# Uso: ./undeploy.sh [--keep-data]
# --keep-data: Mantém os volumes persistentes (não apaga dados)

set -e

NAMESPACE="techchallenge"
KEEP_DATA=false

# Processar argumentos
if [[ "$1" == "--keep-data" ]]; then
    KEEP_DATA=true
fi

echo "=========================================="
echo "  Tech Challenge - Undeploy Kubernetes"
echo "=========================================="
echo ""

# Cores para output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

print_step() {
    echo -e "${GREEN}[STEP]${NC} $1"
}

print_warn() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

# Confirmação
if [ "$KEEP_DATA" = false ]; then
    print_warn "ATENÇÃO: Isso vai deletar TODOS os recursos e DADOS!"
    echo "Namespace: $NAMESPACE"
    echo ""
    read -p "Tem certeza? (digite 'sim' para confirmar): " confirmacao
    if [ "$confirmacao" != "sim" ]; then
        echo "Operação cancelada."
        exit 0
    fi
else
    print_warn "Os volumes persistentes serão mantidos (dados preservados)"
    read -p "Continuar? (s/n): " confirmacao
    if [ "$confirmacao" != "s" ]; then
        echo "Operação cancelada."
        exit 0
    fi
fi

echo ""

# 1. Remover API Gateway
print_step "Removendo API Gateway..."
kubectl delete -f 27-api-gateway-hpa.yaml --ignore-not-found=true
kubectl delete -f 26-api-gateway-service.yaml --ignore-not-found=true
kubectl delete -f 25-api-gateway-deployment.yaml --ignore-not-found=true

# 2. Remover PagamentoService
print_step "Removendo PagamentoService..."
kubectl delete -f 24-pagamento-service-hpa.yaml --ignore-not-found=true
kubectl delete -f 23-pagamento-service-service.yaml --ignore-not-found=true
kubectl delete -f 22-pagamento-service-deployment.yaml --ignore-not-found=true

# 3. Remover ProdutoService
print_step "Removendo ProdutoService..."
kubectl delete -f 21-produto-service-hpa.yaml --ignore-not-found=true
kubectl delete -f 20-produto-service-service.yaml --ignore-not-found=true
kubectl delete -f 19-produto-service-deployment.yaml --ignore-not-found=true

# 4. Remover PedidoService
print_step "Removendo PedidoService..."
kubectl delete -f 18-pedido-service-hpa.yaml --ignore-not-found=true
kubectl delete -f 17-pedido-service-service.yaml --ignore-not-found=true
kubectl delete -f 16-pedido-service-deployment.yaml --ignore-not-found=true

# Aguardar pods terminarem
print_step "Aguardando pods dos microserviços terminarem..."
sleep 10

# 5. Remover RabbitMQ
print_step "Removendo RabbitMQ..."
kubectl delete -f 15-rabbitmq-service.yaml --ignore-not-found=true
kubectl delete -f 14-rabbitmq-statefulset.yaml --ignore-not-found=true
if [ "$KEEP_DATA" = false ]; then
    kubectl delete -f 13-rabbitmq-storage.yaml --ignore-not-found=true
fi

# 6. Remover SQL Server - Pagamento
print_step "Removendo SQL Server (Pagamento)..."
kubectl delete -f 12-pagamento-sqlserver-service.yaml --ignore-not-found=true
kubectl delete -f 11-pagamento-sqlserver-statefulset.yaml --ignore-not-found=true
if [ "$KEEP_DATA" = false ]; then
    kubectl delete -f 10-pagamento-sqlserver-storage.yaml --ignore-not-found=true
fi

# 7. Remover SQL Server - Produto
print_step "Removendo SQL Server (Produto)..."
kubectl delete -f 09-produto-sqlserver-service.yaml --ignore-not-found=true
kubectl delete -f 08-produto-sqlserver-statefulset.yaml --ignore-not-found=true
if [ "$KEEP_DATA" = false ]; then
    kubectl delete -f 07-produto-sqlserver-storage.yaml --ignore-not-found=true
fi

# 8. Remover MongoDB
print_step "Removendo MongoDB..."
kubectl delete -f 06-mongodb-service.yaml --ignore-not-found=true
kubectl delete -f 05-mongodb-statefulset.yaml --ignore-not-found=true
if [ "$KEEP_DATA" = false ]; then
    kubectl delete -f 04-mongodb-storage.yaml --ignore-not-found=true
fi

# Aguardar StatefulSets terminarem
print_step "Aguardando bancos de dados terminarem..."
sleep 10

# 9. Remover ConfigMap e Secrets
print_step "Removendo ConfigMap e Secrets..."
kubectl delete -f 03-configmap.yaml --ignore-not-found=true
kubectl delete -f 02-secrets.yaml --ignore-not-found=true

# 10. Remover Namespace (opcional)
if [ "$KEEP_DATA" = false ]; then
    print_step "Removendo namespace..."
    kubectl delete -f 01-namespace.yaml --ignore-not-found=true

    # Aguardar namespace ser deletado completamente
    print_warn "Aguardando namespace ser removido completamente..."
    kubectl wait --for=delete namespace/$NAMESPACE --timeout=120s 2>/dev/null || true
fi

echo ""
echo "=========================================="
echo "  Undeploy Concluído!"
echo "=========================================="
echo ""

if [ "$KEEP_DATA" = true ]; then
    print_warn "Volumes persistentes foram mantidos:"
    kubectl get pvc -n $NAMESPACE 2>/dev/null || echo "Nenhum PVC encontrado"
    echo ""
    echo "Para remover os dados posteriormente:"
    echo "  kubectl delete pvc --all -n $NAMESPACE"
    echo "  kubectl delete namespace $NAMESPACE"
fi

print_step "Recursos removidos com sucesso!"
