# 🧪 Guia Rápido de Testes

## 📊 Cobertura Atingida: **90.4%** na Camada Core ✅

## 🚀 Execução Rápida

### Windows (PowerShell)
```powershell
.\run-tests-with-coverage.ps1
```

### Linux/Mac (Bash)
```bash
./run-tests-with-coverage.sh
```

Esses scripts irão:
1. ✅ Executar todos os 156 testes (136 unitários + 20 BDD)
2. 📊 Gerar relatórios de cobertura
3. 📁 Criar relatório HTML interativo em `TestResults/CoverageReport/index.html`
4. 📝 Exibir sumário de cobertura no terminal

---

## 📋 Resumo dos Testes

| Microserviço       | Testes Unitários | Testes BDD | Total | Cobertura Core |
|--------------------|------------------|------------|-------|----------------|
| PagamentoService   | 65               | 20         | 85    | ~95%           |
| PedidoService      | 33               | 0          | 33    | ~96%           |
| ProdutoService     | 38               | 0          | 38    | ~99%           |
| **TOTAL**          | **136**          | **20**     | **156**| **90.4%**     |

---

## 📚 Documentação Completa

Para documentação detalhada sobre:
- Como executar testes individuais
- Como interpretar relatórios de cobertura
- Estrutura dos testes BDD
- Boas práticas seguidas
- Exemplos de código

👉 **Consulte: [TESTES-E-COBERTURA.md](TESTES-E-COBERTURA.md)**

---

## 🎯 Comandos Rápidos

### Executar todos os testes
```bash
dotnet test
```

### Executar testes de um serviço específico
```bash
cd Servicos/PagamentoService/Tests.Unit
dotnet test
```

### Executar testes BDD
```bash
cd Servicos/PagamentoService/Tests.BDD
dotnet test
```

### Visualizar relatório de cobertura
```bash
# Gere o relatório primeiro (use o script)
# Depois abra:

# Windows
start TestResults/CoverageReport/index.html

# Linux
xdg-open TestResults/CoverageReport/index.html

# Mac
open TestResults/CoverageReport/index.html
```

---

## 🛠️ Tecnologias

- **xUnit** - Framework de testes
- **Moq** - Biblioteca de mocking
- **FluentAssertions** - Assertions fluentes
- **Reqnroll** - Framework BDD (sucessor do SpecFlow)
- **Coverlet** - Cobertura de código
- **ReportGenerator** - Relatórios HTML de cobertura

---

## ✅ Status dos Testes

```
✅ PagamentoService.Tests.Unit:  65/65 testes passando
✅ PagamentoService.Tests.BDD:   20/20 testes passando
✅ PedidoService.Tests.Unit:     33/33 testes passando
✅ ProdutoService.Tests.Unit:    38/38 testes passando
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
✅ TOTAL: 156/156 testes passando (100%)
```

---

## 📁 Estrutura de Testes

```
Servicos/
├── PagamentoService/
│   ├── Tests.Unit/
│   │   ├── EntityTests/
│   │   │   ├── PagamentoTests.cs (24 testes)
│   │   │   └── ClienteTests.cs (21 testes)
│   │   └── UseCasesTests/
│   │       ├── PagamentoUseCasesTests.cs (14 testes)
│   │       └── ClienteUseCasesTests.cs (6 testes)
│   └── Tests.BDD/
│       ├── Features/ (3 features, 20 cenários)
│       ├── StepDefinitions/
│       └── Hooks/
├── PedidoService/
│   └── Tests.Unit/ (33 testes)
└── ProdutoService/
    └── Tests.Unit/ (38 testes)
```

---

**Última atualização**: 18/01/2026
**Meta de cobertura**: ≥ 80%
**Cobertura atingida**: **90.4%** ✅
