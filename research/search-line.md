# One search line with every request: measured

`hooks/prompt-route.cjs` adds one fixed line to every request in a Unity project: search the topics before answering or coding.
Since 2.22.0 it replaces a table that matched the words of a request. Measure again before you change the wording.

- Why, measured on 40 requests in everyday words (2.20.0, knowledge-index 0.4.0): the table named an expected topic for
  6 and only the right index for 5; it was silent for 24 and wrong for 5. The search returned an expected topic for 21
  with the raw request and for 38 with a query that an agent had worded.
- Live, 6 requests with 2 runs each, runs that used an expected topic: 10 of 12 with the line, 8 of 12 with the table,
  0 of 12 with the search installed but no hook. Average turns 3.3, 4.1 and 4.1; output tokens 2,085, 2,507 and 2,170.
  Of 4 requests without a topic one led to a search (a unit test request).
- Without knowledge-index the line led to an expected topic in 4 of 6 runs, with 5.2 turns on average. The request for
  an editor window led to an expected topic in no set-up.
- Limits: few runs, so 10 against 8 means "not worse", not "better". One model (Opus 5.5), a small test project, read-only
  tools, one request per session. The effect of the line over a long session and while writing code was not measured.
