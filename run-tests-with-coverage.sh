#!/bin/bash
# Script Bash para executar todos os testes com cobertura de código
# Autor: Claude Sonnet 4.5
# Data: 18/01/2026

# Cores para output
GREEN='\033[0;32m'
CYAN='\033[0;36m'
YELLOW='\033[1;33m'
MAGENTA='\033[0;35m'
NC='\033[0m' # No Color

echo -e "${CYAN}===================================="
echo -e "Tech-Challenge Microservicos"
echo -e "Executando Testes com Cobertura"
echo -e "====================================${NC}"
echo ""

# Limpar resultados anteriores
echo -e "${YELLOW}Limpando resultados anteriores...${NC}"
rm -rf TestResults

# Executar testes PagamentoService - Unitários
echo ""
echo -e "${GREEN}===================================="
echo -e "PagamentoService - Testes Unitários"
echo -e "====================================${NC}"
cd Servicos/PagamentoService/Tests.Unit
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/PagamentoService"
cd ../../..

# Executar testes PagamentoService - BDD
echo ""
echo -e "${GREEN}===================================="
echo -e "PagamentoService - Testes BDD"
echo -e "====================================${NC}"
cd Servicos/PagamentoService/Tests.BDD
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/PagamentoService-BDD"
cd ../../..

# Executar testes PedidoService
echo ""
echo -e "${GREEN}===================================="
echo -e "PedidoService - Testes Unitários"
echo -e "====================================${NC}"
cd Servicos/PedidoService/Tests.Unit
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/PedidoService"
cd ../../..

# Executar testes ProdutoService
echo ""
echo -e "${GREEN}===================================="
echo -e "ProdutoService - Testes Unitários"
echo -e "====================================${NC}"
cd Servicos/ProdutoService/Tests.Unit
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/ProdutoService"
cd ../../..

# Gerar relatório consolidado
echo ""
echo -e "${MAGENTA}===================================="
echo -e "Gerando Relatório de Cobertura"
echo -e "====================================${NC}"

# Verificar se ReportGenerator está instalado
if ! command -v reportgenerator &> /dev/null
then
    echo -e "${YELLOW}ReportGenerator não encontrado. Instalando...${NC}"
    dotnet tool install --global dotnet-reportgenerator-globaltool
fi

reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:"TestResults/CoverageReport" -reporttypes:"Html;Cobertura;TextSummary"

# Exibir sumário
echo ""
echo -e "${CYAN}===================================="
echo -e "SUMÁRIO DE COBERTURA"
echo -e "====================================${NC}"
cat TestResults/CoverageReport/Summary.txt

# Informar sobre o relatório
echo ""
echo -e "${GREEN}===================================="
echo -e "CONCLUÍDO!"
echo -e "====================================${NC}"
echo ""
echo -e "Relatório HTML gerado em: TestResults/CoverageReport/index.html"
echo ""
echo -e "Para abrir o relatório, execute:"
echo -e "${YELLOW}  xdg-open TestResults/CoverageReport/index.html${NC}  (Linux)"
echo -e "${YELLOW}  open TestResults/CoverageReport/index.html${NC}      (Mac)"
echo ""
