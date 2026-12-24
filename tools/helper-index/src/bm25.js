// BM25 search over index entries (name, signature, summary and doc comment details). Deterministic, no model download;
// shortcut: lexical only, so synonyms ("clamp" vs "limit") miss; add embeddings only if measured recall is poor.
/** Words too common to help ranking; dropped from every token list. */
const STOP = new Set(['the', 'an', 'of', 'and', 'or', 'is', 'are', 'be', 'this', 'that', 'for', 'in', 'on', 'with', 'by', 'it', 'as', 'at']);
/** One pass: acronyms (HTTP in HTTPClient), capitalized or lower-case words, digit runs. */
const WORD = /[A-Z]+(?![a-z])|[A-Z]?[a-z]+|\d+/g;

/**
 * Lower-case word tokens; identifiers are split on camelCase, digits and punctuation, plurals lightly stemmed.
 * Stop words ({@link STOP}) and single letters are dropped.
 * @param {*} text The text, converted with `String`.
 * @returns {string[]} The tokens in order, duplicates kept.
 */
function tokenize(text) {
  const out = [];
  for (const part of String(text).match(WORD) ?? []) {
    let t = part.toLowerCase();
    if (STOP.has(t) || (t.length === 1 && !(t >= '0' && t <= '9'))) continue;
    if (t.length > 3 && t.endsWith('s') && !t.endsWith('ss')) t = t.slice(0, -1);
    out.push(t);
  }
  return out;
}

/**
 * The searchable text of one entry: member name, declaring type, signature (which repeats the member name, so a
 * name match outranks a summary mention), summary and, unless left out, the doc comment details. Namespaces are left
 * out as noise.
 * @param {{name: string, signature: string, summary: string, details?: string}} e The index entry.
 * @param {boolean} [details] False to leave out the `<remarks>`, `<param>` and `<returns>` text; true by default.
 * @returns {string[]} The entry's tokens from {@link tokenize}.
 */
function entryTokens(e, details = true) {
  const dot = e.name.lastIndexOf('.');
  const type = dot > 0 ? e.name.slice(e.name.lastIndexOf('.', dot - 1) + 1, dot) : '';
  return tokenize(`${e.name.slice(dot + 1)} ${type} ${e.signature} ${e.summary} ${details ? e.details ?? '' : ''}`);
}

/** BM25 term-frequency saturation: higher values let repeated tokens add more to the score. */
const K1 = 1.2;
/** BM25 length normalization: 0 ignores entry length, 1 normalizes fully. */
const B = 0.75;

/** In-memory BM25 index over a fixed list of entries. */
class Bm25 {
  /**
   * Indexes the entries.
   * @param {Array<{name: string, signature: string, summary: string, details?: string}>} entries The entries, kept by reference.
   * @param {boolean} [details] False to index entries without their doc comment details ({@link entryTokens}); true by default.
   */
  constructor(entries, details = true) {
    /** The indexed entries; a document index is a position in this list. */
    this.entries = entries;
    /** The token count of each entry, by document index. */
    this.lengths = new Float64Array(entries.length);
    /** @type {Map<string, number[]>} The postings list of each token: `[docIndex, termFrequency, docIndex, termFrequency, ...]`. */
    this.postings = new Map();
    const counts = new Map();
    let total = 0;
    entries.forEach((e, i) => {
      counts.clear();
      const tokens = entryTokens(e, details);
      for (const t of tokens) counts.set(t, (counts.get(t) ?? 0) + 1);
      for (const [t, tf] of counts) {
        let list = this.postings.get(t);
        if (!list) this.postings.set(t, (list = []));
        list.push(i, tf);
      }
      this.lengths[i] = tokens.length;
      total += tokens.length;
    });
    /** The average token count of an entry; 1 when there are no tokens. */
    this.avgLength = total / Math.max(1, entries.length) || 1;
  }

  /**
   * Scores every entry sharing a token with the query; returns Map docIndex -> score.
   * @param {string[]} queryTokens The query tokens from {@link tokenize}; a repeated token counts once.
   * @returns {Map<number, number>} The score of each matching entry by document index; entries without a shared token
   * are absent.
   */
  scores(queryTokens) {
    const n = this.entries.length;
    const result = new Map();
    for (const t of new Set(queryTokens)) {
      const list = this.postings.get(t);
      if (!list) continue;
      const df = list.length / 2;
      const idf = Math.log(1 + (n - df + 0.5) / (df + 0.5));
      for (let j = 0; j < list.length; j += 2) {
        const doc = list[j];
        const tf = list[j + 1];
        const s = idf * (tf * (K1 + 1)) / (tf + K1 * (1 - B + B * this.lengths[doc] / this.avgLength));
        result.set(doc, (result.get(doc) ?? 0) + s);
      }
    }
    return result;
  }

  /**
   * The top `limit` entries for a free-text query, best first: [{ entry, score }]; filter(entry) can drop entries.
   * Equal scores keep index order.
   * @param {string} query The free-text query.
   * @param {number} [limit] The most results to return; 10 by default.
   * @param {function(object): boolean} [filter] Returns true to keep an entry; every entry is kept without it.
   * @returns {Array<{entry: object, score: number}>} The results, best first; empty when nothing matches.
   */
  search(query, limit = 10, filter) {
    return [...this.scores(tokenize(query))]
      .filter(([doc]) => !filter || filter(this.entries[doc]))
      .sort((a, b) => b[1] - a[1] || a[0] - b[0])
      .slice(0, limit)
      .map(([doc, score]) => ({ entry: this.entries[doc], score }));
  }
}

module.exports = { Bm25, tokenize, entryTokens };
