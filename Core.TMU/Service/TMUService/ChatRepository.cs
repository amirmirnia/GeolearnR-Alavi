using Core.TMU.Genarator;
using Core.TMU.Security;
using Core.TMU.Service.ITMUService;
using Data.TMU.Context;
using Data.TMU.Model;
using Data.TMU.Model.Chat;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.TMU.Service.TMUService
{
    public class ChatRepository : IChat
    {
        private ContextTMU _db;
        private IPermision _Permition;
        public ChatRepository(ContextTMU db, IPermision Permition)
        {
            _db = db;
            _Permition = Permition;
        }


        public Task<Guid> creatroom(string connectionid)
        {
            var id = Guid.NewGuid();
            Room room = new Room()
            {
                conectionid = connectionid,
                Guid = id,
                Deta = DateTime.Now,
                Active = true
            };
            _db.Add(room);
            _db.SaveChanges();
            return Task.FromResult(id);
        }

        public Task<IEnumerable<Chatmessage>> GetmessageHistory(Guid roomid)
        {
            var list= _db.Chatmessage.OrderBy(x=>x.time).Where(x => x.Guid == roomid).AsEnumerable();
            return Task.FromResult(list);

        }

        public Task<Guid> getroomforconnectionid(string connectionid)
        {
            var foundroom = _db.Room.FirstOrDefault(x => x.conectionid == connectionid);
            if (foundroom==null)
            {
                throw new ArgumentException("invalid connectio id");
            }
           return Task.FromResult(foundroom.Guid);
        }

        public Task Addmessage(Guid roomid, Chatmessage Chatmessage)
        {
            Chatmessage.Guid = roomid;
            _db.Chatmessage.Add(Chatmessage);
            _db.SaveChanges();
            return Task.CompletedTask;

        }

        public Task Setrommname(Guid roomid, string name)
        {
            var foundroom = _db.Room.FirstOrDefault(x => x.Guid == roomid);
            if (foundroom == null)
            {
                throw new ArgumentException("invalid connectio id");
            }
            foundroom.Name = name;
            _db.Update(foundroom);
            _db.SaveChanges();
            return Task.CompletedTask;


        }

        public Task<IEnumerable<Room>> GetAllroom()
        {
            return Task.FromResult(_db.Room.Where(p=>p.Active==true).AsEnumerable());




        }

        public Task<Room> GetRoom(Guid roomid)
        {
            return Task.FromResult(_db.Room.FirstOrDefault(p => p.Guid == roomid));
        }

        public int GetAllroomActive()
        {
            return _db.Room.Where(p => p.Active == true && p.Name!=null).ToList().Count();

        }
    }
}
