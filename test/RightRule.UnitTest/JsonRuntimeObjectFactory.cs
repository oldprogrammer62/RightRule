using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RightRule_Developer;

/// <summary>Builds CLR objects with public properties from JSON objects.</summary>
internal static class JsonRuntimeObjectFactory
{
    private static readonly AssemblyBuilder DynamicAssembly = AssemblyBuilder.DefineDynamicAssembly(
        new AssemblyName("RightRuleDeveloper.JsonDataObjects"), AssemblyBuilderAccess.Run);
    private static readonly ModuleBuilder DynamicModule = DynamicAssembly.DefineDynamicModule("JsonDataObjects");
    private static readonly ConcurrentDictionary<string, Type> Types = new(StringComparer.Ordinal);
    private static readonly object EmitLock = new();

    public static object Create(JsonElement json)
    {
        if (json.ValueKind != JsonValueKind.Object)
            throw new ArgumentException("A runtime data object must be created from a JSON object.", nameof(json));

        var properties = json.EnumerateObject()
            .Where(property => !string.Equals(property.Name, "$type", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var typeName = json.TryGetProperty("$type", out var typeElement) && typeElement.ValueKind == JsonValueKind.String
            ? typeElement.GetString()
            : null;
        var signature = (typeName ?? "JsonObject") + "\0" + string.Join("\0", properties.Select(property => property.Name));
        var runtimeType = Types.GetOrAdd(signature, _ => DefineType(typeName, signature, properties.Select(property => property.Name).ToArray()));
        var instance = Activator.CreateInstance(runtimeType)!;
        foreach (var property in properties)
            runtimeType.GetProperty(property.Name, BindingFlags.Instance | BindingFlags.Public)!
                .SetValue(instance, ConvertValue(property.Value));
        return instance;
    }

    private static Type DefineType(string? requestedName, string signature, string[] propertyNames)
    {
        lock (EmitLock)
        {
            var stem = string.IsNullOrWhiteSpace(requestedName) ? "JsonObject" : new string(requestedName.Where(char.IsLetterOrDigit).ToArray());
            if (string.IsNullOrWhiteSpace(stem)) stem = "JsonObject";
            var generatedName = DynamicModule.GetType(stem, throwOnError: false, ignoreCase: false) == null
                ? stem
                : $"{stem}_{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(signature)))[..12]}";
            var builder = DynamicModule.DefineType(generatedName,
                TypeAttributes.Public | TypeAttributes.Class | TypeAttributes.Sealed);
            builder.DefineDefaultConstructor(MethodAttributes.Public);
            foreach (var propertyName in propertyNames)
            {
                var field = builder.DefineField($"_{Guid.NewGuid():N}", typeof(object), FieldAttributes.Private);
                var property = builder.DefineProperty(propertyName, PropertyAttributes.None, typeof(object), Type.EmptyTypes);
                var getter = builder.DefineMethod($"get_{propertyName}", MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, typeof(object), Type.EmptyTypes);
                var getterIl = getter.GetILGenerator();
                getterIl.Emit(OpCodes.Ldarg_0);
                getterIl.Emit(OpCodes.Ldfld, field);
                getterIl.Emit(OpCodes.Ret);
                var setter = builder.DefineMethod($"set_{propertyName}", MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, null, [typeof(object)]);
                var setterIl = setter.GetILGenerator();
                setterIl.Emit(OpCodes.Ldarg_0);
                setterIl.Emit(OpCodes.Ldarg_1);
                setterIl.Emit(OpCodes.Stfld, field);
                setterIl.Emit(OpCodes.Ret);
                property.SetGetMethod(getter);
                property.SetSetMethod(setter);
            }
            return builder.CreateType()!;
        }
    }

    private static object? ConvertValue(JsonElement json) => json.ValueKind switch
    {
        JsonValueKind.Object => Create(json),
        JsonValueKind.Array => json.EnumerateArray().Select(ConvertValue).ToArray(),
        JsonValueKind.String => json.GetString(),
        JsonValueKind.Number => json.TryGetInt64(out var integer) ? integer : json.GetDouble(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Null => null,
        _ => json.ToString()
    };
}
