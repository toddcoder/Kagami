using Core.Collections;
using Core.Monads;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.AllExceptions;
using static Kagami.Library.Objects.ObjectFunctions;

namespace Kagami.Library.Objects;

public class Subscriber(string name) : IObject
{
   public string Name => name;

   public string ClassName => "Subscriber";

   public string AsString => $"??{name}++";

   public string Image => AsString;

   public int Hash => name.GetHashCode();

   public bool IsEqualTo(IObject obj) => obj is Subscriber subscriber && name == subscriber.Name;

   public bool Match(IObject comparisand, Hash<string, IObject> bindings) => match(this, comparisand, bindings);

   public bool IsTrue => true;

   public Guid Id { get; init; } = Guid.NewGuid();

   public Maybe<Lambda> Handler { get; set; } = nil;

   public Subscriber SetHandler(Lambda handler)
   {
      Handler = handler;
      return this;
   }

   public Subscriber ResetHandler()
   {
      Handler = nil;
      return this;
   }

   public IObject Receive(IObject obj)
   {
      if (Handler is (true, var handler))
      {
         return handler.Invoke(obj);
      }
      else
      {
         throw handlerNotSet();
      }
   }

   public IObject Deinitialize()
   {
      Publisher.subscribers[name].Remove(Id);
      return KUnit.Value;
   }
}