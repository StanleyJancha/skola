using cv2;

int? parseInt(string input)
{
    if (input == null || input.Length == 0) 
        throw new InvalidDataException();

    int result = 0;
    
    for (int i = 0; i < input.Length; i++)
    {
        if (input[i] < '0' || input[i] > '9')
        {
            throw new InvalidDataException();
        }

        result = result * 10 + input[i] - '0';;
    }
    
    return result;
}


int? parseIntOrNull(string input)
{
    if (input == null || input.Length == 0) 
        throw new InvalidDataException();

    int? result = 0;
    
    for (int i = 0; i < input.Length; i++)
    {
        if (input[i] < '0' || input[i] > '9')
        {
            throw new InvalidDataException();
        }

        result = result * 10 + input[i] - '0';;
    }
    
    return result;
}

bool TryParseInt(string input, ref int result)
{
    if (input == null || input.Length == 0)
        return false;

    result = 0;
    
    for (int i = 0; i < input.Length; i++)
    {
        if (input[i] < '0' || input[i] > '9')
        {
            return false;
        }

        result = result * 10 + input[i] - '0';;
    }
    
    return true;
}


bool TryParseInt2(string input,ParseIntOption options, out int result)
{
    result = 0;
    if (input == null || input.Length == 0) 
        return false;

    bool isNegative = false;

    
    for (int i = 0; i < input.Length; i++)
    {
        
        if (options.HasFlag(ParseIntOption.ALLOW_WHITESPACES) && input[i] == ' ') continue;
        
        if (options.HasFlag(ParseIntOption.ALLOW_NEGATIVE_NUMBERS) && input[i] == '-')
        {
            isNegative = true;
        }
        else if (!options.HasFlag(ParseIntOption.IGNORE_INVALID_CHARACTERS) && 
                 ( input[i] < '0' || input[i] > '9'))
        {
            return false;
        }

        else {
            result = result * 10 + (input[i] - '0');
            ;
        }    
    }

    if (isNegative)
    {
        result *= -1;
    }
    
    return true;
    // bool xxx = (options & ParseIntOption.IGNORE_INVALID_CHARACTERS) > 0;

}


Console.WriteLine("Zadej cislo");

string? input = Console.ReadLine();

int value;
ParseIntOption options = ParseIntOption.All;
bool result = TryParseInt2(input,options,out value);

Console.WriteLine(value);

