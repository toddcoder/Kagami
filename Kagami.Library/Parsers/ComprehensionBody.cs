using Kagami.Library.Nodes.Symbols;

namespace Kagami.Library.Parsers;

public record ComprehensionBody(Symbol Comparisand, Expression Source, PossibleExpression IfExpression, string Image);