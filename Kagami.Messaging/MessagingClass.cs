using Kagami.Library.Objects;
using Kagami.Library.Packages;
using static Kagami.Library.AllExceptions;
using static Kagami.Library.Classes.ClassFunctions;

namespace Kagami.Messaging;

public class MessagingClass : PackageClass
{
   public override string Name => "Messaging";
   public override IObject DefaultValue => throw noDefaultValue(Name);

   public override void RegisterMessages()
   {
      base.RegisterMessages();

      registerPackageFunction("Publisher(_<String>)", (obj, msg) => function<Messaging, KString>(obj, msg, (_, name) => new Publisher(name.Value)));
      registerPackageFunction("Subscriber(_<String>)",
         (obj, msg) => function<Messaging, KString>(obj, msg, (_, name) => new Subscriber(name.Value, true)));
      registerPackageFunction("Subscriber(_<String>,autoSubscribe:_<Boolean>)",
         (obj, msg) => function<Messaging, KString, KBoolean>(obj, msg, (_, name, autoSubscribe) => new Subscriber(name.Value, autoSubscribe.Value)));
   }
}