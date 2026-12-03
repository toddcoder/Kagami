using Core.Collections;
using static Kagami.Library.Objects.ObjectFunctions;

namespace Kagami.Library.Objects;

public class Publisher(string name) : IObject
{
   protected static Memo<string, Hash<Guid, Subscriber>> subscribers = new Memo<string, Hash<Guid, Subscriber>>.Function(_ => []);
   public static StringHash<Publisher> publishers = [];

   public string ClassName => "Publisher";

   public string AsString => $"Publisher({name})";

   public string Image => $"!!\"{name}\"";

   public int Hash => name.GetHashCode();

   public bool IsEqualTo(IObject obj) => obj is Publisher publisher && name == publisher.Name;

   public bool Match(IObject comparisand, Hash<string, IObject> bindings) => match(this, comparisand, bindings);

   public bool IsTrue => true;

   public Guid Id { get; init; } = Guid.NewGuid();

   public string Name => name;

   public void Register() => publishers[name] = this;

   public Subscriber AddSubscriber()
   {
      var subscriber = new Subscriber(name);
      subscribers[name][subscriber.Id] = subscriber;

      return subscriber;
   }

   public Dictionary Send(IObject payload)
   {
      Hash<IObject, IObject> results = [];

      foreach (var (publisherName, hash) in subscribers)
      {
         if (publisherName == name)
         {
            foreach (var (_, subscriber) in hash)
            {
               var result = subscriber.Receive(payload);
               results[KString.StringObject(subscriber.Id.ToString())] = result;
            }
         }
      }

      return new Dictionary(results);
   }
}