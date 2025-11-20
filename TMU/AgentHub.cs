using Core.TMU.Service.ITMUService;
using Data.TMU.Model.Chat;
using Data.TMU.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;



namespace TMU
{
    [Authorize]
    public class AgentHub : Hub, IAgentHub
    {
        private IUser _user;
        private IChat _Chat;
        private IHubContext<ChatHub> _chathub;
        private IGeneric<Room> _gRoom;
        public AgentHub(IChat Chat, IUser user, IHubContext<ChatHub> chathub, IGeneric<Room> gRoom)
        {
            _user = user;
            _Chat = Chat;
            _chathub = chathub;
            _gRoom = gRoom;
        }
        
        public override async Task OnConnectedAsync()
        {
            var o = _Chat.GetAllroom();
            await Clients.Caller.SendAsync("Activeroom", _Chat.GetAllroom());
            await Clients.Caller.SendAsync("StartConnection", "کارمند عزیز خوش آمدید");
            await base.OnConnectedAsync();
        }
        public async Task SendAgentMessage(Guid roomid,string text, string codeid, string name)
        {
            var message = new Chatmessage
            {
                codeid = codeid,
                Guid = roomid,
                Name=name,
                text=text,
                time= DateTime.Now.ToPeString("yyyy/MM/dd") +"-" +DateTime.Now.ToString("HH:mm:ss")
            };
            await _Chat.Addmessage(roomid, message);
            await _chathub.Clients.Group(roomid.ToString()).SendAsync("sendmessage", text,name, codeid, DateTime.Now.ToPeString("yyyy/MM/dd") + "-" + DateTime.Now.ToString("HH:mm:ss"));
            await Clients.All.SendAsync("ReciveMessage", name, DateTime.Now.ToPeString("yyyy/MM/dd") + "-" + DateTime.Now.ToString("HH:mm:ss"), text, codeid, roomid);
        }
        public async Task LoadHistory(Guid roomid)
        {
            var history = _Chat.GetmessageHistory(roomid);
            await Clients.Caller.SendAsync("Recivemessages", history);
        }

        public async Task Disableroom(Guid roomid)
        {
            var room = _Chat.GetRoom(roomid);
            room.Result.Active = false;
            _gRoom.Update(room.Result);
            var o = _Chat.GetAllroom();
            await Clients.Caller.SendAsync("Activeroom", _Chat.GetAllroom());
        }

    }
}
