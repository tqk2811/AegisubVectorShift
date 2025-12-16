using AegisubVectorShift.Interfaces;
using AegisubVectorShift.Vectors;
using System.CommandLine;
using System.Drawing;

Option<int> o_shiftX = new("--shiftX")
{
    Required = true
};
Option<int> o_shiftY = new("--shiftY")
{
    Required = true
};
Option<string> o_vectorData = new("--vectorData")
{
    Required = true,
    Validators =
    {
        result =>
        {
            string? value = result.GetValueOrDefault<string>();
            if (string.IsNullOrEmpty(value))
            {
                result.AddError("vectorData cannot be null or empty.");
                return;
            }
        }
    }
};

RootCommand rootCommand = new RootCommand("AegisubVectorShift")
{
    o_shiftX,
    o_shiftY,
    o_vectorData
};

rootCommand.TreatUnmatchedTokensAsErrors = false;
ParseResult parseResult = rootCommand.Parse(args);
if (parseResult.Errors.Any())
{
    foreach (var error in parseResult.Errors)
    {
        Console.WriteLine($"{error.Message}");
    }
    Environment.Exit(1);
    return;
}

Size shift = new(
    parseResult.GetValue(o_shiftX),
    parseResult.GetValue(o_shiftY)
    );

List<IVector> vectors = new();
string vectorData = parseResult.GetValue(o_vectorData)!;
var split = vectorData.Trim().Split(' ').Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
for (int i = 0; i < split.Length;)
{
    switch (split[i])
    {
        case "m":
            {
                IReadOnlyList<int?> ints = split.Skip(i + 1)
                    .Take(2)
                    .Select(x =>
                    {
                        int? value = null;
                        if (int.TryParse(x, out int v))
                        {
                            value = v;
                        }
                        return value;
                    })
                    .ToList();
                if (i + 2 < split.Length
                    && ints.All(x => x.HasValue)
                    )
                {
                    vectors.Add(new MVector()
                    {
                        Point = new(ints[0]!.Value, ints[1]!.Value),
                    });
                    i += 3;
                }
                else
                {
                    Console.WriteLine($"Invalid m vector format.: {string.Join(" ", split.Skip(i).Take(3))}");
                    Environment.Exit(1);
                    return;
                }
                break;
            }
        case "b":
            {
                IReadOnlyList<int?> ints = split.Skip(i + 1)
                    .Take(6)
                    .Select(x =>
                    {
                        int? value = null;
                        if (int.TryParse(x, out int v))
                        {
                            value = v;
                        }
                        return value;
                    })
                    .ToList();
                if (i + 6 < split.Length
                    && ints.All(x => x.HasValue)
                    )
                {
                    vectors.Add(new BVector()
                    {
                        Point1 = new(ints[0]!.Value, ints[1]!.Value),
                        Point2 = new(ints[2]!.Value, ints[3]!.Value),
                        Point3 = new(ints[4]!.Value, ints[5]!.Value),
                    });
                    i += 7;
                }
                else
                {
                    Console.WriteLine($"Invalid b vector format.: {string.Join(" ", split.Skip(i).Take(7))}");
                    Environment.Exit(1);
                    return;
                }
                break;
            }

        default:
            Console.WriteLine($"Unsupported vector command: {split[i]}");
            Environment.Exit(1);
            return;
    }
}
foreach (var vector in vectors)
{
    vector.Shift(shift);
}
Console.WriteLine(string.Join(" ", vectors.SelectMany(x => x.GetVectorData())));

