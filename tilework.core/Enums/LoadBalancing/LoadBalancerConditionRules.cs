using System;
using System.Linq;

namespace Tilework.LoadBalancing.Enums;

public static class LoadBalancerConditionRules
{
    private static readonly ConditionType[] HttpConditions =
    {
        ConditionType.HostHeader,
        ConditionType.Path,
        ConditionType.QueryString,
        ConditionType.SourceIp
    };

    private static readonly ConditionType[] HttpsConditions =
    {
        ConditionType.HostHeader,
        ConditionType.Path,
        ConditionType.QueryString,
        ConditionType.SNI,
        ConditionType.SourceIp
    };

    private static readonly ConditionType[] TlsConditions =
    {
        ConditionType.SNI,
        ConditionType.SourceIp
    };

    private static readonly ConditionType[] TcpConditions =
    {
        ConditionType.SourceIp
    };

    public static IReadOnlyList<ConditionType> GetAllowedConditions(LoadBalancerProtocol protocol)
    {
        return protocol switch
        {
            LoadBalancerProtocol.HTTP => HttpConditions,
            LoadBalancerProtocol.HTTPS => HttpsConditions,
            LoadBalancerProtocol.TCP => TcpConditions,
            LoadBalancerProtocol.TLS => TlsConditions,
            _ => Array.Empty<ConditionType>()
        };
    }

    public static bool IsAllowed(LoadBalancerProtocol protocol, ConditionType condition)
    {
        return GetAllowedConditions(protocol).Contains(condition);
    }
}
