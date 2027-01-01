namespace Tilework.LoadBalancing.Haproxy;

public class TcpRequest
{
    public required TcpRequestDirective Directive { get; init; }
    public List<string> Acls { get; set; } = new();

    public TcpRequest() { }

    public TcpRequest(string[] parameters)
    {
    }

    public override string ToString()
    {
        var directive = Directive switch
        {
            TcpRequestDirective.ConnectionReject => "connection reject",
            TcpRequestDirective.ContentReject => "content reject",
            TcpRequestDirective.ContentAccept => "content accept",
            TcpRequestDirective.InspectDelay => "inspect-delay 5s",
            _ => throw new InvalidOperationException($"Invalid TCP request directive: {Directive}")
        };

        if (Acls == null || Acls.Count == 0)
        {
            return directive;
        }

        return $"{directive} if {string.Join(" ", Acls)}";
    }
}
