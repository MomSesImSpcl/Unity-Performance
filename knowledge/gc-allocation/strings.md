### 4. Strings

```csharp
// ✗ Per frame: text.text = "Gold: " + gold;  or $"Gold: {gold}"
// ✓ Fixes (pick by situation):
if (gold != _lastGold) { _lastGold = gold; _sb.Clear(); _sb.Append("Gold: ").Append(gold); label.SetText(_sb); }
// TMP-specific zero allocation: label.SetText("Gold: {0}", gold);  // TMP's built-in formatting produces no string
// For heavy concatenation, adopt the ZString library (Cysharp — an allocation-free StringBuilder)
// Compare with string.Equals(a, b, StringComparison.Ordinal) to avoid culture-sensitive comparison cost
```
