from PIL import Image, ImageDraw
import os

S = 192
img = Image.new("RGBA", (S, S), (0, 0, 0, 0))
d = ImageDraw.Draw(img)
# 圆角深色底
d.rounded_rectangle([8, 8, S - 8, S - 8], radius=40, fill=(38, 26, 18, 255))
# 玉米棒（黄色椭圆）
d.ellipse([62, 34, 130, 158], fill=(255, 205, 60, 255), outline=(214, 158, 28, 255), width=4)
# 玉米粒网格
for r in range(5):
    for c in range(3):
        x = 74 + c * 18
        y = 52 + r * 21
        d.ellipse([x, y, x + 12, y + 14], fill=(255, 226, 120, 255))
# 绿色苞叶
d.polygon([(62, 120), (40, 168), (78, 150)], fill=(86, 160, 70, 255))
d.polygon([(130, 120), (152, 168), (114, 150)], fill=(70, 140, 60, 255))
d.polygon([(96, 132), (96, 176), (80, 158)], fill=(104, 182, 84, 255))
# 顶部小火苗
d.polygon([(96, 14), (84, 36), (108, 36)], fill=(255, 120, 40, 255))
d.polygon([(96, 22), (90, 36), (102, 36)], fill=(255, 210, 80, 255))

out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "res", "mipmap")
os.makedirs(out, exist_ok=True)
img.save(os.path.join(out, "ic_launcher.png"))
print("icon ok")
