using Core.Enumerables;
using Core.Monads;
using Kagami.Library.Objects;
using static Kagami.Library.Classes.ClassFunctions;

namespace Kagami.Library.Classes;

public class MutStringClass : BaseClass, ICollectionClass
{
   public override string Name => "MutString";

   public override void RegisterMessages()
   {
      base.RegisterMessages();

      registerMessage("[](_<Int>)", (obj, msg) => function<MutString, Int>(obj, msg, (m, i) => m[i.Value]));
      registerMessage("[]=(_<Int>,_<Char>)", (obj, msg) => function<MutString, Int, KChar>(obj, msg, (m, i, v) => m[i.Value] = v));
      registerMessage("[]=(_<Regex>,_<Lambda>)", (obj, msg) => function<MutString, Regex, Lambda>(obj, msg, (m, r, l) => m.SetRegex(r, l)));
      registerMessage("[](_<Regex>)", (obj, msg) => function<MutString, Regex>(obj, msg, (m, r) => m.GetRegex(r)));
      registerMessage("[]=(_<Regex>,_<String>)",
         (obj, msg) => function<MutString, Regex, KString>(obj, msg, (m, regex, kString) => m.SetRegex(regex, kString.Value)));

      collectionMessages();
      sliceableMessages();
      compareMessages();
      rangeMessages();
      textFindingMessages();
      mutableCollectionMessages();

      registerMessage("<<", (obj, msg) => function<MutString, IObject>(obj, msg, (m, o) => m.Append(o)));
      registerMessage("fill(char:_<Char>,count:_<Int>)",
         (obj, msg) => function<MutString, KChar, Int>(obj, msg, (m, c, i) => m.Fill(c.Value, i.Value)));
      registerMessage("fill(count:_<Int>,char:_<Char>)",
         (obj, msg) => function<MutString, Int, KChar>(obj, msg, (m, i, c) => m.Fill(c.Value, i.Value)));
      registerMessage("pop()", (obj, _) => function<MutString>(obj, m => m.Pop()));
      registerMessage("dequeue()", (obj, _) => function<MutString>(obj, m => m.Dequeue()));
      registerMessage("print(_)", (obj, msg) => function<MutString, IObject>(obj, msg, (m, s) => m.Print(s.AsString)));
      registerMessage("println(_)", (obj, msg) => function<MutString, IObject>(obj, msg, (m, s) => m.PrintLine(s.AsString)));
      registerMessage("put(_)", (obj, msg) => function<MutString, IObject>(obj, msg, (m, s) => m.Put(s.AsString)));
      registerMessage("put(_,_<String>)",
         (obj, msg) => function<MutString, IObject, KString>(obj, msg, (m, s1, s2) => m.Put(s1.AsString, s2.Value)));
      registerMessage("at(_<Int>)", (obj, msg) => function<MutString, Int>(obj, msg, (m, i) => m.At(i.Value)));
      registerMessage("at(_<Int>,_<String>)",
         (obj, msg) => function<MutString, Int, KString>(obj, msg, (m, i, s) => m.At(i.Value, s.Value)));
      messages["[](_<String>)"] = (obj, msg) => function<MutString, KString>(obj, msg, (m, needle) => m[needle]);
      messages["[]=(_<String>,_<String>)"] =
         (obj, msg) => function<MutString, KString, KString>(obj, msg, (m, needle, value) => m[needle] = value);
      messages["[](_<Char>)"] = (obj, msg) => function<MutString, KChar>(obj, msg, (m, needle) => m[needle]);
      messages["[]=(_<Char>,_<String>)"] =
         (obj, msg) => function<MutString, KChar, KString>(obj, msg, (m, needle, value) => m[needle] = value);
      messages["[]=(_<Int>,_<String>)"] =
         (obj, msg) => function<MutString, Int, KString>(obj, msg, (m, i, value) => m.SetString(i.Value, value.Value));
      messages["insert(value:_<String>,at:_<Int>)"] =
         (obj, msg) => function<MutString, KString, Int>(obj, msg, (m, s, i) => m.Insert(s.Value, i.Value));
      messages["delete(from:_<Int>,length:_<Int>)"] =
         (obj, msg) => function<MutString, Int, Int>(obj, msg, (m, i1, i2) => m.Delete(i1.Value, i2.Value));
   }

   public override IObject DefaultValue => new MutString("");

   public TypeConstraint EquivalentTypeConstraint() => TypeConstraint.FromList("Collection", "TextFinding");

   public IObject Revert(IEnumerable<IObject> list, Maybe<TypeConstraint> _typeConstraint) => (MutString)list.Select(i => i.AsString).ToString("");
}