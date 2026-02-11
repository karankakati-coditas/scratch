int[] numbers = [1,2,3,4,5];

Span<int> span = numbers;

span[0] = 10;

string text = "Order1234:Processed";
string temp = text.Substring(0,3);

ReadOnlySpan<char> mutableString = text.AsSpan();
ReadOnlySpan<char> orderId = mutableString.Slice(0,10);
ReadOnlySpan<char> status = mutableString.Slice(12);

Console.WriteLine(orderId.ToString());
Console.WriteLine(status.ToString());

string csv = "John,Doe,30,Engineer";
ReadOnlySpan<string> csvSpan = csv.Split(',').AsSpan();

foreach(string line in csvSpan)
    Console.WriteLine(line);

//public readonly ref struct Spak<T>
//{
//    internal readonly T _pointer;
//    private readonly int _length;
//}

