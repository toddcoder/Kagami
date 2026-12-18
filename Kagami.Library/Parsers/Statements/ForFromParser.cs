using Core.Monads;
using Kagami.Library.Parsers.Expressions;
using System.Text.RegularExpressions;
using Kagami.Library.Nodes.Statements;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Parsers.ParserFunctions;

namespace Kagami.Library.Parsers.Statements;

public partial class ForFromParser : StatementParser
{
   [GeneratedRegex(@"^(\s*)(for)(\s+)")]
   public override partial Regex Regex();

   public override Optional<Unit> ParseStatement(ParseState state, Token[] tokens)
   {
      state.BeginTransaction();

      state.Colorize(tokens, Color.Whitespace, Color.Keyword, Color.Whitespace);

      var _result =
         from comparisandValue in getExpression(state,
            ExpressionFlags.Comparisand | ExpressionFlags.OmitColon | ExpressionFlags.OmitIn)
         from fromValue in state.Scan(@"^(\s+)(from)\b", Color.Whitespace, Color.Keyword)
         from seedValue in getExpression(state, ExpressionFlags.OmitWhileUntil)
         from whileUntilValue in state.Scan(@"^(\s*)(while|until)\b", 2, Color.Whitespace, Color.Keyword)
         from conditionValue in getExpression(state, ExpressionFlags.OmitRange)
         from byValue in state.Scan(@"^(\s+)(step)\b", Color.Whitespace, Color.Keyword)
         from incrementValue in getExpression(state, ExpressionFlags.OmitIf | ExpressionFlags.OmitNot)
         from possibleIfExpressionValue in getIfOrIfNo(state)
         from blockValue in getBlock(state)
         from elseBlockValue in getElse(state)
         from exitBlockValue in getExitBlock(state)
         select (comparisandValue, seedValue, whileUntilValue, conditionValue, incrementValue, blockValue, possibleIfExpressionValue, elseBlockValue, exitBlockValue);
      if (_result is (true, var (comparisand, seed, whileUntil, condition, increment, block, possibleIfExpression, elseBlock, exitBlock)))
      {
         state.AddStatement(new ForFrom(comparisand, seed, whileUntil, condition, increment, block, possibleIfExpression, elseBlock.Maybe(), exitBlock.Maybe()));
         state.CommitTransaction();
         return unit;
      }
      else
      {
         state.RollBackTransaction();
         return _result.Exception;
      }
   }
}