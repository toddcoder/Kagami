using Kagami.Library.Classes;
using Kagami.Library.Nodes.Symbols;
using Kagami.Library.Objects;
using Core.Numbers;
using static Core.Monads.MonadFunctions;

namespace Kagami.Library;

public static class AllExceptions
{
   public static string messageIncompatibleClasses(IObject value, string expectedClassName)
   {
      return $"{value.Image} is of class {value.ClassName}; expected {expectedClassName}";
   }

   public static Exception incompatibleClasses(IObject value, string expectedClassName)
   {
      return fail(messageIncompatibleClasses(value, expectedClassName));
   }

   public static string messageIncompatibleClasses(IObject value, string typeImage, string expectedClassName)
   {
      return $"{value.Image} is of class {typeImage}; expected {expectedClassName}";
   }

   public static Exception incompatibleClasses(IObject value, string typeImage, string expectedClassName)
   {
      return fail(messageIncompatibleClasses(value, typeImage, expectedClassName));
   }

   public static string messageBadAddress(int address) => $"Address {address} is invalid";

   public static Exception badAddress(int address) => fail(messageBadAddress(address));

   public static string messageBadIndex(int index) => $"Index {index} is invalid";

   public static Exception badIndex(int index) => fail(messageBadIndex(index));

   public static string messageInvalidIndex(IObject index) => $"Index or key {index} is invalid";

   public static Exception invalidIndex(IObject index) => fail(messageInvalidIndex(index));

   public static string messageAddressOutOfRange() => "Address out of range";

   public static Exception addressOutOfRange() => fail(messageAddressOutOfRange());

   public static string messageFieldNotFound(string name) => $"Field {name} not found";

   public static Exception fieldNotFound(string name) => fail(messageFieldNotFound(name));

   public static string messageFieldAlreadyExists(string name) => $"Field {name} already exists";

   public static Exception fieldAlreadyExists(string name) => fail(messageFieldAlreadyExists(name));

   public static string messageClassNotFound(string name) => $"Class {name} not found";

   public static Exception classNotFound(string name) => fail(messageClassNotFound(name));

   public static string messageMixinNotFound(string name) => $"Mixin {name} not found";

   public static Exception mixinNotFound(string name) => fail(messageMixinNotFound(name));

   public static string messageClassAlreadyExists(string name) => $"Class {name} already exists";

   public static Exception classAlreadyExists(string name) => fail(messageClassAlreadyExists(name));

   public static string messageMixinAlreadyExists(string name) => $"Mixin {name} already exists";

   public static Exception mixinAlreadyExists(string name) => fail(messageMixinAlreadyExists(name));

   public static string messageFieldUnassigned(string name) => $"Field {name} unassigned";

   public static Exception fieldUnassigned(string name) => fail(messageFieldUnassigned(name));

   public static string messageImmutableField(string name) => $"Field {name} is immutable";

   public static Exception immutableField(string name) => fail(messageImmutableField(name));

   public static string messageImmutableValue(string name) => $"{name} object is immutable";

   public static Exception immutableValue(string name) => fail(messageImmutableValue(name));

   public static string messageNotNumeric(string value) => $"{value} isn't numeric";

   public static Exception notNumeric(string value) => fail(messageNotNumeric(value));

   public static string messageRequiresNOperands(int n) => n.Plural("Operation requires # operand(s)");

   public static Exception requiresNOperands(int n) => fail(messageRequiresNOperands(n));

   public static string messageEmptyStack(string type) => $"Empty {type} stack";

   public static Exception emptyStack(string type) => fail(messageEmptyStack(type));

   public static string messageInvalidStack(string type) => $"Invalid {type} stack";

   public static Exception invalidStack(string type) => fail(messageInvalidStack(type));

   public static string messageMessageNotFound(BaseClass cls, string name) => $"{cls.Name} doesn't respond to message {name}";

   public static Exception messageNotFound(BaseClass cls, string name) => fail(messageMessageNotFound(cls, name));

   public static string messageNotNumeric(IObject obj) => $"{obj.Image} isn't numeric";

   public static Exception notNumeric(IObject obj) => fail(messageNotNumeric(obj));

   public static string messageUnableToConvert(string value, string className)
   {
      return $"Unable to convert {value} to object of class {className}";
   }

   public static Exception unableToConvert(string value, string className) => fail(messageUnableToConvert(value, className));

   public static string messageOpenString() => "Open string";

   public static Exception openString() => fail(messageOpenString());

   public static string messageOpenParameters() => "Open parameters";

   public static Exception openParameters() => fail(messageOpenParameters());

   public static string messageOpenArguments() => "Open arguments";

   public static Exception openArguments() => fail(messageOpenArguments());

   public static string messageExpectedExpression() => "Expected expression";

   public static Exception expectedExpression() => fail(messageExpectedExpression());

   public static string messageExpectedValue() => "Expected value";

   public static Exception expectedValue() => fail(messageExpectedValue());

   public static string messageBadBlock() => "Bad block";

   public static Exception badBlock() => fail(messageBadBlock());

   public static string messageBadHex(string value) => $"{value} is bad hex";

   public static Exception badHex(string value) => fail(messageBadHex(value));

   public static string messageInvalidSyntax() => "Invalid syntax";

   public static Exception invalidSyntax() => fail(messageInvalidSyntax());

   public static string messageNeedsOverride(string name) => $"Function {name} needs to be overridden";

   public static Exception needsOverride(string name) => fail(messageNeedsOverride(name));

   public static string messageNeedsImplementation(string name) => $"Field {name} needs to be implemented";

   public static Exception needsImplementation(string name) => fail(messageNeedsImplementation(name));

   public static string messageConstantRequired(Expression expression) => $"Constant required, found {expression}";

   public static Exception constantRequired(Expression expression) => fail(messageConstantRequired(expression));

   public static string messageCollectionInfinite() => "Collection is infinite";

   public static Exception collectionInfinite() => fail(messageCollectionInfinite());

   public static string messageUnassigned() => "Unassigned";

   public static Exception unassigned() => fail(messageUnassigned());

   public static string messageKeyNotFound(IObject key) => $"Key {key.Image} not found";

   public static Exception keyNotFound(IObject key) => fail(messageKeyNotFound(key));

   public static string messageExceededMaxDepth() => "Exceeded max depth";

   public static Exception exceededMaxDepth() => fail(messageExceededMaxDepth());

   public static string messageInclusionNotFound(string inclusionName) => $"Inclusion {inclusionName} not found";

   public static Exception inclusionNotFound(string inclusionName)
   {
      return fail(messageInclusionNotFound(inclusionName));
   }

   public static string messageOperatorAlreadyExists(string name) => $"Operator {name} already exists";

   public static Exception operatorAlreadyExists(string name) => fail(messageOperatorAlreadyExists(name));

   public static string messageSelectorIncorrectFormat(string selectorSource) => $"Selector {selectorSource} is incorrectly formatted";

   public static Exception selectorIncorrectFormat(string selectorSource) => fail(messageSelectorIncorrectFormat(selectorSource));

   public static string messageOperatorNotFound(string name) => $"Operator {name} not found";

   public static Exception operatorNotFound(string name) => fail(messageOperatorNotFound(name));

   public static string messageCannotAddSelf() => "Cannot add self to self";

   public static Exception cannotAddSelf() => fail(messageCannotAddSelf());

   public static string messageExpectedType(string typeName) => $"Expected type {typeName}";

   public static Exception expectedType(string typeName) => fail(messageExpectedType(typeName));

   public static string messageNoDefaultValue(string typeName) => $"{typeName} has no default value";

   public static Exception noDefaultValue(string typeName) => fail(messageNoDefaultValue(typeName));

   public static string messageBadArgumentsFor(string entity) => $"Arguments were anticipated for {entity}, but they couldn't be determined";

   public static Exception badArgumentsFor(string entity) => fail(messageBadArgumentsFor(entity));

   public static string messageNoBeginBlock(string entity) => $"No begin block for {entity}";

   public static Exception noBeginBlock(string entity) => fail(messageNoBeginBlock(entity));

   public static string messageNoWhen(string entity) => $"No when for {entity}";

   public static Exception noWhen(string entity) => fail(messageNoWhen(entity));

   public static string messageMatchValue() => "No proper match value provided";

   public static Exception matchValue() => fail(messageMatchValue());

   public static string messageImproperException(string entity) => $"Improper expression for {entity}";

   public static Exception improperException(string entity) => fail(messageImproperException(entity));

   public static string messageImproperWhen() => "Improper when expression";

   public static Exception improperWhen() => fail(messageImproperWhen());

   public static string messageImproperConjunction() => "Improper conjunction expression";

   public static Exception improperConjunction() => fail(messageImproperConjunction());

   //public static string messageBadLeftHandTerm() => "Bad left-hand term in expression";

   //public static Exception badLeftHandTerm() => fail(messageBadLeftHandTerm());

   public static string messageBadRightHandTerm() => "Bad right-hand term in expression";

   public static Exception badRightHandTerm() => fail(messageBadRightHandTerm());

   public static string messageBadInfix() => "Bad infix operator";

   public static Exception badInfix() => fail(messageBadInfix());

   public static string messageBadPrefix() => "Bad prefix operator";

   public static Exception badPrefix() => fail(messageBadPrefix());

   public static string messageBadPostfix() => "Bad postfix operator";

   public static Exception badPostfix() => fail(messageBadPostfix());

   public static string messageBadTrailingLambda() => "Bad trailing lambda expression";

   public static Exception badTrailingLambda() => fail(messageBadTrailingLambda());

   public static string messageExpressionCouldNotBeBuilt() => "Expression could not be built";

   public static Exception expressionCouldNotBeBuilt() => fail(messageExpressionCouldNotBeBuilt());

   public static string messageMustUseVariable() => "References require a field";

   public static Exception mustUseVariable() => fail(messageMustUseVariable());

   public static string messageMustBeMutable(string fieldName) => $"Field {fieldName} must be mutable";

   public static Exception mustBeMutable(string fieldName) => fail(messageMustBeMutable(fieldName));

   public static string messageMustBeImmutable(string fieldName) => $"Field {fieldName} must be immutable";

   public static Exception mustBeImmutable(string fieldName) => fail(messageMustBeImmutable(fieldName));

   public static string messageTypeConstraintRequired(string fieldName, string type) => $"Field {fieldName} requires a type constraint of {type}";

   public static Exception typeConstraintRequired(string fieldName, string type) => fail(messageTypeConstraintRequired(fieldName, type));

   public static string messageTypeConstraintRequired(string fieldName) => $"Field {fieldName} requires a type constraint";

   public static Exception typeConstraintRequired(string fieldName) => fail(messageTypeConstraintRequired(fieldName));

   public static string messageCannotBeAKeyword(string keyword) => $"In this context, an identifier as keyword {keyword} cannot be used";

   public static Exception cannotBeAKeyword(string keyword) => fail(messageCannotBeAKeyword(keyword));

   public static string messageCannotAccept(IObject obj) => $"Cannot accept {obj.Image}";

   public static Exception cannotAccept(IObject obj) => fail(messageCannotAccept(obj));

   public static string messageDictionaryKeyMustBeImmutable() => "Dictionary key must be an immutable object";

   public static Exception dictionaryKeyMustBeImmutable() => fail(messageDictionaryKeyMustBeImmutable());

   public static string messageUnsupportedByProtocol(string protocolName, Selector selector) =>
      $"Protocol {protocolName} does not support {selector}";

   public static Exception unsupportedByProtocol(string protocolName, Selector selector) =>
      fail(messageUnsupportedByProtocol(protocolName, selector));

   public static string messageProtocolNotFound(string protocolName) => $"Protocol {protocolName} not found";

   public static Exception protocolNotFound(string protocolName) => fail(messageProtocolNotFound(protocolName));

   public static string messageProtocolAlreadyExists(string protocolName) => $"Protocol {protocolName} already exists";

   public static Exception protocolAlreadyExists(string protocolName) => fail(messageProtocolAlreadyExists(protocolName));

   public static string messageProtocolNotImplemented(string className, string protocolName, string missingSelectors)
   {
      return $"{className} doesn't implement protocol {protocolName} [{missingSelectors}]";
   }

   public static Exception protocolNotImplemented(string className, string protocolName, string missingSelectors)
   {
      return fail(messageProtocolNotImplemented(className, protocolName, missingSelectors));
   }

   public static string messageProtocolNotImplemented(string className, string protocolName)
   {
      return $"{className} doesn't implement protocol {protocolName}";
   }

   public static Exception protocolNotImplemented(string className, string protocolName)
   {
      return fail(messageProtocolNotImplemented(className, protocolName));
   }

   public static string messageGuardedFieldPredicateFailed(string fieldName) => $"Guarded field {fieldName} predicate failed";

   public static Exception guardedFieldPredicateFailed(string fieldName) => fail(messageGuardedFieldPredicateFailed(fieldName));

   public static string messageSubtypeNotFound(string subtypeName) => $"Subtype {subtypeName} not found";

   public static Exception subtypeNotFound(string subtypeName) => fail(messageSubtypeNotFound(subtypeName));

   public static string messageNotAnIterator(IObject obj) => $"{obj.Image} isn't an iterator nor can it return one";

   public static Exception notAnIterator(IObject obj) => fail(messageNotAnIterator(obj));

   public static string messageObjectIsNotLockable(IObject obj) => $"{obj.Image} is not lockable";

   public static Exception objectIsNotLockable(IObject obj) => fail(messageObjectIsNotLockable(obj));

   public static string messageHandlerNotSet() => "Handler not set for subscriber";

   public static Exception handlerNotSet() => fail(messageHandlerNotSet());
}