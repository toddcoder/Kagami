using Kagami.Library.Objects;
using static Kagami.Library.Classes.ClassFunctions;

namespace Kagami.Library.Classes;

public class PublisherClass : BaseClass
{
   public override string Name => "Publisher";

   public override IObject DefaultValue => new Publisher("");

   public override void RegisterMessages()
   {
      base.RegisterMessages();

      registerMessage("name".get(), (obj, _) => function<Publisher>(obj, p => (KString)p.Name));
      registerMessage("value".get(), (obj, _) => function<Publisher>(obj, p => p.AddSubscriber()));
      registerMessage("<<(_)", (obj, msg) => function<Publisher, IObject>(obj, msg, (p, o) => p.Send(o)));
      registerMessage("action(_)", (obj, msg) => function<Publisher, IObject>(obj, msg, (p, o) => p.Send(o)));
      registerMessage("uninitialize()", (obj, _) => function<Publisher>(obj, p => p.Uninitialize()));
   }
}