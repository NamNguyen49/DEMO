const fs = require('fs');
const path = require('path');
const { html: htmlBeautify, css: cssBeautify, js: jsBeautify } = require('js-beautify');

const fileArg = process.argv[2];
const filePath = fileArg
    ? path.resolve(fileArg)
    : path.join(__dirname, '..', 'Views', 'POS', 'Home.cshtml');

function stripJsComments(code) {
    let result = '';
    let i = 0;
    const len = code.length;
    while (i < len) {
        const ch = code[i];
        const next = code[i + 1];
        if (ch === '"' || ch === "'" || ch === '`') {
            const quote = ch;
            result += quote;
            i++;
            while (i < len) {
                if (code[i] === '\\') {
                    result += code[i] + (code[i + 1] || '');
                    i += 2;
                    continue;
                }
                result += code[i];
                if (code[i] === quote) {
                    i++;
                    break;
                }
                i++;
            }
        } else if (ch === '/' && next === '/') {
            while (i < len && code[i] !== '\n') i++;
        } else if (ch === '/' && next === '*') {
            i += 2;
            while (i < len && !(code[i] === '*' && code[i + 1] === '/')) i++;
            i += 2;
        } else {
            result += ch;
            i++;
        }
    }
    return result;
}

function stripCssComments(css) {
    return css
        .replace(/\/\*[\s\S]*?\*\//g, '')
        .replace(/^\s*\/\/.*$/gm, '');
}

function stripHtmlComments(html) {
    return html.replace(/<!--[\s\S]*?-->/g, '');
}

function collapseBlankLines(text) {
    return text.replace(/\n{3,}/g, '\n\n');
}

function fixMaterialIcons(html) {
    return html
        .replace(/class="\s+icon/g, 'class="icon')
        .replace(/(material-symbols-outlined[^>]*>)\s+([a-z0-9_]+)\s+(<\/span>)/gi, '$1$2$3');
}

let content = fs.readFileSync(filePath, 'utf8');

content = content.replace(/(<style>)([\s\S]*?)(<\/style>)/i, (_, open, css, close) => {
    css = stripCssComments(css);
    css = cssBeautify(css, {
        indent_size: 4,
        newline_between_rules: true,
        space_around_combinator: true
    });
    return open + '\n' + css + '\n    ' + close;
});

content = content.replace(/(<script>)([\s\S]*?)(<\/script>)/i, (_, open, js, close) => {
    js = stripJsComments(js);
    js = jsBeautify(js, {
        indent_size: 4,
        brace_style: 'collapse',
        preserve_newlines: false,
        max_preserve_newlines: 1
    });
    return open + '\n' + js + '\n' + close;
});

content = stripHtmlComments(content);

content = htmlBeautify(content, {
    indent_size: 4,
    indent_inner_html: true,
    wrap_line_length: 0,
    preserve_newlines: false,
    max_preserve_newlines: 1,
    indent_scripts: 'keep',
    extra_liners: []
});

content = fixMaterialIcons(content);
content = collapseBlankLines(content);
content = content.replace(/[ \t]+$/gm, '');

fs.writeFileSync(filePath, content, 'utf8');
console.log('Formatted:', filePath);
