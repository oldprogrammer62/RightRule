using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RightRule.Factories.ParserFactory;
using RightRule.Factories.TokenizerFactory;

namespace RightRule.ServiceRegister;

/// <summary>Enables parsing of expressions whose registered operator is adjacent to operands.</summary>
public static class CompactGrammarServiceCollectionExtensions
{
    public static IServiceCollection UseCompactGrammar(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.Replace(ServiceDescriptor.Scoped<ITokenizerFactory, CompactGrammarTokenizerFactory>());
        services.Replace(ServiceDescriptor.Scoped<IParserFactory, CompactGrammarParserFactory>());
        return services;
    }
}
