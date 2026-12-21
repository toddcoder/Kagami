using Core.Monads;
using System.Text.RegularExpressions;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Parsers.ParserFunctions;
using Regex = System.Text.RegularExpressions.Regex;

namespace Kagami.Library.Parsers.Expressions;

public partial class FromComprehensionBodyParser : SymbolParser
{
   protected readonly List<FromComprehensionBody> comprehensions;

   public FromComprehensionBodyParser(ExpressionBuilder builder, List<FromComprehensionBody> comprehensions) : base(builder)
   {
      this.comprehensions = comprehensions;
   }

   [GeneratedRegex(@"^(\s+)(for)(?![\^>])\b")]
   public override partial Regex Regex();

   public override Optional<Unit> Parse(ParseState state, Token[] tokens, ExpressionBuilder builder)
   {
      state.BeginTransaction();

      state.Colorize(tokens, Color.Whitespace, Color.Keyword);
      var _innerComprehension = getFromComprehensionBody(state);
      if (_innerComprehension is (true, var innerComprehension))
      {
         var image = $"for {innerComprehension.Comparisand} from {innerComprehension.Seed}";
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