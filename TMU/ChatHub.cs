using Core.TMU.Service.ITMUService;
using Data.TMU.Model;
using Data.TMU.Model.Chat;
using Data.TMU.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;


namespace TMU
{
    public class ChatHub : Hub, IChatHub
    {
        private IGeneric<Useronline> _gUseronline;
        private IUser _user;
        private IPermision _Permision;
        private IChat _Chat;
        private IHubContext<AgentHub> _agenthub;
        public ChatHub(IChat Chat, IGeneric<Useronline> gUseronline, IPermision Permision , IUser user, IHubContext<AgentHub> agenthub)
        {
            _gUseronline = gUseronline;
            _user = user;
            _Chat = Chat;
            _agenthub = agenthub;
            _Permision = Permision;
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            
            var user = _gUseronline.GetEntity(p => p.connectionId == Context.ConnectionId);
            //Stopconnection(user.Idcode);

            return base.OnDisconnectedAsync(exception);
        }
        public override async Task OnConnectedAsync()
        {
            if (Context.User.Identity.IsAuthenticated)
            {
                if (_Permision.CheakPermissionAllow(9, _user.FindUser(Context.User.Identity.Name).Id) == true)
                {
                    await Clients.Caller.SendAsync("StartConnection", "ادمین محترم لطفا وارد صفحه پنل کاربری شوید");
                    await base.OnConnectedAsync();
                    return;
                }
            }

            var roomid = await _Chat.creatroom(Context.ConnectionId);
            await Groups.AddToGroupAsync(Context.ConnectionId, roomid.ToString());
            await Clients.Caller.SendAsync("StartConnection", "کاربر گرامی، به سامانه پاسخگویی آنلاین خوش آمدید. در صورت پاسخگو نبودن کارشناس، شماره تماس\r\nخود را وارد نمایید تا در اولین فرصت با شما تماس گرفته شود.");

            await base.OnConnectedAsync();
        }


        public async Task Stopconnection(string idcode)
        {
            var user = _gUseronline.GetEntity(p => p.Idcode == idcode && p.IsOnline == true
            && p.connectionId == Context.ConnectionId);
            if (user != null)
            {
                _gUseronline.Delete(user);
            }

        }
        public async Task sendMessage(string text, string name,string codeid)
        {
            
            var roomid =await  _Chat.getroomforconnectionid(Context.ConnectionId);
            Chatmessage CM = new Chatmessage()
            {
                text=text,
                Name=name,
                time= DateTime.Now.ToPeString("yyyy/MM/dd") + "-" + DateTime.Now.ToString("HH:mm:ss"),
                codeid= codeid,
                Guid= roomid


            };
            await _Chat.Addmessage(roomid, CM);
            await Clients.Group(roomid.ToString()).SendAsync("sendmessage", text, name, codeid, DateTime.Now.ToPeString("yyyy/MM/dd") + "-" + DateTime.Now.ToString("HH:mm:ss"));
            await _agenthub.Clients.All.SendAsync("ReciveMessage", name, DateTime.Now.ToPeString("yyyy/MM/dd") + "-" + DateTime.Now.ToString("HH:mm:ss"), text, codeid, roomid);
            await _agenthub.Clients.All.SendAsync("Notification", name, DateTime.Now.ToPeString("yyyy/MM/dd") + "-" + DateTime.Now.ToString("HH:mm:ss"), text, codeid);
        }


       public async Task Setname(string visitorname)
        {
            if (visitorname!=null)
            {
                var roomname = $"اتاق گفتگو {visitorname}";
                var roomid = await _Chat.getroomforconnectionid(Context.ConnectionId);
                await _Chat.Setrommname(roomid, roomname);
                await _agenthub.Clients.All.SendAsync("Activeroom", await _Chat.GetAllroom());
            }
            
        }

        [Authorize]
        public async Task joinRoom(Guid roomid)
        {
            if (roomid==Guid.Empty)
            {
                throw new ArgumentException("invalid romm id");
             
            }
            await Groups.AddToGroupAsync(Context.ConnectionId, roomid.ToString());
        }
        [Authorize]
        public async Task leaveRoom(Guid roomid)
        {
            if (roomid == Guid.Empty)
            {
                throw new ArgumentException("invalid romm id");

            }
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomid.ToString());
        }

   
    }
}
