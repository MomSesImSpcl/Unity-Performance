## §3 C++

1. **[HARD RULE] Ownership is explicit**: all resources are RAII; `unique_ptr` by default, `shared_ptr` only for genuinely shared ownership (and never copied by value on a hot path — atomic refcounting). **Raw `new`/`delete` in business code is zero-tolerance**, and raw pointers express only "borrowed, not owned."
2. **[HARD RULE] Zero heap allocation on hot paths**: pre-allocate + `reserve` + object pools/arenas (a frame allocator: reset at frame start, bump-pointer allocation within the frame, no individual frees); reuse containers with `clear()` rather than rebuilding them.
3. **[HARD RULE] Lifetime red line**: `string_view` / `span` / iterators / references must not point at a container whose capacity may change, or at an already-dead temporary; a function returning a reference must be able to prove in one sentence that the referent outlives the caller.
4. **[DEFAULT] Value semantics first, plus moves**: read-only parameters take `const&` (small objects by value); taking ownership takes by value + `std::move`; types implementing a move constructor follow the rule of five/zero.
5. **[DEFAULT] Full const correctness**: member functions are const wherever they can be; `constexpr` whatever can be computed at compile time.
6. **[DEFAULT] Compile-time defenses**: `-Wall -Wextra -Werror -Wshadow`; `clang-tidy` in CI; use `at()` or assertions in high-risk out-of-bounds areas, and run tests in Debug with sanitizers (ASan/UBSan).
7. In million-iteration hot loops, replace virtual functions with concrete-type dispatch or CRTP ([SOLID in practice](../design/solid.md), hot-path exemption); use forward declarations in headers to reduce compile coupling, but do the real split for circular dependencies ([coupling criteria](../design/coupling.md)).
