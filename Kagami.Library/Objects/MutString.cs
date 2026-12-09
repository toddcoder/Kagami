using System.Text;
using Core.Collections;
using Core.Matching;
using Core.Monads;
using Core.Numbers;
using Core.Objects;
using Core.Strings;
using Kagami.Library.Runtime;
using static Kagami.Library.Objects.ObjectFunctions;
using static Kagami.Library.Objects.TextFindingFunctions;
using static Core.Monads.MonadFunctions;
using static Kagami.Library.Objects.CollectionFunctions;

namespace Kagami.Library.Objects;

public class MutString : IObject, IComparable<MutString>, IEquatable<MutString>, IFormattable, IComparable, ISliceable,
   IRangeItem, ITextFinding, IMutableCollection, IHasReadOnlyFriend
{
   public static implicit operator MutString(string source) => new(source);

   public static implicit operator MutString(KString source) => new(source.AsString);

   public static implicit operator string(MutString source) => source.AsString;

   public static implicit operator KString(MutString source) => source.AsString;

   protected StringBuilder mutable;
   protected Putter putter = new();

   public MutString(string mutable)
   {
      this.mutable = new StringBuilder(mutable);
   }

   public string ClassName => "MutString";

   public string AsString => mutable.ToString();

   public string Image => $"m\"{AsString.Replace("\"", @"\""").Replace("\t", @"\t")}\"";

   public int Hash => mutable.GetHashCode();

   public bool IsEqualTo(IObject obj) => obj is MutString ms && mutable == ms.mutable || obj is KString s && AsString == s.AsString;

   public bool Match(IObject comparisand, Hash<string, IObject> bindings) => match(this, comparisand, bindings);

   public bool IsTrue => mutable.Length > 0;

   public Guid Id { get; init; } = Guid.NewGuid();

   public int CompareTo(MutString? other) => Compare(other!);

   public bool Equals(MutString? other) => AsString == other!.AsString;

   public KString Format(string format) => AsString.FormatAs(format);

   public KString Format(string[] formats) => format(this, formats);

   public KString Format(Lambda lambda) => format(this, lambda);

   public IIterator GetIterator(bool lazy) => lazy ? new LazyIterator(this) : new Iterator(this);

   public Maybe<IObject> Next(int index)
   {
      var self = this;
      return maybe<IObject>() & index < mutable.Length & (() => KChar.CharObject(self.mutable[index]));
   }

   public Maybe<IObject> Peek(int index) => Next(index);

   Int ICollection.Length => Length;

   public Slice Slice(ICollection collection) => new(this, [.. collection.GetIterator(false).List()]);

   public Maybe<IObject> Get(IObject index)
   {
      var intIndex = wrapIndex(((Int)index).Value, mutable.Length);
      return Next(intIndex);
   }

   public KChar this[int index]
   {
      get
      {
         index = wrapIndex(index, mutable.Length);
         return mutable[index];
      }
      set
      {
         index = wrapIndex(index, mutable.Length);
         if (value.Value == '\0')
         {
            mutable.Remove(index, 1);
         }
         else
         {
            mutable[index] = value.Value;
         }
      }
   }

   public MutString At(int index)
   {
      index = wrapIndex(index, mutable.Length);
      return mutable[index].ToString();
   }

   public MutString At(int index, string value)
   {
      index = wrapIndex(index, mutable.Length);
      var builder = new StringBuilder();
      var str = mutable.ToString();
      builder.Append(str[..index]);
      builder.Append(value);
      builder.Append(str[(index + 1)..]);
      mutable = builder;

      return this;
   }

   public IObject Set(IObject index, IObject value)
   {
      var intIndex = wrapIndex(((Int)index).Value, mutable.Length);
      mutable[intIndex] = value.AsString[0];

      return this;
   }

   public bool ExpandForArray => false;

   public int Length => mutable.Length;

   public KBoolean In(IObject item)
   {
      return AsString.Contains(item.AsString) || item is KChar c && AsString.IndexOf(c.Value) > 0;
   }

   public KBoolean NotIn(IObject item) => !In(item).Value;

   public IObject Times(int count) => new MutString(AsString.Repeat(count));

   public KString MakeString(string connector) => makeString(this, connector);

   public IIterator GetIndexedIterator() => new IndexedIterator(this);

   public IObject One() => this;

   public IObject Copy() => new MutString(mutable.ToString());

   public IIterator Following(IObject following) => new MultiIterator(this, following);

   public Maybe<TypeConstraint> TypeConstraint => nil;

   public int CompareTo(object? obj) => AsString.CompareTo(obj!.ToString());

   public int Compare(IObject obj) => AsString.CompareTo(obj.AsString);

   public IObject Object => this;

   public KBoolean Between(IObject min, IObject max, bool inclusive) => between(this, min, max, inclusive);

   public KBoolean After(IObject min, IObject max, bool inclusive) => after(this, min, max, inclusive);

   public IRangeItem Successor
   {
      get
      {
         mutable = new StringBuilder(AsString.Succ());
         return this;
      }
   }

   public IRangeItem Predecessor
   {
      get
      {
         mutable = new StringBuilder(AsString.Pred());
         return this;
      }
   }

   public KRange Range() => new(this, (MutString)"z".Repeat(mutable.Length), true);

   public IRangeItem Offset(int offset)
   {
      KString kString = AsString;
      return new MutString(((KString)kString.Offset(offset)).Value);
   }

   public IRangeItem Factor(int factor)
   {
      KString kString = AsString;
      return new MutString(((KString)kString.Factor(factor)).Value);
   }

   public IObject Find(string input, int startIndex, bool reverse) => find(AsString, input, startIndex, reverse);

   public KArray FindAll(string input) => findAll(AsString, input);

   public KString Replace(string input, string replacement, bool reverse)
   {
      var result = replace(AsString, input, replacement, reverse);
      mutable.Clear();
      mutable.Append(result.Value);
      return result;
   }

   public KString Replace(string input, Lambda lambda, bool reverse)
   {
      var result = replace(AsString, input, lambda, reverse);
      mutable.Clear();
      mutable.Append(result.Value);
      return result;
   }

   public KString ReplaceAll(string input, string replacement)
   {
      var result = replaceAll(AsString, input, replacement);
      mutable.Clear();
      mutable.Append(result.Value);
      return result;
   }

   public KString ReplaceAll(string input, Lambda lambda)
   {
      var result = replaceAll(AsString, input, lambda);
      mutable.Clear();
      mutable.Append(result.Value);
      return result;
   }

   public KArray Split(string input) => split(AsString, input);

   public KTuple Partition(string input, bool reverse) => partition(AsString, input, reverse);

   public Int Count(string input) => count(AsString, input);

   public Int Count(string input, Lambda lambda) => count(AsString, input, lambda);

   public MutString Append(IObject obj)
   {
      mutable.Append(obj.AsString);
      return this;
   }

   public IObject Remove(IObject obj)
   {
      if (mutable.ToString().Find(obj.AsString) is (true, var index))
      {
         mutable.Remove(index, obj.AsString.Length);
      }

      return this;
   }

   public IObject RemoveAt(int index)
   {
      if (index.Between(0).Until(mutable.Length))
      {
         mutable.Remove(index, 1);
      }

      return this;
   }

   public IObject RemoveAll(IObject obj)
   {
      var asString = obj.AsString;
      var length = asString.Length;
      foreach (var index in mutable.ToString().FindAll(asString).Reverse())
      {
         mutable.Remove(index, length);
      }

      return this;
   }

   public IObject InsertAt(int index, IObject obj)
   {
      mutable.Insert(wrapIndex(index, mutable.Length), obj.AsString);
      return this;
   }

   public KBoolean IsEmpty => mutable.Length == 0;

   public KBoolean IsNotEmpty => mutable.Length > 0;

   public IObject Assign(SkipTake skipTake, IEnumerable<IObject> values)
   {
      var array = mutable.ToString().ToCharArray();
      char[] left = [.. array.Take(skipTake.Skip)];
      char[] middle = [.. values.Cast<KChar>().Select(kc => kc.Value)];
      char[] right = [.. array.Skip(skipTake.Skip + skipTake.Take)];

      var newMutable = new StringBuilder();
      newMutable.Append(left);
      newMutable.Append(middle);
      newMutable.Append(right);

      mutable = newMutable;
      return this;
   }

   public IObject Prepend(IObject obj)
   {
      mutable.Insert(0, obj.AsString);
      return this;
   }

   public IObject Clear()
   {
      mutable.Clear();
      return this;
   }

   public MutString Fill(char ch, int count)
   {
      mutable.Clear();
      mutable.Append(ch.Repeat(count));

      return this;
   }

   IObject IMutableCollection.Append(IObject obj) => Append(obj);

   public IObject this[SkipTake skipTake]
   {
      get
      {
         var (skip, take) = skipTake;
         return new MutString(mutable.ToString(skip, take));
      }
   }

   public IObject Pop()
   {
      if (mutable.Length == 0)
      {
         return KNil.NilValue;
      }
      else
      {
         var ch = mutable[^1];
         mutable.Remove(mutable.Length - 1, 1);

         return Some.Object(KChar.CharObject(ch));
      }
   }

   public IObject Dequeue()
   {
      if (mutable.Length == 0)
      {
         return KNil.NilValue;
      }
      else
      {
         var ch = mutable[0];
         mutable.Remove(0, 1);

         return Some.Object(KChar.CharObject(ch));
      }
   }

   public MutString Print(string value)
   {
      putter.Reset();
      mutable.Append(value);

      return this;
   }

   public MutString PrintLine(string value)
   {
      putter.Reset();
      mutable.AppendLine(value);

      return this;
   }

   public MutString Put(string value)
   {
      mutable.Append(putter.Put(value));
      return this;
   }

   public MutString Put(string value, string separator)
   {
      mutable.Append(putter.Put(value, separator));
      return this;
   }

   public MutString SetRegex(Regex regex, Lambda value)
   {
      Slicer slicer = mutable.ToString();
      var result = regex.Matches(slicer.ToString());
      switch (result)
      {
         case Some { Value: RegexMatch match }:
         {
            slicer[match.Index.Value, match.Length.Value] = value.Invoke(match).AsString;
            mutable = new StringBuilder(slicer.ToString());
            break;
         }
         case KArray array:
         {
            foreach (var item in array.List)
            {
               if (item is RegexMatch match)
               {
                  slicer[match.Index.Value, match.Length.Value] = value.Invoke(match).AsString;
               }
            }

            mutable = new StringBuilder(slicer.ToString());

            break;
         }
      }

      return this;
   }

   public IObject GetRegex(Regex regex) => regex.Matches(mutable.ToString());

   public MutString SetRegex(Regex regex, string replacement)
   {
      var s = mutable.ToString();
      var result = regex.Global ? s.Substitute(regex.CorePattern, replacement) : s.Substitute(regex.CorePattern, replacement, 1);
      mutable = new StringBuilder(result);

      return this;
   }

   public IObject this[KString needle]
   {
      get
      {
         if (Module.TagExists(needle, "global"))
         {
            var indexes = mutable.ToString().FindAll(needle.Value);
            IObject[] indexList = [.. indexes.Select(i => (Int)i)];

            return new KArray(indexList);
         }
         else
         {
            var _index = mutable.ToString().Find(needle.Value);
            return someOf(_index.Map(Int.IntObject));
         }
      }
      set
      {
         if (Module.TagExists(value, "global"))
         {
            Slicer slicer = mutable.ToString();
            var indexes = mutable.ToString().FindAll(needle.Value);
            foreach (var index in indexes)
            {
               slicer[index, needle.Length.Value] = value.AsString;
            }

            mutable = new StringBuilder(slicer.ToString());
         }
         else
         {
            var _index = mutable.ToString().Find(needle.Value);
            if (_index is (true, var index))
            {
               mutable.Remove(index, needle.Length.Value);
               mutable.Insert(index, value.AsString);
            }
         }
      }
   }

   public IObject this[KChar needle]
   {
      get
      {
         if (Module.TagExists(needle, "global"))
         {
            var indexes = mutable.ToString().FindAll(needle.Value);
            IObject[] indexList = [.. indexes.Select(i => (Int)i)];

            return new KArray(indexList);
         }
         else
         {
            var _index = mutable.ToString().Find(needle.Value);
            return someOf(_index.Map(Int.IntObject));
         }
      }
      set
      {
         if (Module.TagExists(value, "global"))
         {
            Slicer slicer = mutable.ToString();
            var indexes = mutable.ToString().FindAll(needle.Value);
            foreach (var index in indexes)
            {
               slicer[index, 1] = value.AsString;
            }

            mutable = new StringBuilder(slicer.ToString());
         }
         else
         {
            var _index = mutable.ToString().Find(needle.Value);
            if (_index is (true, var index))
            {
               mutable.Remove(index, 1);
               mutable.Insert(index, value.AsString);
            }
         }
      }
   }

   public IObject SetString(int index, string value)
   {
      index = wrapIndex(index, mutable.Length);
      var builder = new StringBuilder();
      var str = mutable.ToString();
      builder.Append(str[..index]);
      builder.Append(value);
      builder.Append(str[(index + 1)..]);
      mutable = builder;

      return this;
   }

   public MutString Insert(string substring, int index)
   {
      var builder = new StringBuilder();
      var value = mutable.ToString();
      builder.Append(value.Keep(index));
      builder.Append(substring);
      builder.Append(value.Drop(index));

      mutable = builder;

      return this;
   }

   public MutString Delete(int index, int length)
   {
      var builder = new StringBuilder();
      var value = mutable.ToString();
      var kept = value.Keep(index);
      builder.Append(kept);
      builder.Append(value.Drop(index + length));

      mutable = builder;

      return this;
   }

   public IObject ReadOnlyFriend => new KString(mutable.ToString());
}