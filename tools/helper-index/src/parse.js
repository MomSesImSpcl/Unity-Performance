// Parses C# with tree-sitter (WASM, no native build) and extracts one entry per member: types, delegates, methods,
// properties and fields, each with its signature, <summary> text and line. Members not visible outside their type
// (private, protected, or inside such a type) are marked private: they answer "where is X handled", not reuse.
const fs = require('fs');
const path = require('path');
const { Parser, Language } = require('web-tree-sitter');

// The bundle sits in dist/ next to both .wasm files; tests and the build copy them there.
const WASM_DIR = process.env.UNITY_PERF_WASM_DIR || __dirname;
let parserPromise;

/** Returns the shared parser, loading the WASM runtime and the C# grammar on first use. */
function getParser() {
  parserPromise ??= (async () => {
    await Parser.init({ wasmBinary: fs.readFileSync(path.join(WASM_DIR, 'web-tree-sitter.wasm')) });
    const parser = new Parser();
    parser.setLanguage(await Language.load(fs.readFileSync(path.join(WASM_DIR, 'tree-sitter-c_sharp.wasm'))));
    return parser;
  })();
  return parserPromise;
}

const TYPE_KINDS = {
  class_declaration: 'class', struct_declaration: 'struct', interface_declaration: 'interface',
  record_declaration: 'record', record_struct_declaration: 'record', enum_declaration: 'enum',
};
const MEMBER_KINDS = { method_declaration: 'method', property_declaration: 'property', field_declaration: 'field', delegate_declaration: 'delegate' };

/** True when the declaration is visible outside its type: public, internal or protected internal (default rules applied). */
function isVisible(node, parentKind) {
  const mods = node.children.filter(c => c.type === 'modifier').map(c => c.text);
  if (mods.includes('public') || mods.includes('internal')) return !mods.includes('private');
  if (mods.includes('private') || mods.includes('protected')) return false;
  if (parentKind === 'interface') return true; // Interface members are public by default.
  return parentKind === null && (node.type in TYPE_KINDS || node.type === 'delegate_declaration'); // Top-level types default to internal.
}

/** The declaration text without attributes and body, whitespace collapsed; a field shows only the given variable. */
function signatureOf(node, variable) {
  const start = node.children.find(c => c.type !== 'attribute_list' && c.type !== 'comment')?.startIndex ?? node.startIndex;
  const stop = node.childForFieldName('body') ?? node.childForFieldName('accessors') ?? node.childForFieldName('value') ??
    node.children.find(c => c.type === 'arrow_expression_clause' || c.type === 'declaration_list' || c.type === 'enum_member_declaration_list');
  let text = node.text.slice(0, (stop?.startIndex ?? node.endIndex) - node.startIndex).slice(start - node.startIndex);
  if (variable) text = text.slice(0, fieldVariables(node)[0].startIndex - start) + (variable.childForFieldName('name') ?? variable.firstChild).text; // No initializer.
  text = text.replace(/\s+/g, ' ').replace(/[\s;]+$/, '').trim();
  return text.length > 240 ? `${text.slice(0, 237)}...` : text;
}

/** Plain text of the /// <summary> right before the declaration ('' when there is none). */
function summaryOf(node) {
  const lines = [];
  for (let s = node.previousSibling; s?.type === 'comment' && s.text.startsWith('///'); s = s.previousSibling) lines.unshift(s.text);
  if (!lines.length) return '';
  const xml = lines.map(l => l.replace(/^\s*\/\/\/ ?/, '')).join(' ');
  const summary = (xml.match(/<summary>([\s\S]*?)<\/summary>/) || [null, /<inheritdoc/.test(xml) ? '' : xml])[1];
  const text = summary
    .replace(/<(?:see|seealso)\s+(?:cref|href|langword)="(?:[A-Z]:)?([^"]*)"\s*\/>/g, '$1')
    .replace(/<(?:paramref|typeparamref)\s+name="([^"]*)"\s*\/>/g, '$1')
    .replace(/<[^>]+>/g, ' ')
    .replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&')
    .replace(/\s+/g, ' ').trim();
  return text.length > 300 ? `${text.slice(0, 297)}...` : text;
}

/** The variable_declarator nodes of a field (one field_declaration can declare several variables). */
function fieldVariables(node) {
  const decl = node.children.find(c => c.type === 'variable_declaration');
  return (decl?.children ?? []).filter(c => c.type === 'variable_declarator');
}

/**
 * Extracts the index entries of one C# source text.<br/>
 * Entry: { name: 'Namespace.Type.Member', kind, signature, summary, line, private? } with a 1-based line; private is
 * true only for members not visible outside their type.
 */
async function extractEntries(source) {
  const parser = await getParser();
  const tree = parser.parse(source);
  const entries = [];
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
      const add = (name, nameNode, kind, variable) => entries.push({
        name: [ns, ...typePath, name].filter(Boolean).join('.'),
        kind,
        signature: signatureOf(node, variable),
        summary: summaryOf(node),
        line: (nameNode ?? node).startPosition.row + 1,
        ...(isPrivate && { private: true }),
      });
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
