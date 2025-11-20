using Data.TMU.Model;
using Data.TMU.Model.Chat;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.ITMUService
{
    public interface IChat
    {

        Task<Guid> creatroom(string connectionid);
        Task<Guid> getroomforconnectionid(string connectionid);
        Task Setrommname(Guid roomid, string name);
        Task Addmessage(Guid roomid, Chatmessage Chatmessage);
        Task<IEnumerable<Chatmessage>> GetmessageHistory(Guid roomid);
        Task<IEnumerable<Room>> GetAllroom();
        Task<Room> GetRoom(Guid roomid);
        int GetAllroomActive();
    }
}
