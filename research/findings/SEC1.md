# SEC1: General standards that carry over to games

- URL: https://cheatsheetseries.owasp.org/ (source: github.com/OWASP/CheatSheetSeries)
- Retrieved: 2026-12-25; version/revision: 46b98eb (2026-12-25)
- License: CC BY-SA 4.0; described in own words
- Status: done for Authorization, Business Logic, Transaction Authorization, File Upload, Deserialization, Denial of Service, Session Management, WebSocket, Logging; line numbers refer to the Markdown files of that commit

These are recommendations of a standard body for web applications (E1). The step to games is ours and marked "Use".

## Findings

### SEC1-F01: Identity comes from the session, prices and totals from the server's own data
- Claim: take ids and quantities from the request, compute price, tax, discount and total on the server; never take user id or role from the request body (Business_Logic_Security 40-59).
- Use: a buy request holds the item id and the count, nothing else.

### SEC1-F02: Read, decide, write is a race unless it is one atomic step
- Claim: transaction with a fitting isolation level, row lock or conditional update; the default isolation level of most databases lets another transaction slip in between; never rely on "fast enough" (88-121).
- Use: also inside a game server as soon as an `await` stands between check and change.

### SEC1-F03: A repeated request is answered from the stored result, bound to the caller and the same parameters
- Claim: store the key per caller and operation, reject the same key with other parameters, check permission before returning a stored result, let one of several concurrent requests start (113-119).

### SEC1-F04: Several steps are a state machine on the server; a finished step cannot be repeated, half-finished ones expire
- Claim: 61-86.
- Use: trade windows, crafting queues, match results.

### SEC1-F05: Values can be well-formed and still wrong
- Claim: check ranges by meaning (quantity at least 1, at most the stock) and combinations of values; negative quantities are the classic case (216-239, 298-300).

### SEC1-F06: Features that give something away need their own limit per account, besides a global rate limit
- Claim: 135-154. Limits per user are preferred to limits per address (WebSocket_Security 226).

### SEC1-F07: Deny by default, check every request, in one place, on the server; a failed check leaves the state as it was
- Claim: Authorization 30-46, 109-120. Library defaults can change, so state the permission explicitly (37).

### SEC1-F08: Guessable ids are fine if every access checks the relation between caller and object
- Claim: Authorization 87-99: hiding or randomising ids does not replace the check.

### SEC1-F09: Cheap checks first, then the expensive ones; limits for size, time and count
- Claim: Denial_of_Service 63, 74-83, 106-114.

### SEC1-F10: Uploads: allow-list of types, own file name, size limit, check of the content and not of the declared type
- Claim: File_Upload 9-17, 33, 49-60; a file name with a colon addresses another stream on NTFS (57).

### SEC1-F11: No type names from the data; `BinaryFormatter` cannot be made safe; JSON.NET only with `TypeNameHandling.None`
- Claim: Deserialization 233-260.

### SEC1-F12: Session ids: at least 128 bits from a secure generator, renewed when rights change, ended on the server, with an idle and an absolute limit
- Claim: Session_Management 69, 93, 273-279, 311-321.

### SEC1-F13: Tokens go into the first message or a header, not into the URL; before the check only the login message is accepted
- Claim: WebSocket_Security 118-124; messages of 64 KB or less, backpressure (152, 226-230); the `Origin` header is checked for browser clients (85).

### SEC1-F14: Logs hold who, what, when and the decision, never tokens or passwords; line breaks in player text are removed
- Claim: Logging 182-196, 234.
