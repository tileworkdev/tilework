using Tilework.LoadBalancing.Enums;

namespace Tilework.LoadBalancing.Haproxy;

public class Acl
{
    public string Name { get; set; }
    public AclCondition Type { get; set; }
    public List<string> Values { get; set; } = new List<string>();

    public Acl() {}

    public Acl(string [] parameters)
    {

    }

    private static string ProtocolSignature(ProtocolType protocol) => protocol switch
    {
        ProtocolType.TLS => "req.ssl_hello_type 1",
        ProtocolType.SSH => "req.payload(0,4) -m str SSH-",
        // OpenVPN TCP reset packet lengths and opcodes from port-share.
        ProtocolType.OpenVPNV2 => "req.payload(0,3),hex -m reg -i ^00(0[ef]|[1-9a-f][0-9a-f])38$",
        ProtocolType.OpenVPNV3 => "req.payload(0,3),hex -m reg -i ^(01[5-9a-f][0-9a-f]|0[23][0-9a-f]{2}|04([0-9a-e][0-9a-f]|f[0-9a-e]))50$",
        _ => throw new ArgumentException($"Unsupported TCP protocol: {protocol}")
    };

    public override string ToString()
    {
        return Type switch
        {
            AclCondition.HostHeader => $"{Name} hdr(host) -i {string.Join(" ", Values)}",
            AclCondition.Path => $"{Name} path_beg -i {string.Join(" ", Values)}",
            AclCondition.QueryString => $"{Name} {String.Join(" or ", Values.Select(v => $"url_param(plan) -i {v}"))}",
            AclCondition.SNI => $"{Name} req.ssl_sni -i {string.Join(" ", Values)}",
            AclCondition.ProtocolType => $"{Name} {ProtocolSignature(Enum.Parse<ProtocolType>(Values.Single()))}",
            AclCondition.SourceIp => $"{Name} src {string.Join(" ", Values)}",
            AclCondition.VariableSet => $"{Name} {String.Join(" or ", Values.Select(v => $"var({v}) -m found"))}",
        };
    }
}
