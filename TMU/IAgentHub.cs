namespace TMU
{
    public interface IAgentHub
    {

        Task LoadHistory(Guid roomid);
        Task SendAgentMessage(Guid roomid, string text, string codeid, string name);
        Task Disableroom(Guid roomid);
    }
}
