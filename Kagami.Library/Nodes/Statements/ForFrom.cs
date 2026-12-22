using Core.Monads;
using Kagami.Library.Nodes.Symbols;
using Kagami.Library.Operations;
using Kagami.Library.Parsers;
using static Kagami.Library.Nodes.NodeFunctions;

namespace Kagami.Library.Nodes.Statements;

public class ForFrom(Expression comparisand, Expression seed, string whileUntil, Expression condition, Expression increment, Block block,
   PossibleIfExpression possibleIfExpression, Maybe<Block> _elseBlock, Maybe<Block> _exitBlock) : Statement
{
   public override void Generate(OperationsBuilder builder)
   {
      var topLabel = newLabel("top");
      var endLabel = newLabel("end");
      var exitLabel = newLabel("exit");
      var skipLabel = newLabel("skip");
      var backToTopLabel = newLabel("back.to.top");
      var failedIfLabel = newLabel("failed-if");
      var skippedLabel = newLabel("skipped");
      var finalExitLabel = newLabel("final.exit");

      var isWhile = whileUntil == "while";

      builder.PushExitFrame(exitLabel);
      var current = newLabel("current");
      builder.NewField(current, true, true);
      seed.Generate(builder);
      builder.AssignField(current, false);

      builder.Label(topLabel);
      builder.PushFrame();
      comparisand.Generate(builder);
      builder.GetField(current);
      builder.Match();
      builder.GoToIfTrue(backToTopLabel);

      if (_elseBlock is (true, var elseBlock))
      {
         elseBlock.Generate(builder);
      }

      increment.Generate(builder);
      builder.AssignField(current, false);

      builder.PopFrame();
      builder.GoTo(topLabel);

      builder.Label(backToTopLabel);
      builder.PushSkipFrame(skipLabel);

      condition.Generate(builder);
      if (isWhile)
      {
         builder.GoToIfFalse(endLabel);
      }
      else
      {
         builder.GoToIfTrue(endLabel);
      }

      switch (possibleIfExpression)
      {
         case PossibleIfExpression.If @if:
         {
            @if.Expression.Generate(builder);
            builder.GoToIfFalse(failedIfLabel);
            break;
         }
         case PossibleIfExpression.IfNot ifNot:
         {
            ifNot.Expression.Generate(builder);
            builder.GoToIfTrue(failedIfLabel);
            break;
         }
         case PossibleIfExpression.While @while:
         {
            @while.Expression.Generate(builder);
            builder.GoToIfFalse(exitLabel);
            break;
         }
         case PossibleIfExpression.Until until:
         {
            until.Expression.Generate(builder);
            builder.GoToIfTrue(exitLabel);
            break;
         }
      }

      block.Generate(builder);

      builder.Label(failedIfLabel);

      increment.Generate(builder);
      builder.AssignField(current, false);

      if (_elseBlock)
      {
         builder.GoTo(skippedLabel);
      }

      if (_elseBlock is (true, var elseBlock2))
      {
         elseBlock2.Generate(builder);
      }

      builder.Label(skippedLabel);
      builder.PopFrame();
      builder.Label(skipLabel);
      builder.PopFrame();
      builder.GoTo(topLabel);

      builder.Label(endLabel);
      builder.PopFrame();
      builder.PopFrame();
      builder.GoTo(finalExitLabel);

      builder.Label(exitLabel);
      if (_exitBlock is (true, var exitedBlock))
      {
         exitedBlock.Generate(builder);
      }

      builder.Label(finalExitLabel);
      builder.NoOp();
   }
}