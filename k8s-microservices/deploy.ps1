# Script de Deploy para Kubernetes - Tech Challenge Microservices
# Uso: .\deploy.ps1 [-Ambiente dev|prod]
# Ambientes: dev, prod (default: dev)

param(
    [string]$Ambiente = "dev"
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

function Write-Err {
    param([string]$Message)
    Write-Host "[ERROR] $Message" -ForegroundColor Red
}

Write-Host "=========================================="
Write-Host "  Tech Challenge - Deploy Kubernetes"
Write-Host "  Ambiente: $Ambiente"
Write-Host "=========================================="
Write-Host ""

# Verificar se kubectl está disponível
try {
    kubectl version --client | Out-Null
    Write-Step "kubectl encontrado"
} catch {
    Write-Err "kubectl não encontrado. Por favor, instale kubectl."
    exit 1
}

# Verificar se o cluster está acessível
try {
    kubectl cluster-info | Out-Null
    Write-Step "Cluster Kubernetes detectado"
} catch {
    Write-Err "Não foi possível conectar ao cluster Kubernetes."
    exit 1
}

Write-Host ""

# 1. Namespace e Configurações
Write-Step "Criando namespace e configurações..."
kubectl apply -f 01-namespace.yaml
kubectl apply -f 02-secrets.yaml
kubectl apply -f 03-configmap.yaml
Write-Host ""

# 2. MongoDB
Write-Step "Criando MongoDB..."
kubectl apply -f 04-mongodb-storage.yaml
kubectl apply -f 05-mongodb-statefulset.yaml
kubectl apply -f 06-mongodb-service.yaml
Write-Host ""

# 3. SQL Server - Produto
Write-Step "Criando SQL Server para ProdutoService..."
kubectl apply -f 07-produto-sqlserver-storage.yaml
kubectl apply -f 08-produto-sqlserver-statefulset.yaml
kubectl apply -f 09-produto-sqlserver-service.yaml
Write-Host ""

# 4. SQL Server - Pagamento
Write-Step "Criando SQL Server para PagamentoService..."
kubectl apply -f 10-pagamento-sqlserver-storage.yaml
kubectl apply -f 11-pagamento-sqlserver-statefulset.yaml
kubectl apply -f 12-pagamento-sqlserver-service.yaml
Write-Host ""

# 5. RabbitMQ
Write-Step "Criando RabbitMQ..."
kubectl apply -f 13-rabbitmq-storage.yaml
kubectl apply -f 14-rabbitmq-statefulset.yaml
kubectl apply -f 15-rabbitmq-service.yaml
Write-Host ""

# 6. Aguardar bancos de dados
Write-Step "Aguardando bancos de dados ficarem prontos..."
Write-Warn "Isso pode levar alguns minutos..."

try {
    kubectl wait --for=condition=ready pod -l app=mongodb -n $NAMESPACE --timeout=300s
    Write-Step "MongoDB pronto!"
} catch {
    Write-Err "MongoDB não ficou pronto a tempo"
    exit 1
}

try {
    kubectl wait --for=condition=ready pod -l app=produto-mssql -n $NAMESPACE --timeout=300s
    Write-Step "SQL Server (Produto) pronto!"
} catch {
    Write-Err "SQL Server (Produto) não ficou pronto a tempo"
    exit 1
}

try {
    kubectl wait --for=condition=ready pod -l app=pagamento-mssql -n $NAMESPACE --timeout=300s
    Write-Step "SQL Server (Pagamento) pronto!"
} catch {
    Write-Err "SQL Server (Pagamento) não ficou pronto a tempo"
    exit 1
}

try {
    kubectl wait --for=condition=ready pod -l app=rabbitmq -n $NAMESPACE --timeout=300s
    Write-Step "RabbitMQ pronto!"
} catch {
    Write-Err "RabbitMQ não ficou pronto a tempo"
    exit 1
}

Write-Host ""

# 7. PedidoService
Write-Step "Criando PedidoService..."
kubectl apply -f 16-pedido-service-deployment.yaml
kubectl apply -f 17-pedido-service-service.yaml
kubectl apply -f 18-pedido-service-hpa.yaml
Write-Host ""

# 8. ProdutoService
Write-Step "Criando ProdutoService..."
kubectl apply -f 19-produto-service-deployment.yaml
kubectl apply -f 20-produto-service-service.yaml
kubectl apply -f 21-produto-service-hpa.yaml
Write-Host ""

# 9. PagamentoService
Write-Step "Criando PagamentoService..."
kubectl apply -f 22-pagamento-service-deployment.yaml
kubectl apply -f 23-pagamento-service-service.yaml
kubectl apply -f 24-pagamento-service-hpa.yaml
Write-Host ""

# 10. API Gateway
Write-Step "Criando API Gateway..."
kubectl apply -f 25-api-gateway-deployment.yaml
kubectl apply -f 26-api-gateway-service.yaml
kubectl apply -f 27-api-gateway-hpa.yaml
Write-Host ""

# 11. Aguardar microserviços
Write-Step "Aguardando microserviços ficarem prontos..."
Start-Sleep -Seconds 30

Write-Host ""
Write-Host "=========================================="
Write-Host "  Deploy Concluído!"
Write-Host "=========================================="
Write-Host ""

# Mostrar status
Write-Step "Status dos recursos:"
Write-Host ""
Write-Host "Pods:"
kubectl get pods -n $NAMESPACE
Write-Host ""
Write-Host "Services:"
kubectl get svc -n $NAMESPACE
Write-Host ""
Write-Host "HPAs:"
kubectl get hpa -n $NAMESPACE
Write-Host ""

# Instruções de acesso
Write-Step "Como acessar a aplicação:"
Write-Host ""

# Detectar tipo de cluster
$nodes = kubectl get nodes -o json | ConvertFrom-Json
$isMinikube = $nodes.items[0].metadata.name -match "minikube"
$isDockerDesktop = $nodes.items[0].metadata.name -match "docker-desktop"

if ($isMinikube) {
    Write-Warn "Minikube detectado!"
    Write-Host "Execute um dos comandos abaixo para acessar:"
    Write-Host "  minikube service api-gateway -n $NAMESPACE --url"
    Write-Host "  ou"
    Write-Host "  minikube tunnel  (em outro terminal)"
} elseif ($isDockerDesktop) {
    Write-Warn "Docker Desktop detectado!"
    Write-Host "API Gateway estará disponível em: http://localhost"
} else {
    Write-Warn "Cluster em nuvem detectado!"
    Write-Host "Aguarde o LoadBalancer provisionar o IP externo:"
    Write-Host "  kubectl get svc api-gateway -n $NAMESPACE -w"
}

Write-Host ""
Write-Host "Para ver logs:"
Write-Host "  kubectl logs -f deployment/pedido-service -n $NAMESPACE"
Write-Host "  kubectl logs -f deployment/produto-service -n $NAMESPACE"
Write-Host "  kubectl logs -f deployment/pagamento-service -n $NAMESPACE"
Write-Host "  kubectl logs -f deployment/api-gateway -n $NAMESPACE"
Write-Host ""

Write-Host "Para acessar RabbitMQ Management:"
Write-Host "  kubectl port-forward -n $NAMESPACE svc/rabbitmq-service 15672:15672"
Write-Host "  Acesse: http://localhost:15672 (guest/guest)"
Write-Host ""

Write-Step "Deploy finalizado com sucesso!"
