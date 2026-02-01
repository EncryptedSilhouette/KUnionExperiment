using System.Runtime.InteropServices;

unsafe
{
    Console.WriteLine($"size (bytes) - AStruct:{sizeof(AStruct)}, BStruct:{sizeof(BStruct)}, CStruct:{sizeof(CStruct)}");
    Console.WriteLine($"TaggedUnion size: {sizeof(KTaggedUnion)}");
}

Console.WriteLine("---Tests---");

KTaggedUnion tUnion = new();
tUnion.SetValue(new AStruct() { a = true, b = 42});

if (tUnion.Is(Tag.ITEM_A) && tUnion.AField.a)
{
    Console.WriteLine($"Test1: {tUnion.AField.b}");
}

tUnion.SetValue(new BStruct() { a = 9, b = 10.0f});

if (tUnion.Is(Tag.ITEM_B))
{
    Console.WriteLine($"Test2: {tUnion.BField.a + tUnion.BField.b}");
}

tUnion.SetValue(new CStruct() { a = 69, b = 'a'});

if (tUnion.Is(Tag.ITEM_C))
{
    Console.WriteLine($"Test3: {tUnion.CField.a}, {tUnion.CField.b}");
}

Console.WriteLine("---Undefined Behavior---");

tUnion.SetValue(new AStruct() { a = false, b = 42});
Console.WriteLine($"Test4: {tUnion.BField.a}, {tUnion.BField.b}");

tUnion.SetValue(new BStruct() { a = 420, b = 420});
Console.WriteLine($"Test5: {tUnion.AField.a}, {tUnion.AField.b}");

public enum Tag : byte
{
    ITEM_A,
    ITEM_B,
    ITEM_C,
}

[StructLayout(LayoutKind.Explicit)]
public struct KTaggedUnion 
{
    //The following 3 fields overlap in memory. 
    //Only one can be active at a time.
    [FieldOffset(0)]
    public Tag ActiveField;

    [FieldOffset(1)]
    public AStruct AField;

    [FieldOffset(1)]
    public BStruct BField;
    
    [FieldOffset(1)]
    public CStruct CField;


    public void SetValue(AStruct value)
    {
        AField = value;
        ActiveField = Tag.ITEM_A;    
    }

    public void SetValue(BStruct value)
    {
        BField = value;
        ActiveField = Tag.ITEM_B;    
    }

    public void SetValue(CStruct value)
    {
        CField = value;
        ActiveField = Tag.ITEM_C;    
    }

    public bool Is(Tag tag) => ActiveField == tag;
}

public struct AStruct //2 bytes
{
    public bool a;
    public byte b;
}

public struct BStruct //8 bytes
{
    public int a;
    public float b;
}

public struct CStruct //16 bytes
{
    public long a;
    public char b;
}
