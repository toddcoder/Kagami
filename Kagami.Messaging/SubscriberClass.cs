using Kagami.Library;
using Kagami.Library.Classes;
using Kagami.Library.Objects;
using static Kagami.Library.Classes.ClassFunctions;

namespace Kagami.Messaging;

public class SubscriberClass : BaseClass
{
   public override string Name => "Subscriber";

   public override IObject DefaultValue => new Subscriber("", false);

   public override void RegisterMessages()
   {
      base.RegisterMessages();

      registerMessage("name".get(), (obj, _) => function<Subscriber>(obj, s => (KString)s.Name));
      registerMessage("subscribe()", (obj, _) => function<Subscriber>(obj, s => s.Subscribe()));
      registerMessage("queue()", (obj, _) => function<Subscriber>(obj, s => s.Queue()));
      registerMessage("unsubscribe()", (obj, _) => function<Subscriber>(obj, s => s.Unsubscribe()));
      registerMessage("suspend()", (obj, _) => function<Subscriber>(obj, s =>
      {
         s.Suspend();
         return s;
      }));
      registerMessage("resume()", (obj, _) => function<Subscriber>(obj, s =>
      {
         s.Resume();
         return s;
      }));
      registerMessage("[]=(_,_<Lambda>)", (obj, msg) => function<Subscriber, IObject, Lambda>(obj, msg, (s, topic, handler) =>
      {
         s.SetHandler(topic, handler);
         return s;
      }));
      registerMessage("invoke(_,_)", (obj, msg) => function<Subscriber, IObject, IObject>(obj, msg, (s, topic, payload) =>
      {
         s.Invoke(topic, payload);
         return s;
      }));
   }
}