using System;

namespace FinsDemo
{
    class OmronPlcCommunication
    {
        public static OmronFins Create(string ConnectType, string ip, int port = 9600) {
            switch (ConnectType.ToLower())
            {
                case "tcp": return new OmronFinsTcp(ip,port);
                case "udp": return new OmronFinsUdp(ip, port);
                default: throw new AccessViolationException(nameof(ConnectType));
            }
        }
    }
}