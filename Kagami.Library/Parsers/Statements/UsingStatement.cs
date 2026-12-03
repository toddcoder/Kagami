using Core.Monads;
using Kagami.Library.Nodes.Statements;
using Kagami.Library.Nodes.Symbols;
using Kagami.Library.Objects;
using Kagami.Library.Operations;

namespace Kagami.Library.Parsers.Statements;

public class UsingStatement(bool mutable, string fieldName, Maybe<TypeConstraint> _typeConstraint, Expression expression, Block block) : Statement
{
   protected AssignToNewField assignToNewField = new(mutable, fieldName, expression, _typeConstraint, false, false);

   public override void Generate(OperationsBuilder builder)
   {
      assignToNewField.Generate(builder);
      block.Generate(builder);

      builder.GetField(fieldName);
      builder.SendMessage("uninitialize()");
   }

   public override string ToString() =>
      $"using {(mutable ? "var" : "let")} {fieldName} {_typeConstraint.Map(t => t.AsString) | ""} = {expression} {{block}}";
}