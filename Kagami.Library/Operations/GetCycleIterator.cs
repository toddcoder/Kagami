using Core.Monads;
using Kagami.Library.Objects;
using Kagami.Library.Runtime;

namespace Kagami.Library.Operations;

public class GetCycleIterator : OneOperandOperation
{
   public override Optional<IObject> Execute(Machine machine, IObject value)
   {
      if (value is ICollection collection)
      {
         return new CycleIterator(collection);
      }
      else
      {
         var array = new KArray(value);
         return new CycleIterator(array);
      }
   }

   public override string ToString() => "get.cycle.iterator";
}