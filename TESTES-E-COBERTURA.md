# Testes e Cobertura de Código

## Resumo

| Serviço | Testes Unit | Testes BDD | Total | Cobertura Core |
|---------|-------------|------------|-------|----------------|
| PagamentoService | 65 | 20 | 85 | 95% |
| PedidoService | 33 | - | 33 | 96% |
| ProdutoService | 38 | - | 38 | 99% |
| **Total** | **136** | **20** | **156** | **90%+** |

## Tecnologias

- **xUnit** - Framework de testes
- **Moq** - Mocking
- **FluentAssertions** - Assertions
- **Reqnroll** - BDD (PagamentoService)
- **Coverlet** - Cobertura de código
- **ReportGenerator** - Relatórios HTML de cobertura

## Executar Testes

### Todos os testes com cobertura

```bash
# Linux/Mac
./run-tests-with-coverage.sh

# Windows
.\run-tests-with-coverage.ps1
```

### Testes específicos

```bash
# PedidoService
cd "Versao Microservicos/Servicos/PedidoService"
dotnet test Tests.Unit/Tests.Unit.csproj

# ProdutoService
cd "Versao Microservicos/Servicos/ProdutoService"
dotnet test Tests.Unit/Tests.Unit.csproj

# PagamentoService (Unit + BDD)
cd "Versao Microservicos/Servicos/PagamentoService"
dotnet test Tests.Unit/Tests.Unit.csproj
dotnet test Tests.BDD/Tests.BDD.csproj
```

## Gerar Relatório de Cobertura

### 1. Instalar ReportGenerator

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

### 2. Executar testes com cobertura

```bash
cd "Versao Microservicos/Servicos/PedidoService"
dotnet test Tests.Unit/Tests.Unit.csproj \
  --collect:"XPlat Code Coverage" \
  --results-directory ./coverage
```

### 3. Gerar relatório HTML

```bash
reportgenerator \
  -reports:"coverage/**/coverage.cobertura.xml" \
  -targetdir:"coverage/report" \
  -reporttypes:Html
```

### 4. Abrir relatório

```bash
# Linux
xdg-open coverage/report/index.html

# Mac
open coverage/report/index.html

# Windows
start coverage/report/index.html
```

### Comando completo (todos os serviços)

```bash
cd "Versao Microservicos"

# Executar testes com cobertura
dotnet test Servicos/PedidoService/Tests.Unit/Tests.Unit.csproj \
  --collect:"XPlat Code Coverage" --results-directory ./coverage/pedido

dotnet test Servicos/ProdutoService/Tests.Unit/Tests.Unit.csproj \
  --collect:"XPlat Code Coverage" --results-directory ./coverage/produto

dotnet test Servicos/PagamentoService/Tests.Unit/Tests.Unit.csproj \
  --collect:"XPlat Code Coverage" --results-directory ./coverage/pagamento

# Gerar relatório consolidado
reportgenerator \
  -reports:"coverage/**/coverage.cobertura.xml" \
  -targetdir:"coverage/report" \
  -reporttypes:Html
```

## Estrutura dos Testes

```
Servicos/
├── PedidoService/Tests.Unit/
│   ├── EntityTests/PedidoTests.cs
│   └── UseCasesTests/PedidoUseCasesTests.cs
│
├── ProdutoService/Tests.Unit/
│   ├── EntityTests/ProdutoTests.cs
│   └── UseCasesTests/ProdutoUseCasesTests.cs
│
└── PagamentoService/
    ├── Tests.Unit/
    │   ├── EntityTests/
    │   └── UseCasesTests/
    └── Tests.BDD/
        ├── Features/*.feature
        └── StepDefinitions/
```

## Padrões Utilizados

- **Arrange-Act-Assert (AAA)** - Organização dos testes unitários
- **Given-When-Then** - Cenários BDD
- **Mocking de repositórios** - Isolamento de dependências
- **Testes de entidade** - Validação de regras de domínio
- **Testes de use cases** - Validação de fluxos de negócio
