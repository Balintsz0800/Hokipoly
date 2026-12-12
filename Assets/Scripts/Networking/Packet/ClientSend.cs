public static class ClientSend
{
    public static void SendUsername(string username)
    {
        NetworkManager.Instance.Client.SendPacket(
            ClientPacketId.Username, writer => writer.Put(username));
    }

    public static void Ready()
    {
        NetworkManager.Instance.Client.SendPacket(ClientPacketId.Ready);
    }

    public static void Roll()
    {
        NetworkManager.Instance.Client.SendPacket(ClientPacketId.Roll);
    }

    public static void SelectToken(int tokenID)
    {
        NetworkManager.Instance.Client.SendPacket(
            ClientPacketId.SelectToken, writer => writer.Put(tokenID));
    }

    public static void BuyDecision(bool buy)
    {
        NetworkManager.Instance.Client.SendPacket(
            ClientPacketId.BuyDecision, writer => writer.Put(buy));
    }

    public static void EndTurn()
    {
        NetworkManager.Instance.Client.SendPacket(ClientPacketId.EndTurn);
    }

    public static void PayJail()
    {
        NetworkManager.Instance.Client.SendPacket(ClientPacketId.PayJail);
    }

    public static void UseJailCard()
    {
        NetworkManager.Instance.Client.SendPacket(ClientPacketId.UseJailCard);
    }

    public static void FinderSelect(int tileIndex)
    {
        NetworkManager.Instance.Client.SendPacket(
            ClientPacketId.FinderSelect, writer => writer.Put((ushort)tileIndex));
    }
}
