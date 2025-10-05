namespace Strinova.Model;

public class DspRequest
{
    public required string Agent { get; set; }
    public int ROF { get; set; }
    public required Damage Damage { get; set; }
}