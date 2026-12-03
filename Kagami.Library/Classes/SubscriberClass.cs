using Kagami.Library.Objects;
using static Kagami.Library.Classes.ClassFunctions;

namespace Kagami.Library.Classes;

public class SubscriberClass : BaseClass
{
   public override string Name => "Subscriber";

   public override IObject DefaultValue => new Subscriber("");

   public override void RegisterMessages()
   {
      base.RegisterMessages();

      registerMessage("name".get(), (obj, _) => function<Subscriber>(obj, s => (KString)s.Name));
      registerMessage("<<(_<Lambda>)", (obj, msg) => function<Subscriber, Lambda>(obj, msg, (s, l) => s.SetHandler(l)));
      registerMessage("action(_)", (obj, msg) => function<Subscriber, Lambda>(obj, msg, (s, l) => s.SetHandler(l)));
      registerMessage("resetHandler()", (obj, _) => function<Subscriber>(obj, s => s.ResetHandler()));
      registerMessage("uninitialize()", (obj, _) => function<Subscriber>(obj, s => s.Deinitialize()));
   }
}