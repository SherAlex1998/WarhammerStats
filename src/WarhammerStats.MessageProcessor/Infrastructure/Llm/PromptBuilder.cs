using System.Text.Json.Nodes;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Infrastructure.Llm;

public static class PromptBuilder
{
    public static string BuildSystemPrompt(string template, ReferenceData referenceData)
    {
        var factionLines = referenceData.Factions.Select(faction => DictionaryLine(faction.Id, faction.Name, faction.Aliases));
        var systemLines = referenceData.Systems.Select(system => DictionaryLine(system.Id, system.Name, system.Aliases));

        return template
            .Replace("{{FACTIONS}}", string.Join("\n", factionLines))
            .Replace("{{SYSTEMS}}", string.Join("\n", systemLines));
    }

    public static string BuildUserPrompt(string messageText)
    {
        return $"Сообщение:\n{messageText}\nОтвет:";
    }

    public static JsonObject BuildSchema(ReferenceData referenceData)
    {
        var playerSchema = BuildPlayerSchema(referenceData.Factions.Select(faction => faction.Id));
        var registrationSchema = BuildRegistrationSchema(referenceData.Systems.Select(system => system.Id), playerSchema);

        return ObjectSchema(new JsonObject
        {
            ["registrations"] = ArrayOf(registrationSchema),
        });
    }

    private static JsonObject BuildRegistrationSchema(IEnumerable<string> systemIds, JsonObject playerSchema)
    {
        return ObjectSchema(new JsonObject
        {
            ["table"] = TypeOrNull("integer"),
            ["system"] = OneOfOrNull(systemIds),
            ["points"] = TypeOrNull("integer"),
            ["players"] = ArrayOf(playerSchema),
        });
    }

    private static JsonObject BuildPlayerSchema(IEnumerable<string> factionIds)
    {
        return ObjectSchema(new JsonObject
        {
            ["name"] = new JsonObject { ["type"] = "string" },
            ["side"] = new JsonObject { ["enum"] = new JsonArray(1, 2) },
            ["faction_quote"] = TypeOrNull("string"),
            ["faction"] = OneOfOrNull(factionIds),
        });
    }

    private static JsonObject ObjectSchema(JsonObject properties)
    {
        var required = new JsonArray();
        foreach (var property in properties)
        {
            required.Add(property.Key);
        }

        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = required,
            ["additionalProperties"] = false,
        };
    }

    private static JsonObject ArrayOf(JsonObject itemSchema)
    {
        return new JsonObject { ["type"] = "array", ["items"] = itemSchema };
    }

    private static JsonObject TypeOrNull(string type)
    {
        return new JsonObject
        {
            ["anyOf"] = new JsonArray(
                new JsonObject { ["type"] = type },
                new JsonObject { ["type"] = "null" }),
        };
    }

    private static JsonObject OneOfOrNull(IEnumerable<string> values)
    {
        var allowed = new JsonArray();
        foreach (var value in values)
        {
            allowed.Add(value);
        }
        allowed.Add(null);

        return new JsonObject { ["enum"] = allowed };
    }

    private static string DictionaryLine(string id, string name, List<string> aliases)
    {
        return $"- {id}: {name}; {string.Join(", ", aliases)}";
    }
}
