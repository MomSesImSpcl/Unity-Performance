// Parses C# with tree-sitter (WASM, no native build) and extracts one entry per member: types, delegates, methods,
// properties and fields, each with its signature, <summary> text, other doc comment text and line. Members not visible outside their type
// (private, protected, or inside such a type) are marked private: they answer "where is X handled", not reuse.
const fs = require('fs');
const path = require('path');
const { Parser, Language } = require('web-tree-sitter');

/**
 * The folder of both .wasm files: `UNITY_HANDBOOK_WASM_DIR`, else this file's folder.
 * The bundle sits in dist/ next to both .wasm files; tests and the build copy them there.
 */
const WASM_DIR = process.env.UNITY_HANDBOOK_WASM_DIR || __dirname;
/** @type {Promise<Parser>|undefined} The shared parser, set by the first {@link getParser} call. */
let parserPromise;

/**
 * Returns the shared parser, loading the WASM runtime and the C# grammar on first use.
 * Reads both .wasm files from {@link WASM_DIR}.
 * @returns {Promise<Parser>} The parser, set to the C# grammar.
 * @throws {Error} Rejects when a .wasm file cannot be read or loaded; the rejected promise is kept, so later calls
 * fail too.
 */
function getParser() {
  parserPromise ??= (async () => {
    await Parser.init({ wasmBinary: fs.readFileSync(path.join(WASM_DIR, 'web-tree-sitter.wasm')) });
    const parser = new Parser();
    parser.setLanguage(await Language.load(fs.readFileSync(path.join(WASM_DIR, 'tree-sitter-c_sharp.wasm'))));
    return parser;
  })();
  return parserPromise;
}

/** The entry kind of each tree-sitter type declaration node. */
const TYPE_KINDS = {
  class_declaration: 'class', struct_declaration: 'struct', interface_declaration: 'interface',
  record_declaration: 'record', record_struct_declaration: 'record', enum_declaration: 'enum',
};
/** The entry kind of each tree-sitter member declaration node. */
const MEMBER_KINDS = { method_declaration: 'method', property_declaration: 'property', field_declaration: 'field', delegate_declaration: 'delegate' };

/**
 * True when the declaration is visible outside its type: public, internal or protected internal (default rules applied).
 * @param {import('web-tree-sitter').Node} node The declaration node.
 * @param {string|null} parentKind The kind of the enclosing type from {@link TYPE_KINDS}, or null at namespace level.
 * @returns {boolean} True if the declaration is visible outside its type, false otherwise.
 */
function isVisible(node, parentKind) {
  const mods = node.children.filter(c => c.type === 'modifier').map(c => c.text);
  if (mods.includes('public') || mods.includes('internal')) return !mods.includes('private');
  if (mods.includes('private') || mods.includes('protected')) return false;
  if (parentKind === 'interface') return true; // Interface members are public by default.
  return parentKind === null && (node.type in TYPE_KINDS || node.type === 'delegate_declaration'); // Top-level types default to internal.
}

/**
 * The declaration text without attributes and body, whitespace collapsed; a field shows only the given variable.
 * @param {import('web-tree-sitter').Node} node The declaration node.
 * @param {import('web-tree-sitter').Node} [variable] The field's `variable_declarator`; undefined for other members.
 * @returns {string} The signature, cut to 240 characters with `...`.
 */
function signatureOf(node, variable) {
  const start = node.children.find(c => c.type !== 'attribute_list' && c.type !== 'comment')?.startIndex ?? node.startIndex;
  const stop = node.childForFieldName('body') ?? node.childForFieldName('accessors') ?? node.childForFieldName('value') ??
    node.children.find(c => c.type === 'arrow_expression_clause' || c.type === 'declaration_list' || c.type === 'enum_member_declaration_list');
  let text = node.text.slice(0, (stop?.startIndex ?? node.endIndex) - node.startIndex).slice(start - node.startIndex);
  if (variable) text = text.slice(0, fieldVariables(node)[0].startIndex - start) + (variable.childForFieldName('name') ?? variable.firstChild).text; // No initializer.
  text = text.replace(/\s+/g, ' ').replace(/[\s;]+$/, '').trim();
  return text.length > 240 ? `${text.slice(0, 237)}...` : text;
}

/** The doc comment elements searched besides the summary: `<remarks>`, `<returns>` and each `<param>` with its name. */
const DETAIL_TAGS = /<(remarks|returns)>([\s\S]*?)<\/\1>|<param\s+name="([^"]*)"\s*>([\s\S]*?)<\/param>/g;

/**
 * Plain text of a doc comment fragment: references resolved to their names, other tags dropped, entities decoded,
 * whitespace collapsed.
 * @param {string} xml The fragment.
 * @param {number} max The most characters kept; longer text is cut with `...`.
 * @returns {string} The text, trimmed.
 */
function plainText(xml, max) {
  const text = xml
    .replace(/<(?:see|seealso)\s+(?:cref|href|langword)="(?:[A-Z]:)?([^"]*)"\s*\/>/g, '$1')
    .replace(/<(?:paramref|typeparamref)\s+name="([^"]*)"\s*\/>/g, '$1')
    .replace(/<[^>]+>/g, ' ')
    .replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&')
    .replace(/\s+/g, ' ').trim();
  return text.length > max ? `${text.slice(0, max - 3)}...` : text;
}

/**
 * Text of the /// doc comment right before the declaration, split into the summary and the other searched elements.
 * A doc comment without a `<summary>` gives its whole text, less the {@link DETAIL_TAGS} elements, as the summary;
 * one that uses `<inheritdoc>` gives `''`.
 * @param {import('web-tree-sitter').Node} node The declaration node.
 * @returns {{summary: string, details: string}} The summary cut to 300 characters, and the `<remarks>`, `<param>`
 * (each with its name) and `<returns>` text in that order, cut to 600 characters; `''` for parts that are missing.
 */
function docOf(node) {
  const lines = [];
  for (let s = node.previousSibling; s?.type === 'comment' && s.text.startsWith('///'); s = s.previousSibling) lines.unshift(s.text);
  if (!lines.length) return { summary: '', details: '' };
  const xml = lines.map(l => l.replace(/^\s*\/\/\/ ?/, '')).join(' ');
  const summary = (xml.match(/<summary>([\s\S]*?)<\/summary>/) || [null, /<inheritdoc/.test(xml) ? '' : xml.replace(DETAIL_TAGS, ' ')])[1];
  const parts = { remarks: [], param: [], returns: [] };
  for (const m of xml.matchAll(DETAIL_TAGS)) {
    if (m[1]) parts[m[1]].push(m[2]);
    else parts.param.push(`${m[3]} ${m[4]}`);
  }
  // Remarks can run long: 600 characters bound the index size and keep long docs from burying short ones in BM25.
  return { summary: plainText(summary, 300), details: plainText([...parts.remarks, ...parts.param, ...parts.returns].join(' '), 600) };
}

/**
 * The variable_declarator nodes of a field (one field_declaration can declare several variables).
 * @param {import('web-tree-sitter').Node} node The `field_declaration` node.
 * @returns {import('web-tree-sitter').Node[]} The declarators in source order; empty when there are none.
 */
function fieldVariables(node) {
  const decl = node.children.find(c => c.type === 'variable_declaration');
  return (decl?.children ?? []).filter(c => c.type === 'variable_declarator');
}

/**
 * One index entry.
 * @typedef {object} Entry
 * @property {string} name The full name: namespace, enclosing types and member, joined with dots.
 * @property {string} kind `class`, `struct`, `interface`, `record`, `enum`, `method`, `property`, `field` or `delegate`.
 * @property {string} signature The declaration text from {@link signatureOf}.
 * @property {string} summary The doc comment summary from {@link docOf}.
 * @property {string} [details] The `<remarks>`, `<param>` and `<returns>` text from {@link docOf}; set only when there is some.
 * @property {number} line The 1-based line of the member's name.
 * @property {true} [private] Set only for members not visible outside their type.
 */

/**
 * Extracts the index entries of one C# source text.<br/>
 * Entry: { name: 'Namespace.Type.Member', kind, signature, summary, details?, line, private? } with a 1-based line;
 * details is set only when the doc comment has remarks, params or returns; private is true only for members not
 * visible outside their type.
 * @param {string} source The C# source text.
 * @returns {Promise<Entry[]>} The entries in source order.
 * @throws {Error} Rejects when the parser cannot be loaded ({@link getParser}).
 */
async function extractEntries(source) {
  const parser = await getParser();
  const tree = parser.parse(source);
  const entries = [];
  /**
   * Adds the entries of every declaration below a node to `entries`, recursing into namespaces and types.
   * @param {import('web-tree-sitter').Node} parent The node whose children are visited.
   * @param {string} ns The enclosing namespace, or `''`.
   * @param {string[]} typePath The names of the enclosing types, outermost first.
   * @param {string|null} parentKind The kind of the enclosing type, or null at namespace level.
   * @param {boolean} hidden True if an enclosing type is not visible outside its own parent, false otherwise.
   */
  const visit = (parent, ns, typePath, parentKind, hidden) => {
    for (const node of parent.namedChildren) {
      if (node.type === 'namespace_declaration' || node.type === 'file_scoped_namespace_declaration') {
        const name = node.childForFieldName('name')?.text ?? '';
        const inner = ns ? `${ns}.${name}` : name;
        if (node.type === 'namespace_declaration') visit(node.childForFieldName('body') ?? node, inner, [], null, false);
        else { ns = inner; visit(node, inner, [], null, false); } // File-scoped: also applies to later siblings.
        continue;
      }
      const typeKind = TYPE_KINDS[node.type];
      const memberKind = MEMBER_KINDS[node.type];
      if (!typeKind && !memberKind) continue;
      const isPrivate = hidden || !isVisible(node, parentKind); // Members of a hidden type are hidden too.
      /**
       * Adds one entry for the current declaration to `entries`.
       * @param {string} name The member name.
       * @param {import('web-tree-sitter').Node} nameNode The name node, whose row gives the line.
       * @param {string} kind The entry kind.
       * @param {import('web-tree-sitter').Node} [variable] The field's `variable_declarator`, for fields only.
       */
      const add = (name, nameNode, kind, variable) => {
        const { summary, details } = docOf(node);
        entries.push({
          name: [ns, ...typePath, name].filter(Boolean).join('.'),
          kind,
          signature: signatureOf(node, variable),
          summary,
          ...(details && { details }),
          line: (nameNode ?? node).startPosition.row + 1,
          ...(isPrivate && { private: true }),
        });
      };
      if (memberKind === 'field') {
        for (const v of fieldVariables(node)) {
          const n = v.childForFieldName('name') ?? v.firstChild;
          add(n.text, n, 'field', v);
        }
      }
      else {
        const nameNode = node.childForFieldName('name');
        if (!nameNode) continue;
        add(nameNode.text, nameNode, typeKind ?? memberKind);
        if (typeKind && typeKind !== 'enum') visit(node.childForFieldName('body') ?? node, ns, [...typePath, nameNode.text], typeKind, isPrivate);
      }
    }
  };
  visit(tree.rootNode, '', [], null, false);
  tree.delete();
  return entries;
}

module.exports = { extractEntries, getParser };
