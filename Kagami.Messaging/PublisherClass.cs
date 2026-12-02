using Kagami.Library;
using Kagami.Library.Classes;
using Kagami.Library.Objects;
using static Kagami.Library.Classes.ClassFunctions;

namespace Kagami.Messaging;

public class PublisherClass : BaseClass
{
   public override string Name => "Publisher";

   public override IObject DefaultValue => new Publisher("");

   public override void RegisterMessages()
   {
      base.RegisterMessages();

      registerMessage("name".get(), (obj, _) => function<Publisher>(obj, p => (KString)p.Name));
      registerMessage("<<(_<Subscriber>)", (obj, msg) => function<Publisher, Subscriber>(obj, msg, (p, s) => p.AddSubscriber(s)));
      registerMessage("queue(_<Subscriber>)", (obj, msg) => function<Publisher, Subscriber>(obj, msg, (p, s) => p.QueueSubscriber(s)));
      registerMessage(">>(_<Subscriber>)", (obj, msg) => function<Publisher, Subscriber>(obj, msg, (p, s) => p.RemoveSubscriber(s)));
      registerMessage("publish(topic:_,_)", (obj, msg) => function<Publisher, IObject, IObject>(obj, msg, (p, topic, payload) => p.Publish(topic, payload)));
   }
}