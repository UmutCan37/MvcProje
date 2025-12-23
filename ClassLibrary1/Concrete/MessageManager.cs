using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class MessageManager : IMessageService
    {
        IMessageDal _messageDal;

        public MessageManager(IMessageDal messageDal)
        {
            _messageDal = messageDal;
        }

        public Message GetById(int id)
        {
            return _messageDal.Get(x => x.MessageId == id);
        }

        public List<Message> GetListInbox(string p)
        {
            return _messageDal.List(x=>x.ReceiverMail==p);
        }

        public List<Message> GetListSendInbox(string p)
        {
            return _messageDal.List(x => x.SenderMail==p);
        }

        public void MesssageAdd(Message messsage)
        {
            _messageDal.Insert(messsage);
                }

        public void MesssageDelete(Message messsage)
        {
            _messageDal.Delete(messsage);
        }

        public void MesssageUpdate(Message messsage)
        {
            _messageDal.Update(messsage);
        }
    }
}
