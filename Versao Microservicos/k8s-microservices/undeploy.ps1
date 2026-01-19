# Script para remover o deploy do Kubernetes - Tech Challenge Microservices
# Uso: .\undeploy.ps1 [-KeepData]
# -KeepData: Mantém os volumes persistentes (não apaga dados)

param(
    [switch]$KeepData
)

$ErrorActionPreference = "Stop"
$NAMESPACE = "techchallenge"

function Write-Step {
    param([string]$Message)
    Write-Host "[STEP] $Message" -ForegroundColor Green
}

function Write-Warn {
    param([string]$Message)
    Write-Host "[WARN] $Message" -ForegroundColor Yellow
}

Write-Host "=========================================="
Write-Host "  Tech Challenge - Undeploy Kubernetes"
Write-Host "=========================================="
Write-Host ""

# Confirmação
if (-not $KeepData) {
    Write-Warn "ATENÇÃO: Isso vai deletar TODOS os recursos e DADOS!"
    Write-Host "Namespace: $NAMESPACE"
    Write-Host ""
    $confirmacao = Read-Host "Tem certeza? (digite 'sim' para confirmar)"
    if ($confirmacao -ne "sim") {
        Write-Host "Operação cancelada."
        exit 0
    }
} else {
    Write-Warn "Os volumes persistentes serão mantidos (dados preservados)"
    $confirmacao = Read-Host "Continuar? (s/n)"
    if ($confirmacao -ne "s") {
        Write-Host "Operação cancelada."
        exit 0
    }
}

Write-Host ""

# 1. Remover API Gateway
Write-Step "Removendo API Gateway..."
kubectl delete -f 27-api-gateway-hpa.yaml --ignore-not-found=true
kubectl delete -f 26-api-gateway-service.yaml --ignore-not-found=true
kubectl delete -f 25-api-gateway-deployment.yaml --ignore-not-found=true

# 2. Remover PagamentoService
Write-Step "Removendo PagamentoService..."
kubectl delete -f 24-pagamento-service-hpa.yaml --ignore-not-found=true
kubectl delete -f 23-pagamento-service-service.yaml --ignore-not-found=true
kubectl delete -f 22-pagamento-service-deployment.yaml --ignore-not-found=true

# 3. Remover ProdutoService
Write-Step "Removendo ProdutoService..."
kubectl delete -f 21-produto-service-hpa.yaml --ignore-not-found=true
kubectl delete -f 20-produto-service-service.yaml --ignore-not-found=true
kubectl delete -f 19-produto-service-deployment.yaml --ignore-not-found=true

# 4. Remover PedidoService
Write-Step "Removendo PedidoService..."
kubectl delete -f 18-pedido-service-hpa.yaml --ignore-not-found=true
kubectl delete -f 17-pedido-service-service.yaml --ignore-not-found=true
kubectl delete -f 16-pedido-service-deployment.yaml --ignore-not-found=true

# Aguardar pods terminarem
Write-Step "Aguardando pods dos microserviços terminarem..."
Start-Sleep -Seconds 10

# 5. Remover RabbitMQ
Write-Step "Removendo RabbitMQ..."
kubectl delete -f 15-rabbitmq-service.yaml --ignore-not-found=true
kubectl delete -f 14-rabbitmq-statefulset.yaml --ignore-not-found=true
if (-not $KeepData) {
    kubectl delete -f 13-rabbitmq-storage.yaml --ignore-not-found=true
}

# 6. Remover SQL Server - Pagamento
Write-Step "Removendo SQL Server (Pagamento)..."
kubectl delete -f 12-pagamento-sqlserver-service.yaml --ignore-not-found=true
kubectl delete -f 11-pagamento-sqlserver-statefulset.yaml --ignore-not-found=true
if (-not $KeepData) {
    kubectl delete -f 10-pagamento-sqlserver-storage.yaml --ignore-not-found=true
}

# 7. Remover SQL Server - Produto
Write-Step "Removendo SQL Server (Produto)..."
kubectl delete -f 09-produto-sqlserver-service.yaml --ignore-not-found=true
kubectl delete -f 08-produto-sqlserver-statefulset.yaml --ignore-not-found=true
if (-not $KeepData) {
    kubectl delete -f 07-produto-sqlserver-storage.yaml --ignore-not-found=true
}

# 8. Remover MongoDB
Write-Step "Removendo MongoDB..."
kubectl delete -f 06-mongodb-service.yaml --ignore-not-found=true
kubectl delete -f 05-mongodb-statefulset.yaml --ignore-not-found=true
if (-not $KeepData) {
    kubectl delete -f 04-mongodb-storage.yaml --ignore-not-found=true
}

# Aguardar StatefulSets terminarem
Write-Step "Aguardando bancos de dados terminarem..."
Start-Sleep -Seconds 10

# 9. Remover ConfigMap e Secrets
Write-Step "Removendo ConfigMap e Secrets..."
kubectl delete -f 03-configmap.yaml --ignore-not-found=true
kubectl delete -f 02-secrets.yaml --ignore-not-found=true

# 10. Remover Namespace (opcional)
if (-not $KeepData) {
    Write-Step "Removendo namespace..."
    kubectl delete -f 01-namespace.yaml --ignore-not-found=true

    # Aguardar namespace ser deletado completamente
    Write-Warn "Aguardando namespace ser removido completamente..."
    try {
        kubectl wait --for=delete namespace/$NAMESPACE --timeout=120s 2>$null
    } catch {
        # Ignorar erro se namespace não existir
    }
}

Write-Host ""
Write-Host "=========================================="
Write-Host "  Undeploy Concluído!"
Write-Host "=========================================="
Write-Host ""

if ($KeepData) {
    Write-Warn "Volumes persistentes foram mantidos:"
    try {
        kubectl get pvc -n $NAMESPACE
    } catch {
        Write-Host "Nenhum PVC encontrado"
    }
    Write-Host ""
    Write-Host "Para remover os dados posteriormente:"
    Write-Host "  kubectl delete pvc --all -n $NAMESPACE"
    Write-Host "  kubectl delete namespace $NAMESPACE"
}

Write-Step "Recursos removidos com sucesso!"
