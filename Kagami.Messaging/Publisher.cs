using Core.Collections;
using Core.DataStructures;
using Kagami.Library.Objects;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Objects.ObjectFunctions;

namespace Kagami.Messaging;

public class Publisher(string name) : IObject
{
   protected static Memo<string, Hash<Guid, Subscriber>> subscribers = new Memo<string, Hash<Guid, Subscriber>>.Function(_ => []);
   public static StringHash<Publisher> publishers = [];
   protected static MaybeQueue<(string name, Subscriber subscriber)> pendingSubscribers = [];

   public string Name => name;

   public IObject AddSubscriber(Subscriber subscriber)
   {
      subscribers[name][subscriber.Id] = subscriber;
      return this;
   }

   public IObject QueueSubscriber(Subscriber subscriber)
   {
      pendingSubscribers.Enqueue((name, subscriber));
      return this;
   }

   public IObject RemoveSubscriber(Subscriber subscriber)
   {
      if (subscribers.Find(name) is (true, var hash))
      {
         hash.Maybe[subscriber.Id] = nil;
         if (hash.Count == 0)
         {
            subscribers.Remove(name);
         }
      }

      return this;
   }

   public IObject Publish(IObject topic, IObject payload)
   {
      foreach (var (publisherName, hash) in subscribers)
      {
         if (publisherName == name)
         {
            foreach (var (_, subscriber) in hash)
            {
               subscriber.Invoke(topic, payload);
            }
         }
      }

      return this;
   }

   public string ClassName => "Publisher";

   public string AsString => $"Publisher({name})";

   public string Image => AsString;

   public int Hash => name.GetHashCode();

   public bool IsEqualTo(IObject obj) => obj is Publisher publisher && publisher.Name == name;

   public bool Match(IObject comparisand, Hash<string, IObject> bindings) => match(this, comparisand, bindings);

   public bool IsTrue => true;

   public Guid Id { get; init; } = Guid.NewGuid();
}