using Microsoft.Extensions.DependencyInjection;
using RightRule.DataAdaptors;
using RightRule.DataAdaptors.DataAdaptorLibrary;
using RightRule.DataServices;
using RightRule.DataServices.DataLoader;
using RightRule.DataServices.DataSerializer;
using RightRule.DataServices.DataValidator;
using RightRule.DataTransformer;
using RightRule.Factories.DataLoaderFactory;
using RightRule.Factories.ParserFactory;
using RightRule.Factories.RuleLoaderFactory;
using RightRule.Factories.TokenizerFactory;
using RightRule.LanguageProcessor.Evaluator;
using RightRule.LanguageProcessor.Interpreter;
using RightRule.LanguageProcessor.Parser;
using RightRule.LanguageProcessor.StatementBuilder;
using RightRule.LanguageProcessor.SyntaxChecker;
using RightRule.LanguageProcessor.Tokenizer;
using RightRule.OperatorServices;
using RightRule.OperatorServices.OperatorLoader.CustomOperators;
using RightRule.OperatorServices.OperatorLoader.DefaultOperators;
using RightRule.RightRuleService;
using RightRule.RightRuleSession;
using RightRule.RuleServices;
using RightRule.RuleServices.DefaultRuleRegistration;
using RightRule.RuleServices.RuleApplication;
using RightRule.RuleServices.RuleLoader;
using RightRule.RuleServices.RuleParsingService;
using RightRule.RuleServices.Rules;
using RightRule.RuleServices.RuleSerializer;
using RightRule.RuleServices.RuleValidation;

namespace RightRule.ServiceRegister;

internal sealed class ServiceRegister
{
    internal static IServiceCollection RegisterServices(IServiceCollection services)
    {
        if (services is null)
        {
            services = new ServiceCollection();
        }

        services.AddLogging();

        services.AddScoped<IRightRuleSession>(sp => new RightRuleSession.RightRuleSession(sp, ownsServiceProvider: false));

        services.AddScoped<IRightRuleService, RightRuleService.RightRuleService>();

        // Expects statement elements to be separated by spaces, e.g. "a = b"
        // services.AddScoped<ITokenizerFactory, TokenizerFactory>();
        // services.AddScoped<ITokenizer, Tokenizer>();

        // Expects statement elements can be adjacent, e.g. "a=b"
        services.AddScoped<ITokenizerFactory, CompactGrammarTokenizerFactory>();
        services.AddScoped<ITokenizer, CompactGrammarTokenizer>();

        services.AddScoped<IParserFactory, ParserFactory>();
        services.AddScoped<IParser, Parser>();
        services.AddScoped<IParseRuleService, ParseRuleService>();

        services.AddScoped<IInterpreter, Interpreter>();
        services.AddScoped<IEvaluator, Evaluator>();

        services.AddScoped<IStatementBuilder, StatementBuilder>();
        services.AddScoped<IStatementSyntaxChecker, StatementSyntaxChecker>();

        services.AddScoped<IRuleService, RuleService>();
        services.AddScoped<IRegisteredRules, RegisteredRules>();
        services.AddScoped<IDefaultRuleRegister, DefaultRuleRegister>();
        services.AddScoped<IRuleLoaderFactory, RuleLoaderFactory>();
        services.AddScoped<IRuleLoaderService, RuleLoaderService>();
        services.AddScoped<IRuleApplicationService, RuleApplicationService>();
        services.AddScoped<IRuleValidationService, RuleValidationService>();
        services.AddScoped<IApplyFirstRuleService, ApplyFirstRuleService>();
        services.AddScoped<IApplyAnyRulesService, ApplyAnyRulesService>();
        services.AddScoped<IApplyAllRulesService, ApplyAllRulesService>();
        services.AddScoped<IRuleSerializerService, RuleSerializerService>();

        services.AddScoped<IOperatorService, OperatorService>();
        services.AddScoped<ICustomOperatorLoader, CustomOperatorLoader>();
        services.AddScoped<IDefaultOperatorLoader, DefaultOperatorLoader>();

        services.AddScoped<IDataService, DataService>();
        services.AddScoped<IDataAdaptorLibraryManager, DataAdaptorLibraryManager>();
        services.AddScoped<IDataAdaptorService, DataAdaptorService>();
        services.AddScoped<IDataValidatorService, DataValidatorService>();
        services.AddScoped<IDataLoaderFactory, DataLoaderFactory>();
        services.AddScoped<IDataLoaderService, DataLoaderService>();
        services.AddScoped<IDataSerializerService, DataSerializerService>();

        services.AddScoped<IInterpolatorService, InterpolatorService>();
        services.AddScoped<IInterpolate, StringInterpolator>();

        return services;
    }
}
