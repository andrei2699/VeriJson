using System.Text.Json;

namespace VeriJson;

internal static class JsonPath
{
    internal static bool TryResolve(JsonElement root, string path, out JsonElement value)
    {
        var current = root;
        var index = SkipRoot(path);

        while (index < path.Length)
        {
            if (path[index] == '[')
            {
                if (TryResolveArraySegment(current, path, ref index, out current))
                {
                    continue;
                }
                value = default;
                return false;
            }

            if (TryResolveNameSegment(current, path, ref index, out current))
            {
                continue;
            }
            value = default;
            return false;
        }

        value = current;
        return true;
    }

    private static int SkipRoot(string path)
    {
        return path.StartsWith('$') ? 1 : 0;
    }

    private static bool TryResolveArraySegment(
        JsonElement current,
        string path,
        ref int index,
        out JsonElement next
    )
    {
        next = default;
        var end = path.IndexOf(']', index);
        if (end < 0)
        {
            return false;
        }

        if (
            !int.TryParse(path.AsSpan(index + 1, end - index - 1), out var arrayIndex)
            || current.ValueKind != JsonValueKind.Array
            || arrayIndex >= current.GetArrayLength()
        )
        {
            return false;
        }

        next = current[arrayIndex];
        index = end + 1;
        return true;
    }

    private static bool TryResolveNameSegment(
        JsonElement current,
        string path,
        ref int index,
        out JsonElement next
    )
    {
        next = default;
        if (path[index] == '.')
        {
            index++;
            if (index >= path.Length)
            {
                return false;
            }
        }

        var nameStart = index;
        while (index < path.Length && path[index] != '.' && path[index] != '[')
        {
            index++;
        }

        var name = path[nameStart..index];

        return current.ValueKind == JsonValueKind.Object && current.TryGetProperty(name, out next);
    }
}
