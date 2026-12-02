using Kagami.Library.Packages;
using Kagami.Library.Runtime;

namespace Kagami.Messaging;

public class Messaging : Package
{
   public override string ClassName => "Messaging";

   public override void LoadTypesOnce(Module module)
   {
      module.RegisterClass(new MessagingClass());
      module.RegisterClass(new PublisherClass());
      module.RegisterClass(new SubscriberClass());
   }
}