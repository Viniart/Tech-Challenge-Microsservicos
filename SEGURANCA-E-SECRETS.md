# Segurança e Gerenciamento de Secrets

Este documento descreve todos os secrets identificados no projeto e como gerenciá-los corretamente antes de enviar para o GitHub.

## Resumo de Secrets Encontrados

| Tipo | Quantidade | Risco |
|------|------------|-------|
| Senhas de Banco de Dados | 13+ | ALTO |
| Tokens de API (MercadoPago) | 4 | ALTO |
| Credenciais MongoDB | 4 | ALTO |
| Credenciais RabbitMQ | 9 | MÉDIO |
| AWS Credentials (referências) | 6 | MÉDIO |

---

## Secrets por Arquivo

### 1. Arquivo `.env` (RAIZ)

**Risco: ALTO**

```env
# ANTES (EXPOSTO)
SA_PASSWORD=SenhaBanco!123

# DEPOIS (SEGURO)
SA_PASSWORD=${SA_PASSWORD}
```

**Ação:** Este arquivo NÃO deve ir para o GitHub. Adicione ao `.gitignore`.

---

### 2. Docker Compose - Microserviços

**Arquivo:** `Versao Microservicos/docker-compose.microservices.yml`

| Linha | Secret | Valor Exposto |
|-------|--------|---------------|
| 9-10 | MongoDB | `admin:admin123` |
| 29 | SQL Server | `SenhaBanco!123` |
| 50-51 | RabbitMQ | `guest:guest` |
| 73 | MongoDB Connection | `mongodb://admin:admin123@...` |
| 99, 123 | SQL Connection | `Password=SenhaBanco!123` |
| 127 | MercadoPago | `TEST_ACCESS_TOKEN` |

**Ação:** Usar variáveis de ambiente ou arquivo `.env` externo.

---

### 3. Kubernetes Secrets

**Arquivo:** `Versao Microservicos/k8s-microservices/02-secrets.yaml`

| Linha | Secret | Valor Exposto |
|-------|--------|---------------|
| 9 | SA Password | `SenhaBanco!123` |
| 12, 15 | Connection Strings | Contém senha |
| 18-20 | MongoDB | `admin:SenhaMongo!123` |
| 23-24 | RabbitMQ | `guest:guest` |
| 27 | MercadoPago | Token real exposto |

**Ação:** Usar Sealed Secrets, External Secrets Operator ou gerenciamento via CI/CD.

---

### 4. appsettings.json dos Serviços

**Arquivos afetados:**
- `Servicos/ProdutoService/Api/appsettings.json`
- `Servicos/PagamentoService/Api/appsettings.json`
- `Servicos/PedidoService/Api/appsettings.json`

**Ação:** Remover senhas e usar configuração por ambiente.

---

### 5. Token MercadoPago (CRÍTICO)

**Arquivos com token REAL exposto:**
- `Versao Monolito/k8s/02-secrets.yaml`
- `Versao Monolito/Mercado Pago/appsettings.Development.json`
- `Versao Microservicos/k8s-microservices/02-secrets.yaml`

**Token:** `APP_USR-3698138688763964-072810-136d05f8ac520520005809c288622842-2578627266`

**AÇÃO IMEDIATA:** Revogar este token no painel do MercadoPago e gerar um novo.

---

## Solução Recomendada

### Passo 1: Atualizar .gitignore

Adicione as seguintes linhas ao `.gitignore`:

```gitignore
# Secrets e configurações sensíveis
.env
.env.*
*.local
appsettings.Development.json
appsettings.Production.json
**/secrets.yaml
**/02-secrets.yaml

# User Secrets do .NET
secrets.json
```

### Passo 2: Criar arquivo .env.example

Crie um arquivo `.env.example` com placeholders:

```env
# Banco de Dados
SA_PASSWORD=<SUA_SENHA_SQL_SERVER>
MONGO_PASSWORD=<SUA_SENHA_MONGODB>

# Mensageria
RABBITMQ_USER=<SEU_USUARIO>
RABBITMQ_PASSWORD=<SUA_SENHA>

# APIs Externas
MERCADOPAGO_ACCESS_TOKEN=<SEU_TOKEN_MERCADOPAGO>

# AWS (para CI/CD)
AWS_ACCESS_KEY_ID=<SUA_ACCESS_KEY>
AWS_SECRET_ACCESS_KEY=<SUA_SECRET_KEY>
AWS_REGION=us-east-1
```

### Passo 3: Atualizar docker-compose.microservices.yml

```yaml
services:
  mongodb:
    environment:
      MONGO_INITDB_ROOT_USERNAME: ${MONGO_USER:-admin}
      MONGO_INITDB_ROOT_PASSWORD: ${MONGO_PASSWORD}

  sqlserver:
    environment:
      SA_PASSWORD: ${SA_PASSWORD}

  rabbitmq:
    environment:
      RABBITMQ_DEFAULT_USER: ${RABBITMQ_USER:-guest}
      RABBITMQ_DEFAULT_PASS: ${RABBITMQ_PASSWORD}

  pedido-service:
    environment:
      MongoDb__ConnectionString: "mongodb://${MONGO_USER}:${MONGO_PASSWORD}@mongodb:27017"

  produto-service:
    environment:
      ConnectionStrings__ProdutosDb: "Server=sqlserver;Database=ProdutosDb;User ID=sa;Password=${SA_PASSWORD};TrustServerCertificate=True;"

  pagamento-service:
    environment:
      ConnectionStrings__PagamentosDb: "Server=sqlserver;Database=PagamentosDb;User ID=sa;Password=${SA_PASSWORD};TrustServerCertificate=True;"
      MercadoPago__AccessToken: ${MERCADOPAGO_ACCESS_TOKEN}
```

### Passo 4: Atualizar Kubernetes Secrets

**Opção A: Usar kubectl create secret**

```bash
# Criar secrets via linha de comando (não vai para o repo)
kubectl create secret generic tech-challenge-secrets \
  --from-literal=sa_password='SuaSenhaSegura123!' \
  --from-literal=mongodb_password='SuaSenhaMongo123!' \
  --from-literal=rabbitmq_password='SuaSenhaRabbit123!' \
  --from-literal=mercadopago_token='SEU_TOKEN_AQUI' \
  -n techchallenge
```

**Opção B: Usar Sealed Secrets (Recomendado para GitOps)**

```bash
# Instalar Sealed Secrets no cluster
kubectl apply -f https://github.com/bitnami-labs/sealed-secrets/releases/download/v0.24.0/controller.yaml

# Criar sealed secret
kubeseal --format yaml < secrets.yaml > sealed-secrets.yaml
```

**Opção C: Arquivo secrets.yaml como TEMPLATE**

Renomeie para `02-secrets.yaml.template`:

```yaml
apiVersion: v1
kind: Secret
metadata:
  name: tech-challenge-secrets
  namespace: techchallenge
type: Opaque
stringData:
  sa_password: "${SA_PASSWORD}"
  mongodb_password: "${MONGO_PASSWORD}"
  rabbitmq_password: "${RABBITMQ_PASSWORD}"
  mercadopago_access_token: "${MERCADOPAGO_ACCESS_TOKEN}"
```

### Passo 5: Configurar GitHub Secrets

No repositório GitHub, vá em **Settings > Secrets and variables > Actions** e adicione:

| Secret Name | Descrição |
|-------------|-----------|
| `SA_PASSWORD` | Senha do SQL Server |
| `MONGO_PASSWORD` | Senha do MongoDB |
| `RABBITMQ_PASSWORD` | Senha do RabbitMQ |
| `MERCADOPAGO_ACCESS_TOKEN` | Token do MercadoPago |
| `SONAR_TOKEN` | Token do SonarCloud |
| `AWS_ACCESS_KEY_ID` | Access Key da AWS |
| `AWS_SECRET_ACCESS_KEY` | Secret Key da AWS |

### Passo 6: Atualizar appsettings.json

Remova senhas e use apenas placeholders:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDb;User ID=sa;Password=;TrustServerCertificate=True;"
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Username": "",
    "Password": ""
  },
  "MercadoPago": {
    "AccessToken": ""
  }
}
```

As senhas reais devem vir de:
- Variáveis de ambiente
- User Secrets do .NET (desenvolvimento)
- Azure Key Vault / AWS Secrets Manager (produção)

---

## User Secrets do .NET (Desenvolvimento Local)

Para desenvolvimento local, use o User Secrets do .NET:

```bash
# Inicializar user secrets
cd Servicos/PagamentoService/Api
dotnet user-secrets init

# Definir secrets
dotnet user-secrets set "ConnectionStrings:PagamentosDb" "Server=localhost;Database=PagamentosDb;User ID=sa;Password=SuaSenhaLocal;TrustServerCertificate=True;"
dotnet user-secrets set "MercadoPago:AccessToken" "SEU_TOKEN_LOCAL"
```

---

## Checklist Antes de Enviar para o GitHub

- [ ] Arquivo `.env` adicionado ao `.gitignore`
- [ ] Arquivo `.env.example` criado com placeholders
- [ ] Senhas removidas do `docker-compose.yml`
- [ ] Arquivo `secrets.yaml` removido ou convertido para template
- [ ] Senhas removidas de todos os `appsettings.json`
- [ ] Token MercadoPago revogado e novo token gerado
- [ ] GitHub Secrets configurados no repositório
- [ ] Histórico do Git limpo (se secrets já foram commitados)

---

## Limpar Histórico do Git (Se Necessário)

Se secrets já foram commitados, use o BFG Repo-Cleaner:

```bash
# Instalar BFG
brew install bfg  # Mac
# ou baixar de https://rtyley.github.io/bfg-repo-cleaner/

# Criar arquivo com secrets para remover
echo "SenhaBanco!123" >> secrets-to-remove.txt
echo "APP_USR-3698138688763964-072810-136d05f8ac520520005809c288622842-2578627266" >> secrets-to-remove.txt

# Limpar histórico
bfg --replace-text secrets-to-remove.txt

# Forçar garbage collection
git reflog expire --expire=now --all && git gc --prune=now --aggressive

# Force push (CUIDADO!)
git push --force
```

---

## Ferramentas Recomendadas

| Ferramenta | Propósito |
|------------|-----------|
| [git-secrets](https://github.com/awslabs/git-secrets) | Prevenir commits com secrets |
| [truffleHog](https://github.com/trufflesecurity/trufflehog) | Escanear repositório por secrets |
| [gitleaks](https://github.com/gitleaks/gitleaks) | Detectar secrets em código |
| [pre-commit](https://pre-commit.com/) | Hooks de pré-commit |
| [Sealed Secrets](https://github.com/bitnami-labs/sealed-secrets) | Secrets seguros para Kubernetes |
| [SOPS](https://github.com/getsops/sops) | Encriptar arquivos de configuração |

---

## Configurar Pre-commit Hook

Adicione ao `.git/hooks/pre-commit`:

```bash
#!/bin/bash

# Verificar por padrões de secrets comuns
if git diff --cached --name-only | xargs grep -l -E "(password|secret|token|key).*=.*['\"][^'\"]+['\"]" 2>/dev/null; then
    echo "ERRO: Possível secret detectado no commit!"
    echo "Verifique os arquivos acima antes de commitar."
    exit 1
fi

exit 0
```

Torne executável:
```bash
chmod +x .git/hooks/pre-commit
```

---

## Resumo das Ações Necessárias

1. **URGENTE:** Revogar token MercadoPago exposto
2. **ANTES DO PUSH:** Atualizar `.gitignore`
3. **ANTES DO PUSH:** Remover senhas dos arquivos de configuração
4. **ANTES DO PUSH:** Converter secrets.yaml para template
5. **CONFIGURAR:** GitHub Secrets para CI/CD
6. **OPCIONAL:** Limpar histórico do Git se já commitou secrets
