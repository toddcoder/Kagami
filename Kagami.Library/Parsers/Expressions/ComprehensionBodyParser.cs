using System.Text.RegularExpressions;
using Core.Monads;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Parsers.ParserFunctions;

namespace Kagami.Library.Parsers.Expressions;

public partial class ComprehensionBodyParser : SymbolParser
{
   protected List<ComprehensionBody> comprehensions;

   public ComprehensionBodyParser(ExpressionBuilder builder, List<ComprehensionBody> comprehensions) :
      base(builder)
   {
      this.comprehensions = comprehensions;
   }

   [GeneratedRegex(@"^(\s+)(for)(?![\^>])\b")]
   public override partial Regex Regex();

   public override Optional<Unit> Parse(ParseState state, Token[] tokens, ExpressionBuilder builder)
   {
      state.BeginTransaction();
      state.Colorize(tokens, Color.Whitespace, Color.Keyword);
      var _innerComprehension = getComprehensionBody(state);
      if (_innerComprehension is (true, var innerComprehension))
      {
         var image = $"for {innerComprehension.Comparisand} in {innerComprehension.Source}";
         comprehensions.Add(innerComprehension with { Image = image });

         state.CommitTransaction();
         return unit;
      }
      else
      {
         state.RollBackTransaction();
         return _innerComprehension.Exception;
      }
   }
}