using System.Text.RegularExpressions;
using Core.Monads;
using Kagami.Library.Objects;
using Kagami.Library.Parsers.Expressions;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Parsers.ParserFunctions;
using Regex = System.Text.RegularExpressions.Regex;

namespace Kagami.Library.Parsers.Statements;

public partial class UsingParser : StatementParser
{
   [GeneratedRegex(@$"^(\s*)(using)(\s+)(let|var)(\s+)({REGEX_FIELD})\b")]
   public override partial Regex Regex();

   public override Optional<Unit> ParseStatement(ParseState state, Token[] tokens)
   {
      var mutable = tokens[4].Text == "var";
      var fieldName = tokens[6].Text;
      state.Colorize(tokens, Color.Whitespace, Color.Keyword, Color.Whitespace, Color.Keyword, Color.Whitespace, Color.Identifier);

      Maybe<TypeConstraint> _typeConstraint = nil;
      var _parsedTypeConstraint = parseTypeConstraint(state);
      if (_parsedTypeConstraint is (true, var parsedTypeConstraint))
      {
         _typeConstraint = parsedTypeConstraint.Maybe;
      }
      else if (_parsedTypeConstraint.Exception is (true, var exception))
      {
         return exception;
      }

      var _expressionBlock =
         from scanned in state.Scan(REGEX_EQUAL, Color.Whitespace, Color.Structure)
         from expressionValue in getExpression(state, ExpressionFlags.OmitFollowingBlock)
         from blockValue in getBlock(state)
         select (expressionValue, blockValue);
      if (_expressionBlock is (true, var (expression, block)))
      {
         state.AddStatement(new UsingStatement(mutable, fieldName, _typeConstraint, expression, block));
         return unit;
      }
      else
      {
         return _expressionBlock.Exception;
      }
   }
}