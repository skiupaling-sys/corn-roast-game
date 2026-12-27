# -*- coding: utf-8 -*-
# 将站酷小薇字体按网站/游戏用到的字符子集化，并内嵌为 woff2 base64。
# 用法：python3 embed_site_font.py <源字体.woff2> <目标html>
import base64, io, re, sys
from fontTools.ttLib import TTFont
from fontTools import subset

SRC = sys.argv[1]
HTML = sys.argv[2]

html = io.open(HTML, encoding='utf-8').read()
chars = set(html)
chars.update(chr(c) for c in range(0x20, 0x7f))
chars.update('，。！？：；、“”‘’（）《》【】—…·～￥%')
text = ''.join(sorted(chars))

opts = subset.Options()
opts.layout_features = ['*']
opts.flavor = 'woff2'
opts.notdef_outline = True
font = subset.load_font(SRC, opts)
subsetter = subset.Subsetter(options=opts)
subsetter.populate(text=text)
subsetter.subset(font)
buf = io.BytesIO()
font.save(buf)
data = buf.getvalue()
print('subset woff2 bytes:', len(data))

b64 = base64.b64encode(data).decode('ascii')
face = ("\n  @font-face {\n"
        "    font-family: 'ZCOOL XiaoWei';\n"
        "    src: url(data:font/woff2;base64," + b64 + ") format('woff2');\n"
        "    font-weight: 400;\n"
        "    font-style: normal;\n"
        "    font-display: swap;\n"
        "  }\n")

assert '<style>' in html
html = html.replace('<style>', '<style>' + face, 1)
old = 'font-family: "Microsoft YaHei", "PingFang SC", "Hiragino Sans GB", sans-serif;'
new = 'font-family: \'ZCOOL XiaoWei\', "Microsoft YaHei", "PingFang SC", "Hiragino Sans GB", sans-serif;'
assert old in html
html = html.replace(old, new, 1)

io.open(HTML, 'w', encoding='utf-8').write(html)
print('html bytes:', len(html.encode('utf-8')))
print('OK')
