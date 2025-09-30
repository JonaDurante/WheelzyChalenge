using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace CodeRefactoring
{
    public class FileProcessor
    {
        public const string METHODPATTERNASYNC = @"(\basync\s+(?:[\w\s]*\s+)?(?:Task|ValueTask)(?:<[^>]+>)?\s+)(\w+)(?<!Async)(\s*\()";
        public const string PATTERNTOUPPER = @"\b(\w*)(Vm|Vms|Dto|Dtos)\b";
        public readonly string[] SPECIALMETHODS = ["Main", "Dispose", "DisposeAsync"];
        public readonly Dictionary<string, string> REPLACEMENTS = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Vm", "VM" },
            { "Vms", "VMs" },
            { "Dto", "DTO" },
            { "Dtos", "DTOs" }
        };
        public readonly string[] METHODINDICATORS =
        [
            "public ", "private ", "protected ", "internal ", "static ",
            "async ", "override ", "virtual ", "abstract ", "void ",
            "Task<", "Task ", "ValueTask", "bool ", "string ", "int ",
            "decimal ", "double ", "float ", "var ", "dynamic "
        ];

        public async Task ProcessDirectoryAsync(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");

            // - Process each .cs file in the directory and its subdirectories
            var csFiles = Directory.GetFiles(directoryPath, "*.cs", SearchOption.AllDirectories);
            var processedFiles = new List<string>();

            foreach (var filePath in csFiles)
            {
                try
                {
                    var content = await File.ReadAllTextAsync(filePath);
                    var originalContent = content;

                    // Apply subfix "Async" to method names
                    content = Regex.Replace(content, METHODPATTERNASYNC, match =>
                    {
                        var prefix = match.Groups[1].Value;
                        var methodName = match.Groups[2].Value;
                        var suffix = match.Groups[3].Value;

                        if (SPECIALMETHODS.Contains(methodName))
                            return match.Value;

                        return $"{prefix}{methodName}Async{suffix}";
                    }, RegexOptions.Multiline);

                    // Replace "Vm" with "VM", "Dto" with "DTO", etc.
                    content = Regex.Replace(content, PATTERNTOUPPER, match =>
                    {
                        var prefix = match.Groups[1].Value;
                        var suffix = match.Groups[2].Value;

                        if (REPLACEMENTS.TryGetValue(suffix, out var replacement))
                        {
                            return prefix + replacement;
                        }

                        return match.Value;
                    }, RegexOptions.IgnoreCase);

                    // Insert blank lines between method definitions
                    var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    var result = new List<string>();

                    for (int i = 0; i < lines.Length; i++)
                    {
                        result.Add(lines[i]);
                        var trimmedLine = lines[i].Trim();
                        if (trimmedLine == "}" && i + 1 < lines.Length)
                        {
                            var nextLine = lines[i + 1];
                            var trimmedNextLine = nextLine.Trim();
                            var hasMethodIndicator = METHODINDICATORS.Any(indicator => trimmedNextLine.Contains(indicator));
                            var hasParentheses = trimmedNextLine.Contains("(") && (trimmedNextLine.Contains(")") || !trimmedNextLine.Contains(";"));

                            if (!string.IsNullOrWhiteSpace(nextLine) && (hasMethodIndicator && hasParentheses) && !(trimmedNextLine.StartsWith("//") || trimmedNextLine.StartsWith("[") || trimmedNextLine.StartsWith("}")))
                            {
                                result.Add(string.Empty);
                            }
                        }
                    }

                    content = string.Join(Environment.NewLine, result);

                    if (content != originalContent)
                    {
                        await File.WriteAllTextAsync(filePath, content);
                        processedFiles.Add(filePath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file {filePath}: {ex.Message}");
                }
            }
        }
    }
}