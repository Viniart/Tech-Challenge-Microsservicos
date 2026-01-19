using Reqnroll;

namespace PagamentoService.Tests.BDD.Hooks;

[Binding]
public class TestHooks
{
    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        // Configuração global antes de todos os testes
        Console.WriteLine("=== Iniciando execução dos testes BDD ===");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        // Limpeza global após todos os testes
        Console.WriteLine("=== Finalizando execução dos testes BDD ===");
    }

    [BeforeScenario]
    public void BeforeScenario(ScenarioContext scenarioContext)
    {
        // Configuração antes de cada cenário
        Console.WriteLine($"Iniciando cenário: {scenarioContext.ScenarioInfo.Title}");
    }

    [AfterScenario]
    public void AfterScenario(ScenarioContext scenarioContext)
    {
        // Limpeza após cada cenário
        var status = scenarioContext.ScenarioExecutionStatus;
        Console.WriteLine($"Cenário '{scenarioContext.ScenarioInfo.Title}' finalizado com status: {status}");

        if (scenarioContext.TestError != null)
        {
            Console.WriteLine($"Erro: {scenarioContext.TestError.Message}");
            if (scenarioContext.TestError.StackTrace != null)
            {
                Console.WriteLine($"StackTrace: {scenarioContext.TestError.StackTrace}");
            }
        }
    }

    [BeforeFeature]
    public static void BeforeFeature(FeatureContext featureContext)
    {
        // Configuração antes de cada feature
        Console.WriteLine($"\n=== Feature: {featureContext.FeatureInfo.Title} ===");
    }

    [AfterFeature]
    public static void AfterFeature(FeatureContext featureContext)
    {
        // Limpeza após cada feature
        Console.WriteLine($"=== Feature '{featureContext.FeatureInfo.Title}' concluída ===\n");
    }

    [BeforeStep]
    public void BeforeStep(ScenarioContext scenarioContext)
    {
        // Executado antes de cada step
        // Útil para logging detalhado se necessário
    }

    [AfterStep]
    public void AfterStep(ScenarioContext scenarioContext)
    {
        // Executado após cada step
        if (scenarioContext.TestError != null)
        {
            Console.WriteLine($"Step falhou: {scenarioContext.StepContext.StepInfo.Text}");
        }
    }
}
