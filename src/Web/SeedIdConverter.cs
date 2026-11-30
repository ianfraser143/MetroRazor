using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace BlazorApp.Infrastructure.Services;

public sealed class SeedIdConverter
{
    private readonly string[] _ignoredFields =
    [
        "warehouseid",
        "dispatch_id"
    ];

    private readonly Dictionary<string, string> _idMap = new();

    private readonly HashSet<string> _usedIds = [];

    private static readonly Regex ObjectIdLikeRegex =
        new(
            @"^[A-Za-z0-9]{24}$",
            RegexOptions.Compiled);

    private readonly JsonSerializerOptions _jsonOptions =
        new()
        {
            WriteIndented = true,
            MaxDepth = 0
        };

    private readonly string _seedFolder;

    public SeedIdConverter(IWebHostEnvironment environment)
    {
        _seedFolder =
            Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    "..",
                    "Domain",
                    "BlazorApp.Domain",
                    "seedJson"));

        if (!Directory.Exists(_seedFolder))
        {
            throw new DirectoryNotFoundException(
                $"Seed folder not found: {_seedFolder}");
        }
    }

    public async Task ProcessAsync()
    {
        string mappingFile =
            Path.Combine(
                _seedFolder,
                "id_mapping.json");

        await LoadMappingsAsync(mappingFile);

        var files =
            Directory
                .GetFiles(
                    _seedFolder,
                    "*.json",
                    SearchOption.TopDirectoryOnly)
                .Where(
                    f =>
                        !string.Equals(
                            Path.GetFileName(f),
                            "id_mapping.json",
                            StringComparison.OrdinalIgnoreCase));

        foreach (var file in files)
        {
            Console.WriteLine(
                $"Processing {Path.GetFileName(file)}...");

            try
            {
                string jsonText =
                    await File.ReadAllTextAsync(file);

                JsonNode? root =
                    JsonNode.Parse(jsonText);

                if (root is null)
                {
                    Console.WriteLine(
                        "  SKIPPED (empty json)");

                    continue;
                }

                ProcessNode(root);

                await File.WriteAllTextAsync(
                    file,
                    root.ToJsonString(_jsonOptions));

                Console.WriteLine("  SUCCESS");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"  FAILED: {Path.GetFileName(file)}");

                Console.WriteLine(
                    $"  {ex}");
            }
        }

        await SaveMappingsAsync(mappingFile);

        Console.WriteLine();
        Console.WriteLine("Completed.");
        Console.WriteLine($"Mappings: {_idMap.Count}");
    }

    private async Task LoadMappingsAsync(
        string mappingFile)
    {
        if (!File.Exists(mappingFile))
        {
            return;
        }

        try
        {
            var existing =
                JsonSerializer.Deserialize<
                    Dictionary<string, string>>(
                    await File.ReadAllTextAsync(
                        mappingFile));

            if (existing == null)
            {
                return;
            }

            foreach (var kvp in existing)
            {
                _idMap[kvp.Key] = kvp.Value;
                _usedIds.Add(kvp.Value);
            }

            Console.WriteLine(
                $"Loaded {_idMap.Count} mappings.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unable to load mappings: {ex.Message}");
        }
    }

    private async Task SaveMappingsAsync(
        string mappingFile)
    {
        string json =
            JsonSerializer.Serialize(
                _idMap,
                _jsonOptions);

        await File.WriteAllTextAsync(
            mappingFile,
            json);
    }

    private string NewMongoObjectId()
    {
        while (true)
        {
            Span<byte> bytes = stackalloc byte[12];

            RandomNumberGenerator.Fill(bytes);

            string id =
                Convert
                    .ToHexString(bytes)
                    .ToLowerInvariant();

            if (_usedIds.Add(id))
            {
                return id;
            }
        }
    }

    private string GetMappedId(
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return NewMongoObjectId();
        }

        if (_idMap.TryGetValue(
                value,
                out string? mapped))
        {
            return mapped;
        }

        string newId =
            NewMongoObjectId();

        _idMap[value] = newId;

        return newId;
    }

    private static bool LooksLikeObjectId(
        string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
               && value.Length == 24
               && ObjectIdLikeRegex.IsMatch(value);
    }

    private void ProcessNode(
        JsonNode node)
    {
        switch (node)
        {
            case JsonObject obj:
                ProcessObject(obj);
                break;

            case JsonArray arr:
                ProcessArray(arr);
                break;
        }
    }

    private void ProcessObject(
        JsonObject obj)
    {
        foreach (var property in obj.ToList())
        {
            string key =
                property.Key;

            JsonNode? value =
                property.Value;

            if (value == null)
            {
                continue;
            }

            //
            // Ignore configured fields entirely
            //
            if (_ignoredFields.Contains(
                    key.ToLowerInvariant()))
            {
                continue;
            }

            //
            // Handle MongoDB Extended JSON:
            //
            // "caller_details": {
            //     "$oid": "8j9d4c238b4901a698857253"
            // }
            //
            if (value is JsonObject nestedObject)
            {
                if (nestedObject.Count == 1 &&
                    nestedObject.TryGetPropertyValue(
                        "$oid",
                        out JsonNode? oidNode) &&
                    oidNode is JsonValue)
                {
                    string oidValue =
                        oidNode.ToString();

                    if (LooksLikeObjectId(oidValue))
                    {
                        nestedObject["$oid"] =
                            GetMappedId(oidValue);

                        continue;
                    }
                }
            }

            //
            // Explicit handling for direct $oid properties
            //
            if (string.Equals(
                    key,
                    "$oid",
                    StringComparison.Ordinal))
            {
                string oid =
                    value.ToString();

                if (LooksLikeObjectId(oid))
                {
                    obj[key] =
                        GetMappedId(oid);
                }

                continue;
            }

            //
            // Replace any scalar ObjectId-like value
            //
            if (value is JsonValue)
            {
                string text =
                    value.ToString();

                if (LooksLikeObjectId(text))
                {
                    obj[key] =
                        GetMappedId(text);

                    continue;
                }
            }

            //
            // Recurse into child objects/arrays
            //
            ProcessNode(value);
        }
    }

    private void ProcessArray(
        JsonArray array)
    {
        for (int i = 0; i < array.Count; i++)
        {
            JsonNode? item =
                array[i];

            if (item == null)
            {
                continue;
            }

            if (item is JsonValue)
            {
                string text =
                    item.ToString();

                if (LooksLikeObjectId(text))
                {
                    array[i] =
                        GetMappedId(text);

                    continue;
                }
            }

            ProcessNode(item);
        }
    }
}