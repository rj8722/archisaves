namespace ArchiSaves.Core.Configurations;

public class VDFDocument
{
    private readonly string file;

    public VDFDocument(string file)
    {
        this.file = file;
    }

    public Dictionary<string, object> Load()
    {
        var rootKey = new Dictionary<string, object>();
        var fileContents = File.ReadAllText(file);

        ParseSubKey(fileContents, 0, fileContents.Length, rootKey);

        return rootKey;
    }

    private int ParseSubKey(string keyContents, int position, int length, Dictionary<string, object> keyCollection)
    {
        string? keyName = null;
        int mark = -1;
        int charactersRead = 0;

        while (position < length)
        {
            charactersRead++;

            if (keyContents[position] == '{')
            {
                var subKey = new Dictionary<string, object>();
                int parsed = ParseSubKey(keyContents, position + 1, length, subKey);
                charactersRead += parsed;
                position += parsed + 1;

                keyCollection[keyName!] = subKey;
                keyName = null;
                continue;
            }

            if (keyContents[position] == '}')
            {
                return charactersRead;
            }

            if (keyContents[position] == '"')
            {
                if (mark < 0)
                {
                    mark = position + 1;
                }
                else
                {
                    if (keyName == null)
                    {
                        keyName = keyContents.Substring(mark, position - mark);
                    }
                    else
                    {
                        keyCollection[keyName] = keyContents.Substring(mark, position - mark);

                        keyName = null;
                    }

                    mark = -1;
                }
            }

            position++;
        }

        return charactersRead;
    }
}
