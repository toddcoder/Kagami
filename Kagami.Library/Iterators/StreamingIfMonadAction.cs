using Kagami.Library.Objects;

namespace Kagami.Library.Iterators;

public class StreamingIfMonadAction : StreamingAction
{
   public override StreamingCondition Execute(StreamingState state) => state.Next switch
   {
      Some some => new StreamingCondition.Continuing(some.Value),
      Success success => new StreamingCondition.Continuing(success.Value),
      _ => new StreamingCondition.Skipping()
   };

   public override string ToString() => "if()";
}