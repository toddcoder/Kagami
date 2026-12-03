using Kagami.Library.Objects;
using Kagami.Library.Operations;

namespace Kagami.Library.Nodes.Symbols;

public class PublishSymbol(string publisher) : Symbol
{
   public override void Generate(OperationsBuilder builder)
   {
      builder.PushObject(new Publisher(publisher));
   }

   public override Precedence Precedence => Precedence.Value;

   public override Arity Arity => Arity.Nullary;

   public override string ToString() => "!!";
}