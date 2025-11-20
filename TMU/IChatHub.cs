namespace TMU
{
    public interface IChatHub
    {

        Task Stopconnection(string idcode);
        Task sendMessage(string text, string name, string codeid);
        //Task Requsetuser(string name,string codeid);

        Task joinRoom(Guid roomid);
        Task leaveRoom(Guid roomid);
        


    }
}
