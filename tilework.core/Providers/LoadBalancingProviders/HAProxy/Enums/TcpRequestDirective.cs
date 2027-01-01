namespace Tilework.LoadBalancing.Haproxy;

public enum TcpRequestDirective
{
    ConnectionReject = 1,
    ContentReject,
    ContentAccept,
    InspectDelay
}
