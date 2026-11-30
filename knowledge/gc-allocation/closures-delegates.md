### 2. Closures and delegates

```csharp
// ✗ A lambda capturing a local → allocates a closure class + a delegate on every call
button.onClick.AddListener(() => Attack(target));   // new every time
list.Sort((a, b) => a.cost - b.cost);               // called per frame means allocated per frame

// ✓ Fixes
static readonly Comparison<Item> s_ByCost = (a, b) => a.cost - b.cost; // no capture → cached once
// When you need to carry data: a reusable class implementing IComparer<T>, with the data in fields
// Keep subscribe/unsubscribe off hot paths; C# 9+ static lambdas make the compiler reject accidental capture
```
