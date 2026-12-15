using Core.Monads;
using static Core.Monads.MonadFunctions;

namespace Kagami.Library.Objects;

public class NestedIterator(IIterator iterator, ICollection collection) : Iterator(collection)
{
   protected Maybe<IObject> _outer = nil;

   public override Maybe<IObject> Next()
   {
      if (!_outer)
      {
         _outer = iterator.Next();
      }

      var _inner = collection.Next(index++);
      if (_inner)
      {
         return
            from outer in _outer
            from inner in _inner
            select getTuple(outer, inner);
      }
      else
      {
         index = 0;
         _outer = iterator.Next();
         _inner = collection.Next(index++);
         return
            from outer in _outer
            from inner in _inner
            select getTuple(outer, inner);
      }
   }

   protected static IObject getTuple(IObject outer, IObject inner) => outer switch
   {
      KTuple tuple => new KTuple([.. tuple.Value, inner]),
      _ => new KTuple([outer, inner])
   };

   public override Maybe<IObject> Peek()
   {
      var _inner = collection.Next(index);
      if (_inner)
      {
         return _inner;
      }
      else
      {
         return iterator.Peek();
      }
   }
}