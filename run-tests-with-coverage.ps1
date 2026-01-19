# Script PowerShell para executar todos os testes com cobertura de código
# Autor: Claude Sonnet 4.5
# Data: 18/01/2026

Write-Host "====================================" -ForegroundColor Cyan
Write-Host "Tech-Challenge Microservicos" -ForegroundColor Cyan
Write-Host "Executando Testes com Cobertura" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host ""

# Limpar resultados anteriores
Write-Host "Limpando resultados anteriores..." -ForegroundColor Yellow
if (Test-Path "TestResults") {
    Remove-Item -Recurse -Force "TestResults"
}

# Executar testes PagamentoService - Unitários
Write-Host ""
Write-Host "====================================" -ForegroundColor Green
Write-Host "PagamentoService - Testes Unitários" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green
Push-Location "Servicos/PagamentoService/Tests.Unit"
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/PagamentoService"
Pop-Location

# Executar testes PagamentoService - BDD
Write-Host ""
Write-Host "====================================" -ForegroundColor Green
Write-Host "PagamentoService - Testes BDD" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green
Push-Location "Servicos/PagamentoService/Tests.BDD"
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/PagamentoService-BDD"
Pop-Location

# Executar testes PedidoService
Write-Host ""
Write-Host "====================================" -ForegroundColor Green
Write-Host "PedidoService - Testes Unitários" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green
Push-Location "Servicos/PedidoService/Tests.Unit"
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/PedidoService"
Pop-Location

# Executar testes ProdutoService
Write-Host ""
Write-Host "====================================" -ForegroundColor Green
Write-Host "ProdutoService - Testes Unitários" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green
Push-Location "Servicos/ProdutoService/Tests.Unit"
dotnet test --collect:"XPlat Code Coverage" --results-directory "../../../TestResults/ProdutoService"
Pop-Location

# Gerar relatório consolidado
Write-Host ""
Write-Host "====================================" -ForegroundColor Magenta
Write-Host "Gerando Relatório de Cobertura" -ForegroundColor Magenta
Write-Host "====================================" -ForegroundColor Magenta

# Verificar se ReportGenerator está instalado
$reportGeneratorInstalled = Get-Command reportgenerator -ErrorAction SilentlyContinue
if (-not $reportGeneratorInstalled) {
    Write-Host "ReportGenerator não encontrado. Instalando..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-reportgenerator-globaltool
}

reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:"TestResults/CoverageReport" -reporttypes:"Html;Cobertura;TextSummary"

# Exibir sumário
Write-Host ""
Write-Host "====================================" -ForegroundColor Cyan
Write-Host "SUMÁRIO DE COBERTURA" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Get-Content "TestResults/CoverageReport/Summary.txt"

# Abrir relatório HTML
Write-Host ""
Write-Host "====================================" -ForegroundColor Green
Write-Host "CONCLUÍDO!" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green
Write-Host ""
Write-Host "Relatório HTML gerado em: TestResults/CoverageReport/index.html" -ForegroundColor White
Write-Host ""
$openReport = Read-Host "Deseja abrir o relatório HTML agora? (S/N)"

if ($openReport -eq "S" -or $openReport -eq "s") {
    Start-Process "TestResults/CoverageReport/index.html"
}

Write-Host ""
Write-Host "Pressione qualquer tecla para sair..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
