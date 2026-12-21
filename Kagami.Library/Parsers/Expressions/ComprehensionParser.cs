using System.Text;
using System.Text.RegularExpressions;
using Kagami.Library.Nodes.Statements;
using Kagami.Library.Nodes.Symbols;
using Core.Monads;
using static Kagami.Library.Parsers.ParserFunctions;
using static Core.Monads.MonadFunctions;

namespace Kagami.Library.Parsers.Expressions;

public partial class ComprehensionParser : SymbolParser
{
   public ComprehensionParser(ExpressionBuilder builder) : base(builder)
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
         List<ComprehensionBody> comprehensions = [];

         var _comprehensionBody = getComprehensionBody(state);
         if (_comprehensionBody is (true, var comprehensionBody))
         {
            var image = $"for {comprehensionBody.Comparisand} in {comprehensionBody.Source}";
            comprehensions.Add(comprehensionBody with { Image = image });
         }
         else
         {
            state.RollBackTransaction();
            return _comprehensionBody.Exception;
         }

         while (state.More)
         {
            var parser = new ComprehensionBodyParser(builder, comprehensions);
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

         Stack<ComprehensionBody> stack = [];
         foreach (var item in comprehensions)
         {
            stack.Push(item);
         }

         For forStatement;
         var images = new StringBuilder();
         if (stack.Count > 0)
         {
            comprehensionBody = stack.Pop();
            images.Append(comprehensionBody.Image);
            var yieldStatement = new Yield(expression);
            var block = new Block(yieldStatement);
            if (comprehensionBody.IfExpression.Maybe is (true, var boolean))
            {
               block = new Block(new If(boolean, block));
            }

            forStatement = new For(comprehensionBody.Comparisand, comprehensionBody.Source, block, new PossibleIfExpression.None());
         }
         else
         {
            state.RollBackTransaction();
            return nil;
         }

         while (stack.Count > 0)
         {
            comprehensionBody = stack.Pop();
            images.Append(comprehensionBody.Image);
            var block = new Block(forStatement);
            if (comprehensionBody.IfExpression.Maybe is (true, var boolean))
            {
               block = new Block(new If(boolean, block));
            }

            forStatement = new For(comprehensionBody.Comparisand, comprehensionBody.Source, block, new PossibleIfExpression.None());
         }

         builder.Clear();

         state.CreateReturnType();

         var statements = new List<Statement>
         {
            forStatement, new Return(new Expression(new NilSymbol()), state.GetReturnType())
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