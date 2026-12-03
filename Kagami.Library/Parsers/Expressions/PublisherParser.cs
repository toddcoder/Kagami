using System.Text.RegularExpressions;
using Core.Monads;
using Kagami.Library.Nodes.Symbols;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Parsers.ParserFunctions;

namespace Kagami.Library.Parsers.Expressions;

public partial class PublisherParser : SymbolParser
{
   public PublisherParser(ExpressionBuilder builder) : base(builder)
   {
   }

   [GeneratedRegex(@$"^(\s*)(!!)({REGEX_FIELD})")]
   public override partial Regex Regex();

   public override Optional<Unit> Parse(ParseState state, Token[] tokens, ExpressionBuilder builder)
   {
      var publisher = tokens[3].Text;
      state.Colorize(tokens, Color.Whitespace, Color.Operator, Color.Identifier);
      builder.Add(new PublishSymbol(publisher));

      return unit;
   }
}