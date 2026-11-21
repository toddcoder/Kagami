using Core.Collections;
using Core.Enumerables;
using Core.Monads;
using Core.Numbers;
using Kagami.Library.Classes;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.AllExceptions;
using static Kagami.Library.Objects.CollectionFunctions;
using static Kagami.Library.Objects.ObjectFunctions;

namespace Kagami.Library.Objects;

public class KArray : IObject, IObjectCompare, IComparable<KArray>, IEquatable<KArray>, IMutableCollection, ISliceable, IIndexed, IFindIndex,
   IAccepting, IMutable, ITypedCollection
{
   public static IObject CreateObject(IEnumerable<IObject> items, Maybe<TypeConstraint> _typeConstraint)
   {
      List<IObject> list = [.. items];
      return new KArray(list) { TypeConstraint = _typeConstraint };
   }

   public static KArray Empty => new([]);

   public static KArray Repeat(IObject value, int times)
   {
      List<IObject> init = [.. Enumerable.Repeat(value, times)];
      return new KArray(init);
   }

   protected List<IObject> list = [];
   protected Maybe<TypeConstraint> _typeConstraint = nil;
   protected Maybe<Lambda> _defaultLambda = nil;
   protected Maybe<IObject> _defaultValue = nil;

   protected void assertIncomingValueIsEquivalent(IObject value)
   {
      if (_typeConstraint is (true, var typeConstraint))
      {
         if (!typeConstraint.Matches(classOf(value)))
         {
            throw fail($"{value.AsString} is incompatible with {typeConstraint.AsString}");
         }
      }
   }

   protected void assertValuesAreEquivalent()
   {
      foreach (var value in list)
      {
         assertIncomingValueIsEquivalent(value);
      }
   }

   public KArray(IEnumerable<IObject> objects)
   {
      list = [];
      foreach (var obj in objects)
      {
         if (obj is KRange range)
         {
            list.AddRange(range.GetIterator(false).List());
         }
         else
         {
            list.Add(obj);
         }
      }
   }

   public KArray(IObject value)
   {
      list = [value];
   }

   public string ClassName => "Array";

   public virtual string AsString => list.Select(i => i.AsString).ToString(" ");

   public virtual string Image => $"[{list.Select(i => i.Image).ToString(", ")}]" + (TypeConstraint.Map(tc => $" {tc.Image}") | "");

   public int Hash => list.GetHashCode();

   public bool IsEqualTo(IObject obj) => isEqualTo(this, obj);

   public bool Match(IObject comparisand, Hash<string, IObject> bindings) =>
      match(this, comparisand, (a1, a2) => equalifier(a1, a2, bindings), bindings);

   protected static bool equalifier(KArray a1, IObject a2, Hash<string, IObject> bindings) => a2 switch
   {
      KArray array when a1.Length.Value == 0 && array.Length.Value == 0 => true,
      KArray array when a1.Length.Value == array.Length.Value => a1.list.Zip(array.list, (i1, i2) => i1.Match(i2, bindings)).All(b => b),
      _ => false
   };

   public bool IsTrue => list.Count > 0;

   public Guid Id { get; init; } = Guid.NewGuid();

   public int Compare(IObject obj) => compareCollections(this, obj);

   public IObject Object => this;

   public KBoolean Between(IObject min, IObject max, bool inclusive)
   {
      assertIncomingValueIsEquivalent(min);
      assertIncomingValueIsEquivalent(max);

      return between(this, min, max, inclusive);
   }

   public KBoolean After(IObject min, IObject max, bool inclusive)
   {
      assertIncomingValueIsEquivalent(min);
      assertIncomingValueIsEquivalent(max);
      return after(this, min, max, inclusive);
   }

   public int CompareTo(KArray? other) => compareCollections(this, other!);

   public bool Equals(KArray? other) => isEqualTo(this, other!);

   public Maybe<TypeConstraint> TypeConstraint
   {
      get => _typeConstraint;
      set
      {
         requireToBeUnlocked(this, "typeConstraint");
         _typeConstraint = value;
         assertValuesAreEquivalent();
      }
   }

   public IObject SetType(TypeConstraint typeConstraint)
   {
      requireToBeUnlocked(this, "setType");
      TypeConstraint = typeConstraint;
      return this;
   }

   public IObject AutoType()
   {
      requireToBeUnlocked(this, "autoType");
      if (list.Count == 0)
      {
         return this;
      }

      var type = list[0].ClassName;
      for (var i = 1; i < list.Count; i++)
      {
         if (list[i].ClassName != type)
         {
            return this;
         }
      }

      TypeConstraint = Objects.TypeConstraint.FromList(type);
      return this;
   }

   public Maybe<Lambda> DefaultLambda
   {
      get => _defaultLambda;
      set
      {
         requireToBeUnlocked(this, "defaultLambda");
         _defaultLambda = value;
      }
   }

   public Maybe<IObject> DefaultValue
   {
      get => _defaultValue;
      set
      {
         requireToBeUnlocked(this, "defaultValue");
         _defaultValue = value;
      }
   }

   public virtual IObject this[int index]
   {
      get
      {
         var wrappedIndex = wrapIndex(index, list.Count);
         if (wrappedIndex.Between(0).Until(list.Count))
         {
            return list[wrappedIndex];
         }
         else if (_defaultLambda is (true, var lambda))
         {
            return lambda.Invoke(Int.IntObject(index));
         }
         else if (_defaultValue is (true, var value))
         {
            return value;
         }
         else
         {
            throw badIndex(wrappedIndex);
         }
      }
      set
      {
         requireToBeUnlocked(this, "[]");
         throwIfSelf(value);

         var wrappedIndex = wrapIndex(index, list.Count);
         if (value is KNil)
         {
            list.RemoveAt(wrappedIndex);
         }
         else
         {
            assertIncomingValueIsEquivalent(value);
            list[wrappedIndex] = value;
         }
      }
   }

   public IObject Get(int index) => index.Between(0).Until(list.Count) ? Some.Object(list[index]) : KNil.NilValue;

   public IObject this[NumericOpenRange openRange]
   {
      get
      {
         List<IObject> result = [];
         var iterator = openRange.GetIterator(false);
         while (iterator.Next() is (true, var obj))
         {
            if (obj is Int { Value: >= 0 } index && index.Value < list.Count)
            {
               result.Add(list[index.Value]);
            }
            else
            {
               break;
            }
         }

         return new KArray(result) { TypeConstraint = _typeConstraint };
      }
   }

   public virtual IObject this[Sequence sequence]
   {
      get
      {
         List<IObject> result = [];
         foreach (var index in indexList(sequence, list.Count))
         {
            result.Add(list[index]);
         }

         return new KArray(result) { TypeConstraint = _typeConstraint };
      }
      set
      {
         requireToBeUnlocked(this, "[]");
         List<int> il = [.. indexList(sequence, list.Count)];
         switch (value)
         {
            case KArray array when array.Id == Id:
               return;
            case ICollection { Length.Value: 0 }:
               foreach (var index in il.OrderByDescending(i => i))
               {
                  list.RemoveAt(index);
               }

               break;
            case ICollection collection and not KString:
            {
               var valueIterator = collection.GetIterator(false);
               List<IObject> values = [.. valueIterator.List()];
               var valueIndex = 0;
               var lastIndex = -1;
               foreach (var index in il)
               {
                  lastIndex = index;
                  if (valueIndex < values.Count)
                  {
                     assertIncomingValueIsEquivalent(values[valueIndex]);
                     list[index] = values[valueIndex];
                     valueIndex++;
                  }
                  else
                  {
                     break;
                  }
               }

               if (lastIndex > -1)
               {
                  for (var i = valueIndex; i < values.Count; i++)
                  {
                     assertIncomingValueIsEquivalent(values[i]);
                     list.Insert(lastIndex + 1, values[i]);
                     lastIndex++;
                  }
               }

               break;
            }

            default:
            {
               assertIncomingValueIsEquivalent(value);
               foreach (var index in il)
               {
                  list[index] = value;
               }

               break;
            }
         }
      }
   }

   public IObject FromOpenRange(OpenRange openRange)
   {
      List<IObject> result = [];
      var iterator = openRange.GetIterator(true);
      var _item = iterator.Next();
      while (_item is (true, Int { Value: > -1 } i) && i.Value < list.Count)
      {
         result.Add(list[i.Value]);
         _item = iterator.Next();
      }

      return new KArray(result) { TypeConstraint = _typeConstraint };
   }

   protected void throwIfSelf(IObject value)
   {
      if (value is KArray array && array.Id == Id)
      {
         throw fail("Can't assign an array item to itself");
      }
   }

   public IIterator GetIterator(bool lazy) => lazy ? new LazyIterator(this) : new Iterator(this);

   public Maybe<IObject> Next(int index) => maybe<IObject>() & index < list.Count & (() => this[index]);

   public Maybe<IObject> Peek(int index) => Next(index);

   int IIndexed.LastIndex => list.Count - 1;

   int IIndexed.Length => list.Count;

   public KRange Start => KRange.StartIndex(0);

   public KRange End => KRange.EndIndex(list.Count - 1);

   public KRange Indexes => KRange.FullIndex(0, list.Count - 1);

   public Int Length => list.Count;

   public IEnumerable<IObject> List => list;

   public Slice Slice(ICollection collection) => new(this, [.. collection.GetIterator(false).List()]);

   public Maybe<IObject> Get(IObject index) => Next(((Int)index).Value);

   public virtual IObject Set(IObject index, IObject value)
   {
      requireToBeUnlocked(this, "set");
      var intIndex = wrapIndex(((Int)index).Value, list.Count);
      assertIncomingValueIsEquivalent(value);
      list[intIndex] = value;

      return this;
   }

   public bool ExpandForArray => false;

   int ISliceable.Length => list.Count;

   public virtual KBoolean In(IObject item)
   {
      assertIncomingValueIsEquivalent(item);
      return list.Contains(item);
   }

   public virtual KBoolean NotIn(IObject item)
   {
      assertIncomingValueIsEquivalent(item);
      return !list.Contains(item);
   }

   public IObject Times(int count)
   {
      List<IObject> result = [];
      for (var i = 0; i < count; i++)
      {
         result.AddRange(list);
      }

      return new KArray(result) { TypeConstraint = _typeConstraint };
   }

   public KString MakeString(string connector) => makeString(this, connector);

   public IIterator GetIndexedIterator() => new IndexedIterator(this);

   public IObject One() => list.Count == 1 ? list[0] : this;

   public IObject Copy()
   {
      List<IObject> newList = [.. list];
      return new KArray(newList) { TypeConstraint = _typeConstraint };
   }

   IIterator ICollection.Following(IObject following) => new MultiIterator(this, following);

   public virtual IObject Append(IObject obj)
   {
      throwIfSelf(obj);
      assertIncomingValueIsEquivalent(obj);
      if (IsLocked)
      {
         return new KArray([.. list, obj]) { TypeConstraint = _typeConstraint, IsLocked = IsLocked };
      }
      else
      {
         list.Add(obj);
         return this;
      }
   }

   public virtual IObject Push(IObject obj)
   {
      requireToBeUnlocked(this, "push");
      throwIfSelf(obj);
      assertIncomingValueIsEquivalent(obj);
      list.Insert(0, obj);

      return this;
   }

   public virtual IObject Remove(IObject obj)
   {
      requireToBeUnlocked(this, "remove");
      assertIncomingValueIsEquivalent(obj);
      list.Remove(obj);
      return this;
   }

   public IObject RemoveAt(int index)
   {
      requireToBeUnlocked(this, "removeAt");
      index = wrapIndex(index, list.Count);
      if (index.Between(0).Until(list.Count))
      {
         var obj = this[index];
         list.RemoveAt(index);

         return Some.Object(obj);
      }
      else
      {
         return KNil.NilValue;
      }
   }

   public IObject RemoveAll(IObject obj)
   {
      requireToBeUnlocked(this, "removeAll");
      assertIncomingValueIsEquivalent(obj);
      list.RemoveAll(o => o.IsEqualTo(obj));
      return this;
   }

   public virtual IObject InsertAt(int index, IObject obj)
   {
      requireToBeUnlocked(this, "insertAt");
      throwIfSelf(obj);
      assertIncomingValueIsEquivalent(obj);
      index = wrapIndex(index, list.Count);
      list.Insert(index, obj);

      return this;
   }

   public KBoolean IsEmpty => list.Count == 0;

   public KBoolean IsNotEmpty => list.Count > 0;

   public virtual IObject Assign(SkipTake skipTake, IEnumerable<IObject> values)
   {
      requireToBeUnlocked(this, "assign");
      var left = list.Take(skipTake.Skip);
      var right = list.Skip(skipTake.Skip + skipTake.Take);

      List<IObject> newList = [.. left, .. values, .. right];

      list = newList;
      assertValuesAreEquivalent();

      return this;
   }

   public virtual IObject Concatenate(KArray kArray)
   {
      if (_typeConstraint is (true, var typeConstraint))
      {
         if (kArray._typeConstraint is (true, var otherConstraint))
         {
            if (!typeConstraint.IsEqualTo(otherConstraint))
            {
               throw fail("Incompatible type constraints");
            }
         }
         else
         {
            throw fail("Expected type constraint in RHS array");
         }
      }
      else if (kArray._typeConstraint)
      {
         throw fail("RHS array has a type constraint");
      }

      List<IObject> newList =
      [
         .. list,
         .. kArray.list
      ];

      return new KArray(newList) { TypeConstraint = _typeConstraint, IsLocked = IsLocked };
   }

   public IObject Pop()
   {
      requireToBeUnlocked(this, "pop");
      return list.Count > 0 ? Some.Object(RemoveAt(list.Count - 1)) : KNil.NilValue;
   }

   public IObject Pop(int index)
   {
      requireToBeUnlocked(this, "pop");
      return list.Count > 0 ? Some.Object(RemoveAt(wrapIndex(index, list.Count))) : KNil.NilValue;
   }

   public IObject Unshift(IObject value)
   {
      requireToBeUnlocked(this, "unshift");
      return InsertAt(0, value);
   }

   public IObject Shift()
   {
      requireToBeUnlocked(this, "shift");
      return list.Count > 0 ? RemoveAt(0) : KNil.NilValue;
   }

   public virtual IObject IndexOf(IObject item)
   {
      assertIncomingValueIsEquivalent(item);
      var index = list.IndexOf(item);
      if (index > -1)
      {
         return Some.Object((Int)index);
      }
      else
      {
         return KNil.NilValue;
      }
   }

   public IObject Index(Lambda predicate)
   {
      for (var i = 0; i < list.Count; i++)
      {
         var result = predicate.Invoke(list[i]);
         if (result.IsTrue)
         {
            return Some.Object((Int)i);
         }
      }

      return KNil.NilValue;
   }

   public IObject LastIndex(Lambda predicate)
   {
      for (var i = list.Count - 1; i >= 0; i--)
      {
         var result = predicate.Invoke(list[i]);
         if (result.IsTrue)
         {
            return Some.Object((Int)i);
         }
      }

      return KNil.NilValue;
   }

   public virtual IObject LastIndexOf(IObject item)
   {
      assertIncomingValueIsEquivalent(item);
      var index = list.LastIndexOf(item);
      if (index > -1)
      {
         return Some.Object((Int)index);
      }
      else
      {
         return KNil.NilValue;
      }
   }

   public IObject FindAll(Lambda predicate)
   {
      List<IObject> found = [];
      foreach (var obj in list)
      {
         var result = predicate.Invoke(obj);
         if (result.IsTrue)
         {
            found.Add(obj);
         }
      }

      return new KArray(found) { TypeConstraint = _typeConstraint };
   }

   public IObject First(Lambda lambda)
   {
      foreach (var item in list.Where(item => lambda.Invoke(item).IsTrue))
      {
         return Some.Object(item);
      }

      return KNil.NilValue;
   }

   public IObject Last(Lambda lambda)
   {
      for (var i = list.Count - 1; i > -1; i--)
      {
         if (lambda.Invoke(list[i]).IsTrue)
         {
            return Some.Object(list[i]);
         }
      }

      return KNil.NilValue;
   }

   public virtual IObject BinarySearch(IObject item)
   {
      assertIncomingValueIsEquivalent(item);
      return binarySearch(this, item);
   }

   public virtual IObject BinarySearch(IObject item, Lambda lambda)
   {
      assertIncomingValueIsEquivalent(item);
      return binarySearch(this, item, lambda);
   }

   public KArray Transpose()
   {
      if (list.All(i => i is KArray) && list.Count > 0)
      {
         IObject[][] listOfLists = [.. list.Select(i => (IObject[])[.. ((KArray)i).list])];
         var minLength = listOfLists.Min(a => a.Length);
         List<IObject> outerList = [];
         for (var i = 0; i < minLength; i++)
         {
            List<IObject> innerList = [];
            foreach (var listOf in listOfLists)
            {
               innerList.Add(listOf[i]);
            }

            outerList.Add(new KArray(innerList) { TypeConstraint = _typeConstraint });
         }

         return new KArray(outerList) { TypeConstraint = _typeConstraint };
      }
      else
      {
         return this;
      }
   }

   public IObject this[SkipTake skipTake] => CollectionFunctions.skipTake(this, skipTake);

   public IObject Head => list.Count > 0 ? Some.Object(list[0]) : KNil.NilValue;

   public KArray Tail => list.Count > 0 ? new KArray([.. list.Skip(1)]) { TypeConstraint = _typeConstraint }
      : new KArray([]) { TypeConstraint = _typeConstraint };

   public KTuple HeadTail => new(Head, Tail);

   public KArray Init => new(list.Take(list.Count - 1)) { TypeConstraint = _typeConstraint };

   public KArray Split(int index)
   {
      var leftArray = new KArray(list.Take(index)) { TypeConstraint = _typeConstraint };
      var rightArray = new KArray(list.Skip(index)) { TypeConstraint = _typeConstraint };

      return new KArray([leftArray, rightArray]) { TypeConstraint = _typeConstraint };
   }

   public virtual IObject Prepend(IObject item)
   {
      requireToBeUnlocked(this, "prepend");
      assertIncomingValueIsEquivalent(item);
      list.Insert(0, item);

      return this;
   }

   public IObject Clear()
   {
      requireToBeUnlocked(this, "clear");
      list.Clear();
      return this;
   }

   public virtual KArray PadLeft(int count, IObject value)
   {
      assertIncomingValueIsEquivalent(value);
      var copy = (KArray)Copy();
      var remainder = count - list.Count;
      if (remainder > 0)
      {
         for (var i = 0; i < remainder; i++)
         {
            copy.list.Insert(0, value);
         }
      }

      return copy;
   }

   public virtual KArray PadRight(int count, IObject value)
   {
      assertIncomingValueIsEquivalent(value);
      var copy = (KArray)Copy();
      var remainder = count - list.Count;
      if (remainder > 0)
      {
         for (var i = 0; i < remainder; i++)
         {
            copy.list.Add(value);
         }
      }

      return copy;
   }

   public IObject Fetch(int index) => someOf(maybe<IObject>() & index.Between(0).Until(list.Count) & (() => this[index]));

   public IObject Read()
   {
      requireToBeUnlocked(this, "read");
      if (list.Count > 0)
      {
         var obj = this[0];
         list.RemoveAt(0);

         return obj;
      }
      else
      {
         throw fail("Array is empty");
      }
   }

   public virtual IObject Accept(IObject obj) => obj switch
   {
      Int i => KBoolean.BooleanObject(list.Count == i.Value),
      _ => In(obj)
   };

   public KArray Extend(IObject obj)
   {
      requireToBeUnlocked(this, "extend");
      if (obj is ICollection collection)
      {
         list.AddRange(collection.GetIterator(false).List());
      }
      else
      {
         list.Add(obj);
      }

      return this;
   }

   public IObject CopyTo(KArray targetArray, int index)
   {
      var targetCount = targetArray.list.Count;
      var wrappedIndex = wrapIndex(index, targetCount);
      if (wrappedIndex.Between(0).Until(targetCount))
      {
         var length = (targetCount - wrappedIndex).MinOf(list.Count);
         for (var i = 0; i < length; i++)
         {
            targetArray.list[wrappedIndex + i] = list[i];
         }

         return Some.Object(Int.IntObject(length));
      }
      else
      {
         return KNil.NilValue;
      }
   }

   public KArray Retain(Lambda lambda)
   {
      requireToBeUnlocked(this, "retain");
      List<IObject> newList =
      [
         .. list.Where(item => lambda.Invoke(item).IsTrue)
      ];

      list = newList;
      return this;
   }

   public KArray Remove(Lambda lambda)
   {
      requireToBeUnlocked(this, "remove");
      List<IObject> newList =
      [
         .. list.Where(item => !lambda.Invoke(item).IsTrue)
      ];

      list = newList;
      return this;
   }

   public IObject ZipAll(Lambda lambda)
   {
      if (list.Count <= 1)
      {
         return this;
      }

      var first = list[0];
      var second = list[1];
      if (first is KArray firstArray && second is KArray secondArray)
      {
         var result = firstArray.GetIterator(false).Zip(secondArray, lambda);

         for (var i = 2; i < list.Count; i++)
         {
            if (list[i] is KArray array && result is KArray resultArray)
            {
               result = resultArray.GetIterator(false).Zip(array, lambda);
            }
            else
            {
               throw expectedType("Array");
            }
         }

         return result;
      }
      else
      {
         throw expectedType("Array");
      }
   }

   public IObject this[KRange range]
   {
      get
      {
         List<IObject> result = [];
         foreach (var index in indexList(range, list.Count))
         {
            result.Add(list[index]);
         }

         return new KArray(result) { TypeConstraint = _typeConstraint };
      }
      set
      {
         requireToBeUnlocked(this, "[]");
         List<int> il = [.. indexList(range, list.Count)];
         switch (value)
         {
            case KArray array when array.Id == Id:
               return;
            case ICollection { Length.Value: 0 }:
               foreach (var index in il.OrderByDescending(i => i))
               {
                  list.RemoveAt(index);
               }

               break;
            case ICollection collection and not KString:
            {
               var valueIterator = collection.GetIterator(false);
               List<IObject> values = [.. valueIterator.List()];
               var valueIndex = 0;
               var lastIndex = -1;
               foreach (var index in il)
               {
                  lastIndex = index;
                  if (valueIndex < values.Count)
                  {
                     assertIncomingValueIsEquivalent(values[valueIndex]);
                     list[index] = values[valueIndex];
                     valueIndex++;
                  }
                  else
                  {
                     break;
                  }
               }

               if (lastIndex > -1)
               {
                  for (var i = valueIndex; i < values.Count; i++)
                  {
                     assertIncomingValueIsEquivalent(values[i]);
                     list.Insert(lastIndex + 1, values[i]);
                     lastIndex++;
                  }
               }

               break;
            }

            default:
            {
               assertIncomingValueIsEquivalent(value);
               foreach (var index in il)
               {
                  list[index] = value;
               }

               break;
            }
         }
      }
   }

   public KArray Swap(int i, int j)
   {
      requireToBeUnlocked(this, "swap");
      var index1 = wrapIndex(i, list.Count);
      var index2 = wrapIndex(j, list.Count);
      (list[index1], list[index2]) = (list[index2], list[index1]);

      return this;
   }

   public Maybe<Cons> Cons()
   {
      if (list.Count > 0)
      {
         var head = list[0];
         var _tail = new KArray(list.Skip(1)) { TypeConstraint = _typeConstraint }.Cons();
         if (_tail is (true, var tail))
         {
            return new Cons(head, tail);
         }
         else
         {
            return new Cons(head, Empty);
         }
      }
      else
      {
         return nil;
      }
   }

   public bool IsLocked { get; set; }
}