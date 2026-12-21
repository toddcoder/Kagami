using Core.Monads;
using Kagami.Library.Nodes.Statements;
using Kagami.Library.Nodes.Symbols;
using System.Text;
using System.Text.RegularExpressions;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Parsers.ParserFunctions;
using Regex = System.Text.RegularExpressions.Regex;

namespace Kagami.Library.Parsers.Expressions;

public partial class FromComprehensionParser : SymbolParser
{
   public FromComprehensionParser(ExpressionBuilder builder) : base(builder)
   {
   }

   [GeneratedRegex(@"^(\s+)(for)(?![>\^])\b")]
   public override partial Regex Regex();

   public override Optional<Unit> Parse(ParseState state, Token[] tokens, ExpressionBuilder builder)
   {
      state.BeginTransaction();
      state.Colorize(tokens, Color.Whitespace, Color.Keyword);
      var _expression = builder.ToExpression();
      if (_expression is (true, var expression))
      {
         List<FromComprehensionBody> comprehensions = [];

         var _comprehensionBody = getFromComprehensionBody(state);
         if (_comprehensionBody is (true, var fromComprehensionBody))
         {
            var image = $"for {fromComprehensionBody.Comparisand} in {fromComprehensionBody.Seed}";
            comprehensions.Add(fromComprehensionBody with { Image = image });
         }
         else
         {
            state.RollBackTransaction();
            return _comprehensionBody.Exception;
         }

         while (state.More)
         {
            var parser = new FromComprehensionBodyParser(builder, comprehensions);
            var _scan = parser.Scan(state);
            if (_scan)
            {
            }
            else if (_scan.Exception is (true, var exception))
            {
               state.RollBackTransaction();
               return exception;
            }
            else
            {
               break;
            }
         }

         Stack<FromComprehensionBody> stack = [];
         foreach (var item in comprehensions)
         {
            stack.Push(item);
         }

         ForFrom forFromStatement;
         var images = new StringBuilder();
         if (stack.Count > 0)
         {
            fromComprehensionBody = stack.Pop();
            images.Append(fromComprehensionBody.Image);
            var yieldStatement = new Yield(expression);
            var block = new Block(yieldStatement);
            if (fromComprehensionBody.IfExpression.Maybe is (true, var boolean))
            {
               block = new Block(new If(boolean, block));
            }

            var (comparisand, seed, whileUntil, condition, increment, _, _) = fromComprehensionBody;
            forFromStatement = new ForFrom(new Expression(comparisand), seed, whileUntil, condition, increment, block,
               new PossibleIfExpression.None(),
               nil, nil);
         }
         else
         {
            state.RollBackTransaction();
            return nil;
         }

         while (stack.Count > 0)
         {
            fromComprehensionBody = stack.Pop();
            images.Append(fromComprehensionBody.Image);
            var block = new Block(forFromStatement);
            if (fromComprehensionBody.IfExpression.Maybe is (true, var boolean))
            {
               block = new Block(new If(boolean, block));
            }

            var (comparisand, seed, whileUntil, condition, increment, _, _) = fromComprehensionBody;
            forFromStatement = new ForFrom(new Expression(comparisand), seed, whileUntil, condition, increment, block,
               new PossibleIfExpression.None(), nil, nil);
         }

         builder.Clear();

         state.CreateReturnType();

         var statements = new List<Statement>
         {
            forFromStatement, new Return(new Expression(new NilSymbol()), state.GetReturnType())
         };

         state.RemoveReturnType();

         builder.Add(new ComprehensionSymbol(new Block(statements), images.ToString()));

         state.CommitTransaction();
         return unit;
      }
      else
      {
         state.RollBackTransaction();
         return _expression.Exception;
      }
   }
}