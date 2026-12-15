using Core.Monads;

namespace Kagami.Library.Objects;

public class CycleIterator(ICollection collection) : Iterator(collection)
{
   public override Maybe<IObject> Next()
   {
      var _next = collection.Next(index++);
      if (_next)
      {
         return _next;
      }
      else
      {
         index = 0;
         return collection.Next(index++);
      }
   }
}