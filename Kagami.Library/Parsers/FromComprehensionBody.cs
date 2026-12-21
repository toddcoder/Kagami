using Kagami.Library.Nodes.Symbols;

namespace Kagami.Library.Parsers;

public record FromComprehensionBody(Symbol Comparisand, Expression Seed, string WhileUntil, Expression Condition, Expression Increment, PossibleExpression IfExpression, string Image);