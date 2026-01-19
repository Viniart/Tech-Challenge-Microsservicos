# Guia Completo de CI/CD para Microserviços

Este guia detalha todas as configurações necessárias para implementar CI/CD completo com proteção de branches, validação de código via SonarCloud e deploy automatizado.

---

## Índice

1. [Visão Geral da Arquitetura](#1-visão-geral-da-arquitetura)
2. [Estrutura de Repositórios](#2-estrutura-de-repositórios)
3. [Configuração Manual no GitHub](#3-configuração-manual-no-github)
4. [Configuração do SonarCloud](#4-configuração-do-sonarcloud)
5. [Configuração da AWS (Opcional)](#5-configuração-da-aws-opcional)
6. [Arquivos de Pipeline](#6-arquivos-de-pipeline)
7. [Fluxo de Trabalho](#7-fluxo-de-trabalho)
8. [Checklist Final](#8-checklist-final)

---

## 1. Visão Geral da Arquitetura

### Repositórios Necessários

| Repositório | Descrição | Porta |
|-------------|-----------|-------|
| `pedido-service` | Microserviço de Pedidos | 5001 |
| `produto-service` | Microserviço de Produtos | 5002 |
| `pagamento-service` | Microserviço de Pagamentos | 5003 |
| `api-gateway` | API Gateway (YARP) | 5000 |
| `shared-kernel` | Biblioteca compartilhada (Compartilhado) | N/A |

### Fluxo de CI/CD

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│   Commit    │────▶│ Pull Request│────▶│   Build +   │────▶│   Deploy    │
│  (feature)  │     │  (to main)  │     │   Tests +   │     │ (on merge)  │
│             │     │             │     │  SonarCloud │     │             │
└─────────────┘     └─────────────┘     └─────────────┘     └─────────────┘
```

---

## 2. Estrutura de Repositórios

Cada microserviço deve ter seu próprio repositório com a seguinte estrutura:

```
pedido-service/
├── .github/
│   └── workflows/
│       ├── ci.yml              # Pipeline de CI (PR validation)
│       └── cd.yml              # Pipeline de CD (Deploy on merge)
├── Api/
├── Core/
├── Infrastructure/
├── Tests.Unit/
├── Dockerfile
├── sonar-project.properties
└── README.md
```

### Comandos para Criar os Repositórios

```bash
# 1. Criar repositórios no GitHub (via CLI ou interface web)
gh repo create seu-usuario/pedido-service --public --description "Microserviço de Pedidos"
gh repo create seu-usuario/produto-service --public --description "Microserviço de Produtos"
gh repo create seu-usuario/pagamento-service --public --description "Microserviço de Pagamentos"
gh repo create seu-usuario/api-gateway --public --description "API Gateway"
gh repo create seu-usuario/shared-kernel --public --description "Biblioteca Compartilhada"
```

---

## 3. Configuração Manual no GitHub

### 3.1. Proteção da Branch Main/Master

Para cada repositório, siga estes passos:

1. Acesse o repositório no GitHub
2. Vá em **Settings** → **Branches**
3. Clique em **Add branch protection rule**
4. Configure:

| Configuração | Valor |
|--------------|-------|
| **Branch name pattern** | `main` |
| **Require a pull request before merging** | ✅ Habilitado |
| **Require approvals** | 1 (ou mais) |
| **Dismiss stale pull request approvals** | ✅ Habilitado |
| **Require status checks to pass** | ✅ Habilitado |
| **Status checks required** | `build`, `test`, `sonarcloud` |
| **Require branches to be up to date** | ✅ Habilitado |
| **Do not allow bypassing** | ✅ Habilitado |

5. Clique em **Create** ou **Save changes**

### 3.2. Configuração de Secrets

Vá em **Settings** → **Secrets and variables** → **Actions** e adicione:

#### Secrets Obrigatórios (Todos os Repositórios)

| Secret | Descrição | Exemplo |
|--------|-----------|---------|
| `SONAR_TOKEN` | Token do SonarCloud | `squ_xxxxxxxxxxxxx` |

#### Secrets para Deploy AWS (Se usar AWS)

| Secret | Descrição |
|--------|-----------|
| `AWS_ACCESS_KEY_ID` | Access Key da AWS |
| `AWS_SECRET_ACCESS_KEY` | Secret Key da AWS |
| `AWS_REGION` | Região (ex: `us-east-1`) |
| `ECR_REPOSITORY` | Nome do repositório ECR |
| `ECS_CLUSTER` | Nome do cluster ECS |
| `ECS_SERVICE` | Nome do serviço ECS |

### 3.3. Configuração de Variáveis de Ambiente

Vá em **Settings** → **Secrets and variables** → **Actions** → **Variables**:

| Variável | Valor |
|----------|-------|
| `SONAR_ORGANIZATION` | Sua organização no SonarCloud |
| `SONAR_PROJECT_KEY` | Chave do projeto (ex: `seu-usuario_pedido-service`) |

---

## 4. Configuração do SonarCloud

### 4.1. Criar Conta e Organização

1. Acesse [sonarcloud.io](https://sonarcloud.io)
2. Faça login com sua conta GitHub
3. Clique em **+** → **Analyze new project**
4. Selecione sua organização GitHub
5. Importe os repositórios

### 4.2. Configurar Projeto

Para cada projeto importado:

1. Vá em **Administration** → **Analysis Method**
2. Desabilite **Automatic Analysis**
3. Selecione **GitHub Actions**
4. Copie o `SONAR_TOKEN` gerado

### 4.3. Configurar Quality Gate

1. Vá em **Quality Gates**
2. Crie um novo Quality Gate ou use o padrão
3. Configure as condições:

| Métrica | Operador | Valor |
|---------|----------|-------|
| Coverage | is less than | 70% |
| Duplicated Lines (%) | is greater than | 3% |
| Maintainability Rating | is worse than | A |
| Reliability Rating | is worse than | A |
| Security Rating | is worse than | A |

### 4.4. Arquivo sonar-project.properties

Cada repositório deve ter este arquivo na raiz:

```properties
# Identificação do Projeto
sonar.projectKey=seu-usuario_pedido-service
sonar.organization=seu-usuario
sonar.projectName=Pedido Service

# Configurações de Código
sonar.sources=Api,Core,Infrastructure
sonar.tests=Tests.Unit
sonar.exclusions=**/Migrations/**,**/obj/**,**/bin/**

# Cobertura de Testes
sonar.cs.opencover.reportsPaths=**/coverage.opencover.xml

# Linguagem
sonar.language=cs
```

---

## 5. Configuração da AWS (Opcional)

Se você optar pelo deploy na AWS, siga estas etapas:

### 5.1. Criar Repositório ECR

```bash
# Para cada microserviço
aws ecr create-repository --repository-name pedido-service --region us-east-1
aws ecr create-repository --repository-name produto-service --region us-east-1
aws ecr create-repository --repository-name pagamento-service --region us-east-1
aws ecr create-repository --repository-name api-gateway --region us-east-1
```

### 5.2. Criar Cluster ECS

```bash
# Criar cluster
aws ecs create-cluster --cluster-name tech-challenge-cluster --region us-east-1

# Ou via console AWS:
# 1. Acesse ECS no Console AWS
# 2. Create Cluster → Networking only (Fargate)
# 3. Nome: tech-challenge-cluster
```

### 5.3. Criar Task Definitions

Você precisará criar Task Definitions para cada serviço. Exemplo para pedido-service:

```json
{
  "family": "pedido-service",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "256",
  "memory": "512",
  "executionRoleArn": "arn:aws:iam::ACCOUNT_ID:role/ecsTaskExecutionRole",
  "containerDefinitions": [
    {
      "name": "pedido-service",
      "image": "ACCOUNT_ID.dkr.ecr.us-east-1.amazonaws.com/pedido-service:latest",
      "portMappings": [
        {
          "containerPort": 8080,
          "protocol": "tcp"
        }
      ],
      "environment": [
        {"name": "ASPNETCORE_ENVIRONMENT", "value": "Production"},
        {"name": "MongoDB__ConnectionString", "value": "mongodb://..."}
      ],
      "logConfiguration": {
        "logDriver": "awslogs",
        "options": {
          "awslogs-group": "/ecs/pedido-service",
          "awslogs-region": "us-east-1",
          "awslogs-stream-prefix": "ecs"
        }
      }
    }
  ]
}
```

### 5.4. Criar Serviços ECS

```bash
aws ecs create-service \
  --cluster tech-challenge-cluster \
  --service-name pedido-service \
  --task-definition pedido-service \
  --desired-count 1 \
  --launch-type FARGATE \
  --network-configuration "awsvpcConfiguration={subnets=[subnet-xxx],securityGroups=[sg-xxx],assignPublicIp=ENABLED}"
```

### 5.5. Criar IAM User para CI/CD

1. Acesse IAM no Console AWS
2. Create User → Nome: `github-actions-deploy`
3. Attach policies:
   - `AmazonECS_FullAccess`
   - `AmazonEC2ContainerRegistryFullAccess`
4. Create Access Key → Salve as credenciais

---

## 6. Arquivos de Pipeline

### 6.1. Estrutura de Arquivos

Cada repositório terá dois workflows:

```
.github/
└── workflows/
    ├── ci.yml    # Executado em Pull Requests
    └── cd.yml    # Executado no merge para main
```

### 6.2. Versões Disponíveis

Na pasta `.github/workflows/` de cada serviço, você encontrará:

| Arquivo | Descrição |
|---------|-----------|
| `ci.yml` | Pipeline de CI com build, testes e SonarCloud |
| `cd-simulated.yml` | Deploy simulado (apenas logs) |
| `cd-aws.yml` | Deploy real para AWS ECS |

**Para usar**: Renomeie o arquivo desejado para `cd.yml`

---

## 7. Fluxo de Trabalho

### 7.1. Desenvolvimento Diário

```bash
# 1. Criar branch de feature
git checkout -b feature/minha-feature

# 2. Fazer alterações e commit
git add .
git commit -m "feat: minha nova funcionalidade"

# 3. Push para o repositório
git push origin feature/minha-feature

# 4. Criar Pull Request no GitHub
# - O CI será executado automaticamente
# - Aguardar aprovação do SonarCloud (coverage >= 70%)
# - Aguardar revisão de código

# 5. Após aprovação, fazer merge
# - O CD será executado automaticamente
# - Deploy será realizado
```

### 7.2. Diagrama do Fluxo

```
                    ┌──────────────────────────────────────────────────────────┐
                    │                    PULL REQUEST                           │
                    │                                                           │
┌─────────┐        │  ┌─────────┐    ┌─────────┐    ┌─────────────┐           │
│ Feature │───────▶│  │  Build  │───▶│  Tests  │───▶│ SonarCloud  │           │
│ Branch  │        │  │         │    │ (>70%)  │    │  Analysis   │           │
└─────────┘        │  └─────────┘    └─────────┘    └─────────────┘           │
                    │        │              │               │                   │
                    │        ▼              ▼               ▼                   │
                    │  ┌─────────────────────────────────────────┐             │
                    │  │         Status Checks (Required)         │             │
                    │  └─────────────────────────────────────────┘             │
                    └──────────────────────────────────────────────────────────┘
                                              │
                                              │ Merge (após aprovação)
                                              ▼
                    ┌──────────────────────────────────────────────────────────┐
                    │                      MAIN BRANCH                          │
                    │                                                           │
                    │  ┌─────────┐    ┌─────────┐    ┌─────────────┐           │
                    │  │  Build  │───▶│  Push   │───▶│   Deploy    │           │
                    │  │  Image  │    │  to ECR │    │   to ECS    │           │
                    │  └─────────┘    └─────────┘    └─────────────┘           │
                    │                                                           │
                    └──────────────────────────────────────────────────────────┘
```

---

## 8. Checklist Final

### Para Cada Repositório:

- [ ] Repositório criado no GitHub
- [ ] Branch `main` protegida
- [ ] Secrets configurados (`SONAR_TOKEN`, AWS credentials se aplicável)
- [ ] Variáveis de ambiente configuradas
- [ ] Projeto configurado no SonarCloud
- [ ] Quality Gate com 70% coverage mínimo
- [ ] Arquivo `sonar-project.properties` na raiz
- [ ] Workflows `.github/workflows/ci.yml` e `cd.yml` criados
- [ ] README.md atualizado

### Infraestrutura AWS (se aplicável):

- [ ] Repositórios ECR criados
- [ ] Cluster ECS criado
- [ ] Task Definitions criadas
- [ ] Serviços ECS criados
- [ ] IAM User com permissões corretas
- [ ] VPC e Security Groups configurados
- [ ] Load Balancer configurado (opcional)

### Testes Finais:

- [ ] Criar PR de teste e verificar CI
- [ ] Verificar análise do SonarCloud
- [ ] Fazer merge e verificar CD
- [ ] Verificar deploy (simulado ou AWS)

---

## Troubleshooting

### CI falhou no SonarCloud

1. Verifique se o `SONAR_TOKEN` está configurado
2. Verifique se o `sonar-project.properties` está correto
3. Verifique se a cobertura está >= 70%

### Deploy AWS falhou

1. Verifique as credenciais AWS nos secrets
2. Verifique se o repositório ECR existe
3. Verifique se o cluster/serviço ECS existe
4. Verifique os logs no CloudWatch

### Branch protection não funciona

1. Verifique se os status checks estão configurados com os nomes corretos
2. Os nomes devem corresponder aos `name:` dos jobs no workflow

---

## Contatos e Recursos

- [Documentação GitHub Actions](https://docs.github.com/en/actions)
- [Documentação SonarCloud](https://docs.sonarcloud.io/)
- [Documentação AWS ECS](https://docs.aws.amazon.com/ecs/)
- [Documentação .NET](https://docs.microsoft.com/dotnet/)
