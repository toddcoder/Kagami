using Core.Collections;
using Kagami.Library.Objects;
using static Kagami.Library.Objects.ObjectFunctions;

namespace Kagami.Messaging;

public class Subscriber : IObject
{
   protected string name;
   protected bool enabled = true;
   protected Hash<IObject, Lambda> handlers = [];

   public Subscriber(string name, bool autoSubscribe)
   {
      this.name = name;
      if (autoSubscribe)
      {
         Subscribe();
      }
   }

   public string Name => name;

   public string ClassName => "Subscriber";

   public string AsString => $"Subscriber({name})";

   public string Image => AsString;

   public int Hash => name.GetHashCode();

   public bool IsEqualTo(IObject obj) => obj is Subscriber subscriber && subscriber.Name == name;

   public bool Match(IObject comparisand, Hash<string, IObject> bindings) => match(this, comparisand, bindings);

   public bool IsTrue => true;

   public Guid Id { get; init; } = Guid.NewGuid();

   public IObject Subscribe()
   {
      if (Publisher.publishers.Maybe[name] is (true, var publisher))
      {
         publisher.AddSubscriber(this);
      }

      return this;
   }

   public IObject Queue()
   {
      if (Publisher.publishers.Maybe[name] is (true, var publisher))
      {
         publisher.QueueSubscriber(this);
      }

      return this;
   }

   public IObject Unsubscribe()
   {
      if (Publisher.publishers.Maybe[name] is (true, var publisher))
      {
         publisher.RemoveSubscriber(this);
      }

      return this;
   }

   public void Suspend() => enabled = false;

   public void Resume() => enabled = true;

   public void SetHandler(IObject topic, Lambda handler) => handlers[topic] = handler;

   public void Invoke(IObject topic, IObject payload)
   {
      if (enabled)
      {
         if (handlers.Maybe[topic] is (true, var handler))
         {
            handler.Invoke(payload);
         }
      }
   }
}