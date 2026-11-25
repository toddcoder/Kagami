using Core.Monads;
using Kagami.Library.Nodes.Statements;
using Kagami.Library.Nodes.Symbols;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Nodes.NodeFunctions;
using static Kagami.Library.Parsers.ParserFunctions;

namespace Kagami.Library.Parsers.Expressions;

public partial class InlinePatternParser : SymbolParser
{
   public InlinePatternParser(ExpressionBuilder builder) : base(builder)
   {
   }

   [GeneratedRegex(@"^(\s*)(pattern)(\()")]
   public override partial Regex Regex();

   public override Optional<Unit> Parse(ParseState state, Token[] tokens, ExpressionBuilder builder)
   {
      state.Colorize(tokens, Color.Whitespace, Color.Keyword, Color.OpenParenthesis);
      var patternName = newLabel("pattern");
      state.CreateReturnType();

      var _result =
         from parametersValue in getParameters(state)
         from scanned1 in state.Scan(@"^(\()", Color.OpenParenthesis)
         from argumentsValue in getArguments(state, ExpressionFlags.Standard | ExpressionFlags.Comparisand)
         from scanned2 in state.Scan(@"^(\s*=>)", Color.Structure)
         from blockValue in getSingleLineBlock(state)
         select (parametersValue, argumentsValue, blockValue);
      if (_result is (true, var (parameters, arguments, block)))
      {
         state.RemoveReturnType();
         state.RegisterPattern(patternName);
         state.AddStatement(new PatternStatement(patternName, parameters, block));

         builder.Add(new InvokeSymbol(patternName, arguments, nil, true));
      }
      else
      {
         state.RemoveReturnType();
         return _result.Exception;
      }

      return unit;
   }
}