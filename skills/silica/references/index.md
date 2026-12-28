# Index example reference

The supplied `assets/Index.cs` contains `IndexFactory.Create(normalize)`.
The factory returns named `Put` and `Get` delegates and owns a dictionary with ordinal string keys.

`Put(key, value)` calls the supplied normalizer before storing its result.
If normalization throws, the existing dictionary entry remains unchanged.
The normalizer can have its own side effects; the index does not roll them back.
`Get(key)` returns the stored value and throws for an absent key.

Copying the returned tuple shares the same delegates and dictionary.
Calling the factory again creates an independent dictionary.
The busy guard rejects reentrant `Put` calls and clears in `finally`.
It does not establish thread safety. Use the example sequentially.
The dictionary has no configured size ceiling; available memory constrains it.

To run the example, follow Silica's course lesson L11.
Change the supplied normalization delegate to adapt the example's value transformation.
Keep the delegate's lifetime within the lifetime supported by its host and captured dependencies.
