namespace Kagami.Library.Parsers.Expressions;

public class ConjunctionParsers(ExpressionBuilder builder) : MultiParser
{
   public override IEnumerable<Parser> Parsers
   {
      get
      {
         IsEndOfExpression = false;

         yield return new IsParser(builder);
         yield return new AsOperatorParser(builder);
         yield return new MatchExpressionParser(builder);

         if (!builder.Flags[ExpressionFlags.OmitComprehension])
         {
            yield return new ComprehensionParser(builder);
            yield return new FromComprehensionParser(builder);
         }

         if (!builder.Flags[ExpressionFlags.OmitAnd])
         {
            yield return new AndParser(builder);
         }

         if (!builder.Flags[ExpressionFlags.OmitMaybe])
         {
            yield return new MaybeParser2(builder);
            yield return new SuccessParser(builder);
         }

         yield return new OrParser(builder);

         if (!builder.Flags[ExpressionFlags.Comparisand])
         {
            yield return new InlineIfParser(builder);
         }

         yield return new ImplicitCollectionExpressionParser(builder);

         if (!builder.Flags[ExpressionFlags.OmitElvis])
         {
            yield return new DefaultToParser(builder);
         }

         yield return new PipeToFieldParser(builder);
      }
   }

   public bool IsEndOfExpression { get; set; }
}